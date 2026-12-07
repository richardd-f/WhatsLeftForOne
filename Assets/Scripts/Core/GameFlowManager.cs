using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BunkerEscape.Core
{
    public sealed class GameFlowManager : MonoBehaviour
    {
        public const string SceneMainMenu = "00_MainMenu";
        public const string SceneIntroCutscene = "01_IntroCutscene";
        public const string SceneGameplay = "02_BunkerGameplay";
        public const string SceneMeadowEnding = "03_MeadowEnding";

        public static GameFlowManager Instance { get; private set; }

        public static GameFlowManager EnsureExists()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("GameFlowManager");
            return go.AddComponent<GameFlowManager>();
        }

        [SerializeField] private AudioClip stormClip;
        [SerializeField] private AudioClip collapseClip;
        [SerializeField] private AudioClip roarClip;
        [SerializeField] private AudioClip footstepsClip;
        [SerializeField] private AudioClip blastSlamClip;
        [SerializeField] private AudioClip waterGroanClip;
        [SerializeField] private AudioClip fluorescentHumClip;

        public GameState CurrentState { get; private set; } = GameState.Boot;
        public ScreenFader Fader { get; private set; }
        public AudioManager Audio { get; private set; }
        public float RunElapsedSeconds { get; private set; }
        public int PuzzlesSolvedCount { get; set; }

        public event Action<GameState> OnStateChanged;

        private bool _isTransitioning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            SettingsData.Load();
            Fader = gameObject.AddComponent<ScreenFader>();
            Audio = gameObject.AddComponent<AudioManager>();
            RegisterClips();
        }

        private void Start()
        {
            if (SceneManager.GetActiveScene().name == SceneMainMenu && CurrentState == GameState.Boot)
            {
                StartCoroutine(BootSequence());
            }
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing || CurrentState == GameState.NoteOverlay ||
                CurrentState == GameState.InventoryOverlay || CurrentState == GameState.DialLockOverlay)
            {
                RunElapsedSeconds += Time.deltaTime;
            }
        }

        private void RegisterClips()
        {
            Audio.RegisterClip("storm", stormClip);
            Audio.RegisterClip("collapse", collapseClip);
            Audio.RegisterClip("roar", roarClip);
            Audio.RegisterClip("footsteps", footstepsClip);
            Audio.RegisterClip("slam", blastSlamClip);
            Audio.RegisterClip("water_groan", waterGroanClip);
            Audio.RegisterClip("fluorescent_hum", fluorescentHumClip);
        }

        private IEnumerator BootSequence()
        {
            SetState(GameState.Boot);
            Fader.SetImmediate(RetroPalette.FadeBlack, 1f);
            Audio.PlayAmbience("storm", 0.55f);
            yield return new WaitForSecondsRealtime(0.15f);
            SetState(GameState.Title);
            yield return Fader.FadeTo(RetroPalette.FadeBlack, 0f, 0.5f);
        }

        public void SetState(GameState newState)
        {
            if (CurrentState == GameState.Drowned && _isTransitioning) return;
            CurrentState = newState;

            switch (newState)
            {
                case GameState.Playing:
                case GameState.EndingTransition:
                case GameState.Ending:
                case GameState.IntroCutscene:
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;
                default:
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
            }

            Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;
            if (Audio != null) Audio.SetDucked(newState == GameState.Paused);
            OnStateChanged?.Invoke(newState);
        }

        public void StartNewGame()
        {
            if (_isTransitioning) return;
            RunElapsedSeconds = 0f;
            PuzzlesSolvedCount = 0;
            StartCoroutine(TransitionToScene(SceneIntroCutscene, GameState.IntroCutscene, RetroPalette.FadeBlack, 0.4f, true));
        }

        public void CompleteCutsceneToGameplay(AsyncOperation preloadedOp = null)
        {
            if (_isTransitioning) return;
            StartCoroutine(ActivateGameplayRoutine(preloadedOp));
        }

        private IEnumerator ActivateGameplayRoutine(AsyncOperation preloadedOp)
        {
            _isTransitioning = true;
            Fader.SetImmediate(RetroPalette.FadeBlack, 1f);
            Audio.StopAmbience();

            if (preloadedOp != null)
            {
                preloadedOp.allowSceneActivation = true;
                while (!preloadedOp.isDone) yield return null;
            }
            else
            {
                AsyncOperation op = SceneManager.LoadSceneAsync(SceneGameplay);
                while (op != null && !op.isDone) yield return null;
            }

            SetState(GameState.Playing);
            _isTransitioning = false;
        }

        public void TriggerMeadowEnding()
        {
            if (_isTransitioning) return;
            StartCoroutine(EndingBloomSequence());
        }

        private IEnumerator EndingBloomSequence()
        {
            _isTransitioning = true;
            SetState(GameState.EndingTransition);
            yield return Fader.FadeTo(RetroPalette.WarmSunlight, 1f, 1.5f);
            Audio.StopAmbience();

            AsyncOperation op = SceneManager.LoadSceneAsync(SceneMeadowEnding);
            while (op != null && !op.isDone) yield return null;

            SetState(GameState.Ending);
            _isTransitioning = false;
        }

        public void RestartGameplay()
        {
            if (_isTransitioning) return;
            RunElapsedSeconds = 0f;
            PuzzlesSolvedCount = 0;
            StartCoroutine(TransitionToScene(SceneGameplay, GameState.Playing, RetroPalette.FadeBlack, 0.35f, false));
        }

        public void Drown()
        {
            TriggerGameOver("You drowned.");
        }

        public void TriggerGameOver(string message)
        {
            if (_isTransitioning || CurrentState == GameState.Paused ||
                CurrentState == GameState.EndingTransition || CurrentState == GameState.Ending) return;
            StartCoroutine(GameOverRoutine(string.IsNullOrEmpty(message) ? "Game Over." : message));
        }

        private IEnumerator GameOverRoutine(string message)
        {
            _isTransitioning = true;
            SetState(GameState.Drowned);
            yield return Fader.FadeTo(RetroPalette.FadeBlack, 1f, 0.7f);
            Fader.SetMessage(message);
            yield return new WaitForSecondsRealtime(2f);
            Fader.SetMessage(string.Empty);
            _isTransitioning = false;
            SetState(GameState.Boot);
            RestartGameplay();
        }

        public void ReturnToMainMenu()
        {
            if (_isTransitioning) return;
            StartCoroutine(ReturnMenuRoutine());
        }

        private IEnumerator ReturnMenuRoutine()
        {
            yield return TransitionToScene(SceneMainMenu, GameState.Title, RetroPalette.FadeBlack, 0.45f, false);
            Audio.PlayAmbience("storm", 0.55f);
        }

        private IEnumerator TransitionToScene(string sceneName, GameState arrivalState, Color fadeColor, float fadeDuration, bool stopAmbience)
        {
            _isTransitioning = true;
            Time.timeScale = 1f;
            yield return Fader.FadeTo(fadeColor, 1f, fadeDuration);
            if (stopAmbience) Audio.StopAmbience();

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone) yield return null;

            SetState(arrivalState);
            yield return Fader.FadeTo(fadeColor, 0f, fadeDuration);
            _isTransitioning = false;
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
