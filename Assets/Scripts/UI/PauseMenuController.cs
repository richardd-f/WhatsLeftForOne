using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.UI
{
    public sealed class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject mainPauseBox;
        [SerializeField] private GameObject confirmModal;
        [SerializeField] private TMPro.TextMeshProUGUI confirmMessageText;
        [SerializeField] private SettingsOverlayController settingsOverlay;
        [SerializeField] private ControlsOverlayController controlsOverlay;
        [SerializeField] private UnityEngine.UI.Button resumeButton;
        [SerializeField] private UnityEngine.UI.Button settingsButton;
        [SerializeField] private UnityEngine.UI.Button controlsButton;
        [SerializeField] private UnityEngine.UI.Button restartButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;
        [SerializeField] private UnityEngine.UI.Button confirmYesButton;
        [SerializeField] private UnityEngine.UI.Button confirmCancelButton;

        private bool _confirmRestart;

        public void Configure(
            GameObject pauseBox,
            GameObject modal,
            TMPro.TextMeshProUGUI modalMsg,
            SettingsOverlayController settingsCtrl,
            ControlsOverlayController controlsCtrl,
            UnityEngine.UI.Button resumeBtn,
            UnityEngine.UI.Button settingsBtn,
            UnityEngine.UI.Button controlsBtn,
            UnityEngine.UI.Button restartBtn,
            UnityEngine.UI.Button mainMenuBtn,
            UnityEngine.UI.Button yesBtn,
            UnityEngine.UI.Button cancelBtn)
        {
            mainPauseBox = pauseBox;
            confirmModal = modal;
            confirmMessageText = modalMsg;
            settingsOverlay = settingsCtrl;
            controlsOverlay = controlsCtrl;
            resumeButton = resumeBtn;
            settingsButton = settingsBtn;
            controlsButton = controlsBtn;
            restartButton = restartBtn;
            mainMenuButton = mainMenuBtn;
            confirmYesButton = yesBtn;
            confirmCancelButton = cancelBtn;
        }

        private void Awake()
        {
            if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (controlsButton != null) controlsButton.onClick.AddListener(OpenControls);
            if (restartButton != null) restartButton.onClick.AddListener(() => ShowConfirm(true));
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(() => ShowConfirm(false));
            if (confirmYesButton != null) confirmYesButton.onClick.AddListener(OnConfirmYes);
            if (confirmCancelButton != null) confirmCancelButton.onClick.AddListener(CloseConfirm);
            gameObject.SetActive(false);
        }

        public void OpenPause()
        {
            if (mainPauseBox != null) mainPauseBox.SetActive(true);
            if (confirmModal != null) confirmModal.SetActive(false);
            if (settingsOverlay != null) settingsOverlay.gameObject.SetActive(false);
            if (controlsOverlay != null) controlsOverlay.gameObject.SetActive(false);
            gameObject.SetActive(true);
            GameFlowManager.Instance?.SetState(GameState.Paused);
        }

        public void HandleEscape()
        {
            if (settingsOverlay != null && settingsOverlay.gameObject.activeSelf)
            {
                settingsOverlay.Close();
                return;
            }
            if (controlsOverlay != null && controlsOverlay.gameObject.activeSelf)
            {
                controlsOverlay.Close();
                return;
            }
            if (confirmModal != null && confirmModal.activeSelf)
            {
                CloseConfirm();
                return;
            }
            Resume();
        }

        public void Resume()
        {
            gameObject.SetActive(false);
            GameFlowManager.Instance?.SetState(GameState.Playing);
        }

        private void OpenSettings()
        {
            if (mainPauseBox != null) mainPauseBox.SetActive(false);
            settingsOverlay?.Open(() => { if (mainPauseBox != null) mainPauseBox.SetActive(true); });
        }

        private void OpenControls()
        {
            if (mainPauseBox != null) mainPauseBox.SetActive(false);
            controlsOverlay?.Open(() => { if (mainPauseBox != null) mainPauseBox.SetActive(true); });
        }

        private void ShowConfirm(bool restart)
        {
            _confirmRestart = restart;
            if (confirmMessageText != null)
            {
                confirmMessageText.text = restart
                    ? "Restart from Zone 1 Airlock?\nAll puzzle progress in this run will reset."
                    : "Return to Main Menu?\nCurrent bunker progress will be reset.";
            }
            if (confirmModal != null) confirmModal.SetActive(true);
        }

        private void CloseConfirm()
        {
            if (confirmModal != null) confirmModal.SetActive(false);
        }

        private void OnConfirmYes()
        {
            gameObject.SetActive(false);
            if (_confirmRestart) GameFlowManager.Instance?.RestartGameplay();
            else GameFlowManager.Instance?.ReturnToMainMenu();
        }
    }
}
