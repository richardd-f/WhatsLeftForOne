using BunkerEscape.Core;
using BunkerEscape.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerEscape.UI
{
    public sealed class DialLockUIController : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI[] digitTexts;
        [SerializeField] private UnityEngine.UI.Button[] upButtons;
        [SerializeField] private UnityEngine.UI.Button[] downButtons;
        [SerializeField] private UnityEngine.UI.Button stepBackButton;
        [SerializeField] private Transform[] drumMeshes;

        private readonly int[] _digits = { 0, 0, 0 };
        private int[] _solution = { 4, 1, 7 };
        private int _selectedDrum;
        private DialLockInteractable _owner;
        private PlayerInteractor _interactor;
        private bool _isBusy;

        public void RegisterDrumMeshes(Transform[] meshes)
        {
            drumMeshes = meshes;
        }

        public void Configure(
            TMPro.TextMeshProUGUI[] texts,
            UnityEngine.UI.Button[] ups,
            UnityEngine.UI.Button[] downs,
            UnityEngine.UI.Button backBtn,
            Transform[] meshes)
        {
            digitTexts = texts;
            upButtons = ups;
            downButtons = downs;
            stepBackButton = backBtn;
            drumMeshes = meshes;
        }

        private void Awake()
        {
            if (upButtons != null)
            {
                for (int i = 0; i < upButtons.Length; i++)
                {
                    int idx = i;
                    if (upButtons[i] != null) upButtons[i].onClick.AddListener(() => RotateDrum(idx, 1));
                }
            }
            if (downButtons != null)
            {
                for (int i = 0; i < downButtons.Length; i++)
                {
                    int idx = i;
                    if (downButtons[i] != null) downButtons[i].onClick.AddListener(() => RotateDrum(idx, -1));
                }
            }
            if (stepBackButton != null) stepBackButton.onClick.AddListener(StepBack);
            gameObject.SetActive(false);
        }

        public void Open(DialLockInteractable owner, PlayerInteractor interactor, Transform focusAnchor, int[] solutionDigits)
        {
            if (_isBusy) return;
            _owner = owner;
            _interactor = interactor;
            _solution = solutionDigits ?? new[] { 4, 1, 7 };
            _isBusy = true;

            GameFlowManager.Instance?.SetState(GameState.DialLockOverlay);
            RefreshDigits();

            if (interactor.Controller != null && focusAnchor != null)
            {
                interactor.Controller.BlendCameraToTarget(focusAnchor, 0.35f, () =>
                {
                    _isBusy = false;
                    gameObject.SetActive(true);
                });
            }
            else
            {
                _isBusy = false;
                gameObject.SetActive(true);
            }
        }

        private void Update()
        {
            if (!gameObject.activeSelf || _isBusy) return;
            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame) _selectedDrum = (_selectedDrum + 2) % 3;
            if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame) _selectedDrum = (_selectedDrum + 1) % 3;
            if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame) RotateDrum(_selectedDrum, 1);
            if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame) RotateDrum(_selectedDrum, -1);
        }

        private void RotateDrum(int index, int delta)
        {
            if (index < 0 || index >= 3 || _isBusy) return;
            _digits[index] = (_digits[index] + delta + 10) % 10;
            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.2f);
            RefreshDigits();

            if (_digits[0] == _solution[0] && _digits[1] == _solution[1] && _digits[2] == _solution[2])
            {
                _owner?.UnlockGate(_interactor);
                StepBack();
            }
        }

        private void RefreshDigits()
        {
            for (int i = 0; i < 3; i++)
            {
                if (digitTexts != null && i < digitTexts.Length && digitTexts[i] != null)
                {
                    digitTexts[i].text = _digits[i].ToString();
                }
                if (drumMeshes != null && i < drumMeshes.Length && drumMeshes[i] != null)
                {
                    drumMeshes[i].localRotation = Quaternion.Euler(_digits[i] * 36f, 0f, 0f);
                }
            }
        }

        public void StepBack()
        {
            if (_isBusy) return;
            _isBusy = true;
            gameObject.SetActive(false);

            if (_interactor != null && _interactor.Controller != null)
            {
                _interactor.Controller.RestoreCameraFromTarget(0.30f, () =>
                {
                    _isBusy = false;
                    GameFlowManager.Instance?.SetState(GameState.Playing);
                });
            }
            else
            {
                _isBusy = false;
                GameFlowManager.Instance?.SetState(GameState.Playing);
            }
        }
    }
}
