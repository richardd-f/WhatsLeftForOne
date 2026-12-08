using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class LadderInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Vector3 mountBottomPos;
        [SerializeField] private Vector3 mountTopPos;
        [SerializeField] private Vector3 exitTopPos;
        [SerializeField] private Vector3 exitBottomPos;
        [SerializeField] private float ladderFacingYaw;
        [SerializeField] private float topExitYaw = 180f;
        [SerializeField] private float bottomExitYaw = 180f;
        [SerializeField] private float climbDuration = 2.0f;
        [SerializeField] private bool isTakeable = true;

        private bool _isTopApproach;
        private bool _taken;
        private bool _shaftClosed;

        public void CloseFloodedShaft(Transform floodRoot)
        {
            _shaftClosed = true;
            // Keep the upper landing solid even after the player takes the ladder.
            var cover = new GameObject("Flooded shaft landing");
            cover.transform.SetParent(floodRoot, true);
            cover.transform.position = new Vector3(mountTopPos.x, mountTopPos.y - 0.32f, mountTopPos.z + 0.22f);
            cover.AddComponent<BoxCollider>().size = new Vector3(1.5f, 0.2f, 1.65f);
        }

        public void ConfigureTwoWay(
            Vector3 bottomMount,
            Vector3 topMount,
            Vector3 topExit,
            Vector3 bottomExit,
            float facingYaw = 0f,
            float exitTopYaw = 180f,
            float exitBottomYaw = 180f,
            float duration = 2.0f,
            bool takeable = true)
        {
            mountBottomPos = bottomMount;
            mountTopPos = topMount;
            exitTopPos = topExit;
            exitBottomPos = bottomExit;
            ladderFacingYaw = facingYaw;
            topExitYaw = exitTopYaw;
            bottomExitYaw = exitBottomYaw;
            climbDuration = duration;
            isTakeable = takeable;
        }

        public bool CanTake(PlayerInteractor interactor) =>
            isTakeable && !_taken &&
            interactor != null &&
            interactor.transform.position.y > 2.0f &&
            interactor.Inventory != null &&
            !interactor.Inventory.HasItem(InventoryItemId.SingleLadder);

        public string PromptText => _isTopApproach
            && _shaftClosed ? "Pump chamber flooded  [F] Take Ladder" : _isTopApproach
            ? (isTakeable && !_taken
                ? "[E] Climb Down Ladder  •  [F] Take Ladder"
                : "[E] Climb Down Ladder to Pump Chamber")
            : "[E] Climb Ladder to Upper Mezzanine";

        public bool CanInteract(PlayerInteractor interactor)
        {
            if (_taken || interactor.Controller == null || interactor.Controller.IsAutoMoving) return false;
            _isTopApproach = interactor.transform.position.y > 2.0f;
            return true;
        }

        public void TakeLadder(PlayerInteractor interactor)
        {
            if (!CanTake(interactor)) return;
            if (interactor.Inventory.AddItem(InventoryItemId.SingleLadder))
            {
                _taken = true;
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.38f);
                interactor.Hud?.SetInteractPrompt(string.Empty, false);
                gameObject.SetActive(false);
            }
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (interactor.Controller == null || interactor.Controller.IsAutoMoving) return;
            bool climbingUp = !_isTopApproach;
            if (!climbingUp && _shaftClosed) return;

            if (climbingUp)
            {
                interactor.Controller.ClimbLadderPath(
                    mountBottomPos, mountTopPos, exitTopPos,
                    ladderFacingYaw, topExitYaw, climbDuration, true);
            }
            else
            {
                interactor.Controller.ClimbLadderPath(
                    mountTopPos, mountBottomPos, exitBottomPos,
                    ladderFacingYaw, bottomExitYaw, climbDuration, false);
            }
        }
    }
}
