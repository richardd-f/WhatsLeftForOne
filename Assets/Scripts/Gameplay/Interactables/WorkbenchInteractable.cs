using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class WorkbenchInteractable : MonoBehaviour, IInteractable
    {
        public string PromptText => "[E] Use Assembly Workbench (Combine Parts)";

        public bool CanInteract(PlayerInteractor interactor) => interactor.InventoryUI != null;

        public void Interact(PlayerInteractor interactor)
        {
            interactor.InventoryUI?.Open(true);
        }
    }
}
