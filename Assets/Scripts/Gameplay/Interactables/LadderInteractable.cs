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

        private bool _isTopApproach;

        public void ConfigureTwoWay(
            Vector3 bottomMount,
            Vector3 topMount,
            Vector3 topExit,
            Vector3 bottomExit,
            float facingYaw = 0f,
            float exitTopYaw = 180f,
            float exitBottomYaw = 180f,
            float duration = 2.0f)
        {
            mountBottomPos = bottomMount;
            mountTopPos = topMount;
            exitTopPos = topExit;
            exitBottomPos = bottomExit;
            ladderFacingYaw = facingYaw;
            topExitYaw = exitTopYaw;
            bottomExitYaw = exitBottomYaw;
            climbDuration = duration;
        }

        public string PromptText => _isTopApproach
            ? "[E] Climb Down Ladder to Pump Chamber"
            : "[E] Climb Ladder to Upper Mezzanine";

        public bool CanInteract(PlayerInteractor interactor)
        {
            if (interactor.Controller == null || interactor.Controller.IsAutoMoving) return false;
            _isTopApproach = interactor.transform.position.y > 2.0f;
            return true;
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (interactor.Controller == null || interactor.Controller.IsAutoMoving) return;
            bool climbingUp = !_isTopApproach;
            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("footsteps", 0.45f);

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
