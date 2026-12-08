using System.Collections;
using UnityEngine;

namespace BunkerEscape.Core
{
    public sealed class ScreenFader : MonoBehaviour
    {
        private UnityEngine.UI.Image _overlayImage;
        private Canvas _canvas;
        private TMPro.TextMeshProUGUI _message;
        private Coroutine _activeRoutine;

        public float CurrentAlpha => _overlayImage != null ? _overlayImage.color.a : 0f;

        private void Awake()
        {
            EnsureOverlay();
        }

        private void EnsureOverlay()
        {
            if (_overlayImage != null) return;

            var canvasGo = new GameObject("FadeCanvas");
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;

            var scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var imgGo = new GameObject("FadeOverlay");
            imgGo.transform.SetParent(canvasGo.transform, false);
            var rt = imgGo.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            _overlayImage = imgGo.AddComponent<UnityEngine.UI.Image>();
            _overlayImage.color = new Color(RetroPalette.FadeBlack.r, RetroPalette.FadeBlack.g, RetroPalette.FadeBlack.b, 0f);
            _overlayImage.raycastTarget = false;
        }

        public void SetImmediate(Color baseColor, float alpha)
        {
            EnsureOverlay();
            if (_activeRoutine != null)
            {
                StopCoroutine(_activeRoutine);
                _activeRoutine = null;
            }
            _overlayImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, Mathf.Clamp01(alpha));
            _overlayImage.raycastTarget = alpha > 0.05f;
        }

        public void SetMessage(string message)
        {
            if (_message == null)
            {
                var label = new GameObject("Fade message", typeof(RectTransform));
                label.transform.SetParent(_canvas.transform, false);
                _message = label.AddComponent<TMPro.TextMeshProUGUI>();
                _message.rectTransform.sizeDelta = new Vector2(900f, 160f);
                _message.alignment = TMPro.TextAlignmentOptions.Center;
                _message.fontSize = 48f;
                _message.raycastTarget = false;
            }
            _message.text = message;
        }

        public IEnumerator FadeTo(Color baseColor, float targetAlpha, float duration)
        {
            EnsureOverlay();
            if (_activeRoutine != null)
            {
                StopCoroutine(_activeRoutine);
                _activeRoutine = null;
            }

            float startAlpha = _overlayImage.color.a;
            float clampedTarget = Mathf.Clamp01(targetAlpha);
            _overlayImage.raycastTarget = clampedTarget > 0.05f || startAlpha > 0.05f;

            if (duration <= 0.001f)
            {
                _overlayImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, clampedTarget);
                _overlayImage.raycastTarget = clampedTarget > 0.05f;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float a = Mathf.Lerp(startAlpha, clampedTarget, t);
                _overlayImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
                yield return null;
            }

            _overlayImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, clampedTarget);
            _overlayImage.raycastTarget = clampedTarget > 0.05f;
        }
    }
}
