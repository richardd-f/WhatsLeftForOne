using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.UI
{
    public sealed class NoteOverlayController : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI titleText;
        [SerializeField] private UnityEngine.UI.RawImage notePreviewImage;
        [SerializeField] private GameObject transcriptPanel;
        [SerializeField] private TMPro.TextMeshProUGUI transcriptText;
        [SerializeField] private UnityEngine.UI.Button toggleTranscriptButton;
        [SerializeField] private UnityEngine.UI.Button closeButton;

        public void Configure(
            TMPro.TextMeshProUGUI title,
            UnityEngine.UI.RawImage previewImg,
            GameObject transcriptBox,
            TMPro.TextMeshProUGUI transcriptTmp,
            UnityEngine.UI.Button toggleBtn,
            UnityEngine.UI.Button closeBtn)
        {
            titleText = title;
            notePreviewImage = previewImg;
            transcriptPanel = transcriptBox;
            transcriptText = transcriptTmp;
            toggleTranscriptButton = toggleBtn;
            closeButton = closeBtn;
        }

        private void Awake()
        {
            if (toggleTranscriptButton != null) toggleTranscriptButton.onClick.AddListener(ToggleTranscript);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            gameObject.SetActive(false);
        }

        public void Open(string title, string transcript, Texture2D noteTexture)
        {
            if (titleText != null) titleText.text = title;
            if (transcriptText != null) transcriptText.text = transcript;
            if (notePreviewImage != null)
            {
                notePreviewImage.texture = noteTexture;
                notePreviewImage.gameObject.SetActive(noteTexture != null);
            }
            if (transcriptPanel != null) transcriptPanel.SetActive(true);
            gameObject.SetActive(true);
            GameFlowManager.Instance?.SetState(GameState.NoteOverlay);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            GameFlowManager.Instance?.SetState(GameState.Playing);
        }

        private void ToggleTranscript()
        {
            if (transcriptPanel != null) transcriptPanel.SetActive(!transcriptPanel.activeSelf);
        }
    }
}
