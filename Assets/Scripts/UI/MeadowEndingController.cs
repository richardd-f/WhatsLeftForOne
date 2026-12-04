using System.Collections;
using BunkerEscape.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerEscape.UI
{
    public sealed class MeadowEndingController : MonoBehaviour
    {
        [SerializeField] private Camera endingCamera;
        [SerializeField] private Transform fatherStanding;
        [SerializeField] private Transform daughterStanding;
        [SerializeField] private GameObject reunionSubtitleBox;
        [SerializeField] private TMPro.TextMeshProUGUI reunionSubtitleText;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private TMPro.TextMeshProUGUI statsText;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;
        [SerializeField] private UnityEngine.UI.Button playAgainButton;
        [SerializeField] private UnityEngine.UI.Button quitButton;

        private bool _creditsShown;
        private Vector3 _camStartPos;

        public void Configure(
            Camera cam,
            Transform father,
            Transform daughter,
            GameObject subBox,
            TMPro.TextMeshProUGUI subTxt,
            GameObject creditsObj,
            TMPro.TextMeshProUGUI statsTmp,
            UnityEngine.UI.Button menuBtn,
            UnityEngine.UI.Button replayBtn,
            UnityEngine.UI.Button quitBtn)
        {
            endingCamera = cam;
            fatherStanding = father;
            daughterStanding = daughter;
            reunionSubtitleBox = subBox;
            reunionSubtitleText = subTxt;
            creditsPanel = creditsObj;
            statsText = statsTmp;
            mainMenuButton = menuBtn;
            playAgainButton = replayBtn;
            quitButton = quitBtn;
        }

        private void Awake()
        {
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(() => GameFlowManager.Instance?.ReturnToMainMenu());
            if (playAgainButton != null) playAgainButton.onClick.AddListener(() => GameFlowManager.Instance?.StartNewGame());
            if (quitButton != null) quitButton.onClick.AddListener(() => GameFlowManager.Instance?.QuitGame());
            if (creditsPanel != null) creditsPanel.SetActive(false);
            if (reunionSubtitleBox != null) reunionSubtitleBox.SetActive(false);
        }

        private IEnumerator Start()
        {
            var flow = GameFlowManager.EnsureExists();
            flow.SetState(GameState.Ending);

            if (endingCamera != null) _camStartPos = endingCamera.transform.position;
            flow.Fader.SetImmediate(RetroPalette.WarmSunlight, 1f);
            yield return flow.Fader.FadeTo(RetroPalette.WarmSunlight, 0f, 1.5f);

            if (reunionSubtitleBox != null && reunionSubtitleText != null && SettingsData.SubtitlesEnabled)
            {
                reunionSubtitleText.text = "Daughter & Father: \"Mom! Over here! We waited for you!\"";
                reunionSubtitleBox.SetActive(true);
            }

            float elapsed = 0f;
            while (elapsed < 7.5f && !_creditsShown)
            {
                elapsed += Time.deltaTime;
                if (endingCamera != null)
                {
                    float step = Mathf.SmoothStep(0f, 3.2f, Mathf.Clamp01(elapsed / 7.5f));
                    endingCamera.transform.position = _camStartPos + Vector3.forward * step + Vector3.up * (Mathf.Sin(elapsed * 5f) * 0.025f);
                }

                if (elapsed > 3.0f && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    break;
                }
                yield return null;
            }

            ShowCredits(flow);
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * 4.2f) * 8f;
            if (daughterStanding != null)
            {
                daughterStanding.localPosition = new Vector3(daughterStanding.localPosition.x, Mathf.Abs(Mathf.Sin(Time.time * 4.2f)) * 0.08f, daughterStanding.localPosition.z);
            }
            if (fatherStanding != null)
            {
                fatherStanding.localRotation = Quaternion.Euler(0f, 180f + wave * 0.4f, 0f);
            }
        }

        private void ShowCredits(GameFlowManager flow)
        {
            if (_creditsShown) return;
            _creditsShown = true;
            if (reunionSubtitleBox != null) reunionSubtitleBox.SetActive(false);

            int secs = Mathf.Max(1, Mathf.RoundToInt(flow.RunElapsedSeconds));
            int mins = secs / 60;
            int rem = secs % 60;
            int solved = Mathf.Clamp(flow.PuzzlesSolvedCount, 0, 4);

            if (statsText != null)
            {
                statsText.text = $"ESCAPE TIME: {mins:00}:{rem:00}   |   PUZZLES SOLVED: {solved} / 4";
            }

            if (creditsPanel != null) creditsPanel.SetActive(true);
            flow.SetState(GameState.Credits);
        }
    }
}
