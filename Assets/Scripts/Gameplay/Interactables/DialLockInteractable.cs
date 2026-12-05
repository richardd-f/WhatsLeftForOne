using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class DialLockInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform cameraFocusAnchor;
        [SerializeField] private Transform gateLeaf;
        [SerializeField] private Collider gateBlocker;
        [SerializeField] private GameObject lockVisualRoot;
        [SerializeField] private int[] combination = { 6, 8, 3 };

        private bool _unlocked;
        private Quaternion _gateTargetRot;

        public void Configure(Transform focusAnchor, Transform meshGateLeaf, Collider blocker, GameObject lockObj, int[] code = null)
        {
            cameraFocusAnchor = focusAnchor;
            gateLeaf = meshGateLeaf;
            gateBlocker = blocker;
            lockVisualRoot = lockObj;
            if (code != null && code.Length == 3) combination = code;
        }

        public string PromptText => _unlocked ? "Gate Unlocked" : "[E] Unlock 3-Wheel Padlock";

        public bool CanInteract(PlayerInteractor interactor) => !_unlocked && interactor.DialLockUI != null;

        public void Interact(PlayerInteractor interactor)
        {
            if (_unlocked || interactor.DialLockUI == null) return;
            interactor.DialLockUI.Open(this, interactor, cameraFocusAnchor, combination);
        }

        public void UnlockGate(PlayerInteractor interactor)
        {
            if (_unlocked) return;
            _unlocked = true;
            if (lockVisualRoot != null)
            {
                foreach (var r in lockVisualRoot.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
                foreach (var c in lockVisualRoot.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            }
            if (gateBlocker != null) gateBlocker.enabled = false;
            if (gateLeaf != null) _gateTargetRot = gateLeaf.localRotation * Quaternion.Euler(0f, 85f, 0f);

            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.PuzzlesSolvedCount = Mathf.Max(GameFlowManager.Instance.PuzzlesSolvedCount, 3);
                GameFlowManager.Instance.Audio.PlaySfx("slam", 0.6f);
            }

            interactor.Hallucination?.SetLevel(3);
            interactor.Hud?.ShowSubtitle("Padlock snapped open! Water is rising fast in the pump chamber below!", 4.2f);
        }

        private void Update()
        {
            if (!_unlocked || gateLeaf == null) return;
            gateLeaf.localRotation = Quaternion.Slerp(gateLeaf.localRotation, _gateTargetRot, Time.deltaTime * 2.5f);
        }
    }
}
