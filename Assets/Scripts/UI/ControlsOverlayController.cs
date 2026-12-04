using System;
using UnityEngine;

namespace BunkerEscape.UI
{
    public sealed class ControlsOverlayController : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Button backButton;
        private Action _onClosed;

        public void Configure(UnityEngine.UI.Button backBtn)
        {
            backButton = backBtn;
        }

        private void Awake()
        {
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        public void Open(Action onClosed)
        {
            _onClosed = onClosed;
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            _onClosed?.Invoke();
        }
    }
}
