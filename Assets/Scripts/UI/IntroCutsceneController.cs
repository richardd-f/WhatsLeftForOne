using System.Collections;
using System.IO;
using BunkerEscape.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace BunkerEscape.UI
{
    public sealed class IntroCutsceneController : MonoBehaviour
    {
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private UnityEngine.UI.RawImage targetImage;
        [SerializeField] private CanvasGroup skipPromptGroup;
        [SerializeField] private UnityEngine.UI.Image skipRadialFill;
        [SerializeField] private TMPro.TextMeshProUGUI skipLabelText;
        [SerializeField] private float holdToSkipSeconds = 1.0f;

        private RenderTexture _renderTex;
        private AsyncOperation _preloadOp;
        private bool _completed;
        private float _holdProgress;
        private float _hintVisibleTimer = 3.5f;
        private Vector2 _lastMousePos;

        public void Configure(
            VideoPlayer vp,
            UnityEngine.UI.RawImage rawImg,
            CanvasGroup promptGroup,
            UnityEngine.UI.Image radialImg,
            TMPro.TextMeshProUGUI labelTxt)
        {
            videoPlayer = vp;
            targetImage = rawImg;
            skipPromptGroup = promptGroup;
            skipRadialFill = radialImg;
            skipLabelText = labelTxt;
        }

        private IEnumerator Start()
        {
            var flow = GameFlowManager.EnsureExists();
            flow.SetState(GameState.IntroCutscene);
            flow.Fader.SetImmediate(RetroPalette.FadeBlack, 1f);

            _renderTex = new RenderTexture(1280, 720, 0, RenderTextureFormat.ARGB32);
            _renderTex.Create();

            if (targetImage != null) targetImage.texture = _renderTex;

            if (videoPlayer == null) videoPlayer = gameObject.AddComponent<VideoPlayer>();
            videoPlayer.playOnAwake = false;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = _renderTex;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;
            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = Path.Combine(Application.streamingAssetsPath, "IntroCutscene.mp4");
            videoPlayer.loopPointReached += OnVideoEnded;

            if (skipRadialFill != null) skipRadialFill.fillAmount = 0f;
            if (skipPromptGroup != null) skipPromptGroup.alpha = 1f;

            string mp4Path = Path.Combine(Application.streamingAssetsPath, "IntroCutscene.mp4");
            if (!File.Exists(mp4Path))
            {
                yield return new WaitForSeconds(0.5f);
                FinishCutscene();
                yield break;
            }

            videoPlayer.Prepare();
            float timeout = 5.0f;
            while (!videoPlayer.isPrepared && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }

            if (videoPlayer.isPrepared)
            {
                float vol = SettingsData.MasterVolume * SettingsData.SfxVolume;
                if (videoPlayer.audioTrackCount > 0) videoPlayer.SetDirectAudioVolume(0, vol);
                videoPlayer.Play();
                yield return flow.Fader.FadeTo(RetroPalette.FadeBlack, 0f, 0.25f);
            }
            else
            {
                FinishCutscene();
            }
        }

        private void Update()
        {
            if (_completed) return;

            if (videoPlayer != null && videoPlayer.isPlaying && videoPlayer.time >= 34.0 && _preloadOp == null)
            {
                StartGameplayPreload();
            }

            var kb = Keyboard.current;
            var mouse = Mouse.current;

            bool holdingSkip = kb != null && (kb.spaceKey.isPressed || kb.escapeKey.isPressed);
            bool anyKey = kb != null && kb.anyKey.wasPressedThisFrame;
            bool mouseMoved = false;
            if (mouse != null)
            {
                Vector2 pos = mouse.position.ReadValue();
                if ((pos - _lastMousePos).sqrMagnitude > 16f) mouseMoved = true;
                _lastMousePos = pos;
            }

            if (holdingSkip || anyKey || mouseMoved)
            {
                _hintVisibleTimer = 3.0f;
            }
            else
            {
                _hintVisibleTimer = Mathf.Max(0f, _hintVisibleTimer - Time.unscaledDeltaTime);
            }

            if (holdingSkip)
            {
                StartGameplayPreload();
                _holdProgress += Time.unscaledDeltaTime / Mathf.Max(0.25f, holdToSkipSeconds);
                if (_holdProgress >= 1f)
                {
                    _holdProgress = 1f;
                    FinishCutscene();
                    return;
                }
            }
            else
            {
                _holdProgress = Mathf.Max(0f, _holdProgress - Time.unscaledDeltaTime * 2.5f);
            }

            if (skipRadialFill != null) skipRadialFill.fillAmount = Mathf.Clamp01(_holdProgress);
            if (skipPromptGroup != null)
            {
                float targetAlpha = (holdingSkip || _hintVisibleTimer > 0f) ? 1f : 0.15f;
                skipPromptGroup.alpha = Mathf.MoveTowards(skipPromptGroup.alpha, targetAlpha, Time.unscaledDeltaTime * 3.5f);
            }
        }

        private void StartGameplayPreload()
        {
            if (_preloadOp != null) return;
            _preloadOp = SceneManager.LoadSceneAsync(GameFlowManager.SceneGameplay);
            if (_preloadOp != null) _preloadOp.allowSceneActivation = false;
        }

        private void OnVideoEnded(VideoPlayer vp)
        {
            FinishCutscene();
        }

        private void FinishCutscene()
        {
            if (_completed) return;
            _completed = true;
            if (videoPlayer != null)
            {
                videoPlayer.loopPointReached -= OnVideoEnded;
                videoPlayer.Stop();
            }
            GameFlowManager.Instance?.CompleteCutsceneToGameplay(_preloadOp);
        }

        private void OnDestroy()
        {
            if (_renderTex != null)
            {
                _renderTex.Release();
                Destroy(_renderTex);
            }
        }
    }
}
