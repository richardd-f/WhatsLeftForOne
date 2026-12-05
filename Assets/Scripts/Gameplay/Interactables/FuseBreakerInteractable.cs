using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class FuseBreakerInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private FuseBoxInteractable fuseBox;

        public void Configure(FuseBoxInteractable owner)
        {
            fuseBox = owner;
        }

        public string PromptText => "[E] Pull Master Breaker Lever";

        public bool CanInteract(PlayerInteractor interactor) =>
            fuseBox != null && fuseBox.IsDoorOpen && !fuseBox.IsSolved;

        public void Interact(PlayerInteractor interactor)
        {
            fuseBox?.PullBreakerLever(interactor);
        }
    }
}
