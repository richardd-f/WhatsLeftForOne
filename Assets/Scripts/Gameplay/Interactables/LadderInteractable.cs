using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class LadderInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptLabel = "Climb 5m Ladder to Mezzanine";
        [SerializeField] private Vector3 destinationWorldPos;
        [SerializeField] private float destinationYawDegrees;
        [SerializeField] private float climbDuration = 1.6f;

        public void Configure(string label, Vector3 targetPos, float targetYawDeg, float duration = 1.6f)
        {
            promptLabel = label;
            destinationWorldPos = targetPos;
            destinationYawDegrees = targetYawDeg;
            climbDuration = duration;
        }

        public string PromptText => $"[E] {promptLabel}";

        public bool CanInteract(PlayerInteractor interactor) => interactor.Controller != null;

        public void Interact(PlayerInteractor interactor)
        {
            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("footsteps", 0.6f);
            interactor.Controller.TeleportAndClimb(destinationWorldPos, destinationYawDegrees, climbDuration);
        }
    }
}
