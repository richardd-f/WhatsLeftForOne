using BunkerEscape.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerEscape.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject menuButtonPanel;
        [SerializeField] private GameObject quitConfirmModal;
        [SerializeField] private GameObject leftTitleScrim;
        [SerializeField] private SettingsOverlayController settingsOverlay;
        [SerializeField] private ControlsOverlayController controlsOverlay;
        [SerializeField] private UnityEngine.UI.Button playButton;
        [SerializeField] private UnityEngine.UI.Button settingsButton;
        [SerializeField] private UnityEngine.UI.Button controlsButton;
        [SerializeField] private UnityEngine.UI.Button quitButton;
        [SerializeField] private UnityEngine.UI.Button quitConfirmYesButton;
        [SerializeField] private UnityEngine.UI.Button quitConfirmCancelButton;
        [SerializeField] private Camera backdropCamera;
        [SerializeField] private Light flickeringBulkheadLight;

        private Vector3 _camBaseEuler;
        private float _lightBaseIntensity;

        public void Configure(
            GameObject btnPanel,
            GameObject quitModal,
            SettingsOverlayController settingsCtrl,
            ControlsOverlayController controlsCtrl,
            UnityEngine.UI.Button playBtn,
            UnityEngine.UI.Button settingsBtn,
            UnityEngine.UI.Button controlsBtn,
            UnityEngine.UI.Button quitBtn,
            UnityEngine.UI.Button yesBtn,
            UnityEngine.UI.Button cancelBtn,
            Camera cam,
            Light bulkheadLight,
            GameObject scrimObj = null)
        {
            menuButtonPanel = btnPanel;
            quitConfirmModal = quitModal;
            leftTitleScrim = scrimObj;
            settingsOverlay = settingsCtrl;
            controlsOverlay = controlsCtrl;
            playButton = playBtn;
            settingsButton = settingsBtn;
            controlsButton = controlsBtn;
            quitButton = quitBtn;
            quitConfirmYesButton = yesBtn;
            quitConfirmCancelButton = cancelBtn;
            backdropCamera = cam;
            flickeringBulkheadLight = bulkheadLight;
        }

        private void Awake()
        {
            if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
            if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
            if (controlsButton != null) controlsButton.onClick.AddListener(OnControlsClicked);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);
            if (quitConfirmYesButton != null) quitConfirmYesButton.onClick.AddListener(OnQuitConfirmYes);
            if (quitConfirmCancelButton != null) quitConfirmCancelButton.onClick.AddListener(OnQuitConfirmCancel);
        }

        private void Start()
        {
            var flow = GameFlowManager.EnsureExists();
            if (flow.CurrentState != GameState.Boot && flow.CurrentState != GameState.Title)
            {
                flow.SetState(GameState.Title);
            }

            if (backdropCamera != null) _camBaseEuler = backdropCamera.transform.eulerAngles;
            if (flickeringBulkheadLight != null) _lightBaseIntensity = flickeringBulkheadLight.intensity;
            if (quitConfirmModal != null) quitConfirmModal.SetActive(false);
            if (settingsOverlay != null) settingsOverlay.gameObject.SetActive(false);
            if (controlsOverlay != null) controlsOverlay.gameObject.SetActive(false);
            if (menuButtonPanel != null) menuButtonPanel.SetActive(true);
        }

        private void Update()
        {
            if (backdropCamera != null)
            {
                float swayY = Mathf.Sin(Time.unscaledTime * 0.25f) * 2.4f;
                float swayX = Mathf.Cos(Time.unscaledTime * 0.19f) * 0.9f;
                backdropCamera.transform.rotation = Quaternion.Euler(_camBaseEuler.x + swayX, _camBaseEuler.y + swayY, _camBaseEuler.z);
            }

            if (flickeringBulkheadLight != null)
            {
                float n = Mathf.PerlinNoise(Time.unscaledTime * 9.0f, 1.5f);
                flickeringBulkheadLight.intensity = _lightBaseIntensity * (n < 0.18f ? 0.35f : Mathf.Lerp(0.85f, 1.15f, n));
            }

            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                if (settingsOverlay != null && settingsOverlay.gameObject.activeSelf)
                {
                    settingsOverlay.Close();
                }
                else if (controlsOverlay != null && controlsOverlay.gameObject.activeSelf)
                {
                    controlsOverlay.Close();
                }
                else if (quitConfirmModal != null && quitConfirmModal.activeSelf)
                {
                    OnQuitConfirmCancel();
                }
            }
        }

        private void OnPlayClicked()
        {
            GameFlowManager.Instance?.Audio.PlaySfx("slam", 0.3f);
            GameFlowManager.Instance?.StartNewGame();
        }

        private void OnSettingsClicked()
        {
            if (leftTitleScrim != null) leftTitleScrim.SetActive(false);
            if (menuButtonPanel != null) menuButtonPanel.SetActive(false);
            settingsOverlay?.Open(() =>
            {
                if (leftTitleScrim != null) leftTitleScrim.SetActive(true);
                if (menuButtonPanel != null) menuButtonPanel.SetActive(true);
            });
        }

        private void OnControlsClicked()
        {
            if (leftTitleScrim != null) leftTitleScrim.SetActive(false);
            if (menuButtonPanel != null) menuButtonPanel.SetActive(false);
            controlsOverlay?.Open(() =>
            {
                if (leftTitleScrim != null) leftTitleScrim.SetActive(true);
                if (menuButtonPanel != null) menuButtonPanel.SetActive(true);
            });
        }

        private void OnQuitClicked()
        {
            if (quitConfirmModal != null) quitConfirmModal.SetActive(true);
        }

        private void OnQuitConfirmYes()
        {
            GameFlowManager.Instance?.QuitGame();
        }

        private void OnQuitConfirmCancel()
        {
            if (quitConfirmModal != null) quitConfirmModal.SetActive(false);
        }
    }
}
