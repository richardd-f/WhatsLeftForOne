using System;
using System.Collections;
using BunkerEscape.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerEscape.UI
{
    public sealed class NoteOverlayController : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI titleText;
        [SerializeField] private TMPro.TextMeshProUGUI pageIndicatorText;
        [SerializeField] private UnityEngine.UI.RawImage notePreviewImage;
        [SerializeField] private UnityEngine.UI.Button flipPageButton;
        [SerializeField] private TMPro.TextMeshProUGUI flipPageLabel;
        [SerializeField] private UnityEngine.UI.Button closeButton;

        private Texture2D[] _pages;
        private string[] _pageLabels;
        private int _currentPage;
        private Action _onClosedCallback;
        private bool _flipping;

        public void Configure(
            TMPro.TextMeshProUGUI title,
            TMPro.TextMeshProUGUI pageIndicator,
            UnityEngine.UI.RawImage previewImg,
            UnityEngine.UI.Button flipBtn,
            TMPro.TextMeshProUGUI flipLbl,
            UnityEngine.UI.Button closeBtn)
        {
            titleText = title;
            pageIndicatorText = pageIndicator;
            notePreviewImage = previewImg;
            flipPageButton = flipBtn;
            flipPageLabel = flipLbl;
            closeButton = closeBtn;
        }

        private void Awake()
        {
            if (flipPageButton != null) flipPageButton.onClick.AddListener(FlipToNextPage);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            gameObject.SetActive(false);
        }

        public void Open(string title, Texture2D singlePage, Action onClosed = null)
        {
            OpenPages(title, new[] { singlePage }, null, onClosed);
        }

        public void OpenPages(string title, Texture2D[] pages, string[] labels = null, Action onClosed = null)
        {
            _pages = pages;
            _pageLabels = labels;
            _currentPage = 0;
            _onClosedCallback = onClosed;
            _flipping = false;

            if (notePreviewImage != null)
            {
                notePreviewImage.transform.localScale = Vector3.one;
            }
            if (titleText != null) titleText.text = title;

            ApplyPageVisuals();
            gameObject.SetActive(true);
            GameFlowManager.Instance?.SetState(GameState.NoteOverlay);
        }

        public void FlipToNextPage()
        {
            if (_flipping || _pages == null || _pages.Length <= 1) return;
            int next = (_currentPage + 1) % _pages.Length;
            StartCoroutine(FlipRoutine(next));
        }

        private IEnumerator FlipRoutine(int nextPage)
        {
            _flipping = true;
            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.16f);

            const float half = 0.09f;
            float t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float sx = Mathf.Lerp(1f, 0.02f, Mathf.Clamp01(t / half));
                if (notePreviewImage != null) notePreviewImage.transform.localScale = new Vector3(sx, 1f, 1f);
                yield return null;
            }

            _currentPage = nextPage;
            ApplyPageVisuals();

            t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float sx = Mathf.Lerp(0.02f, 1f, Mathf.Clamp01(t / half));
                if (notePreviewImage != null) notePreviewImage.transform.localScale = new Vector3(sx, 1f, 1f);
                yield return null;
            }

            if (notePreviewImage != null) notePreviewImage.transform.localScale = Vector3.one;
            _flipping = false;
        }

        private void ApplyPageVisuals()
        {
            int count = _pages != null ? _pages.Length : 0;
            Texture2D tex = (count > 0 && _currentPage < count) ? _pages[_currentPage] : null;
            if (notePreviewImage != null)
            {
                notePreviewImage.texture = tex;
                notePreviewImage.gameObject.SetActive(tex != null);
            }

            bool multi = count > 1;
            if (flipPageButton != null) flipPageButton.gameObject.SetActive(multi);

            if (pageIndicatorText != null)
            {
                if (_pageLabels != null && _currentPage < _pageLabels.Length && !string.IsNullOrEmpty(_pageLabels[_currentPage]))
                {
                    pageIndicatorText.text = _pageLabels[_currentPage];
                }
                else if (multi)
                {
                    pageIndicatorText.text = $"PAGE {_currentPage + 1} / {count}";
                }
                else
                {
                    pageIndicatorText.text = "SINGLE SHEET";
                }
            }

            if (flipPageLabel != null && multi)
            {
                if (count == 2)
                {
                    flipPageLabel.text = _currentPage == 0 ? "[A / D] FLIP TO BACK" : "[A / D] FLIP TO FRONT";
                }
                else
                {
                    flipPageLabel.text = $"[A / D] PAGE {(_currentPage + 1) % count + 1}";
                }
            }
        }

        private void Update()
        {
            if (!gameObject.activeSelf || _flipping || _pages == null || _pages.Length <= 1) return;
            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.aKey.wasPressedThisFrame ||
                kb.dKey.wasPressedThisFrame ||
                kb.leftArrowKey.wasPressedThisFrame ||
                kb.rightArrowKey.wasPressedThisFrame ||
                kb.spaceKey.wasPressedThisFrame)
            {
                FlipToNextPage();
            }
        }

        public void Close()
        {
            if (_flipping && notePreviewImage != null)
            {
                notePreviewImage.transform.localScale = Vector3.one;
            }
            _flipping = false;
            gameObject.SetActive(false);

            Action cb = _onClosedCallback;
            _onClosedCallback = null;
            if (cb != null)
            {
                cb.Invoke();
            }
            else
            {
                GameFlowManager.Instance?.SetState(GameState.Playing);
            }
        }
    }
}
