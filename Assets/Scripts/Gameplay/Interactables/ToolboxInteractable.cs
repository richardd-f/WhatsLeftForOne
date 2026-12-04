using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class ToolboxInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform toolboxLid;
        [SerializeField] private Collider ownCollider;
        [SerializeField] private GameObject pinInsideObject;

        private bool _opened;
        private Quaternion _lidTargetRot;

        public void Configure(Transform lid, Collider boxCollider, GameObject pinObject)
        {
            toolboxLid = lid;
            ownCollider = boxCollider;
            pinInsideObject = pinObject;
            if (pinInsideObject != null) pinInsideObject.SetActive(false);
        }

        public string PromptText => "[E] Open Red Wall Toolbox";

        public bool CanInteract(PlayerInteractor interactor) => !_opened;

        public void Interact(PlayerInteractor interactor)
        {
            if (_opened) return;
            _opened = true;
            if (toolboxLid != null) _lidTargetRot = toolboxLid.localRotation * Quaternion.Euler(-110f, 0f, 0f);
            if (ownCollider != null) ownCollider.enabled = false;
            if (pinInsideObject != null) pinInsideObject.SetActive(true);

            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.35f);
            interactor.Hud?.ShowSubtitle("Toolbox unlatched — there's a Steel Locking Pin inside.", 3.2f);
        }

        private void Update()
        {
            if (!_opened || toolboxLid == null) return;
            toolboxLid.localRotation = Quaternion.Slerp(toolboxLid.localRotation, _lidTargetRot, Time.deltaTime * 6f);
        }
    }
}
