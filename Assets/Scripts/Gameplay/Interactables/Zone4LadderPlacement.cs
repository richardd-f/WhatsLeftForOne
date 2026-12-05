using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay.Interactables
{
    public sealed class Zone4LadderPlacement : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject placedDoubleLadderVisual;
        [SerializeField] private Collider placementCollider;
        private bool _placed;

        public bool IsPlaced => _placed;

        public void Configure(GameObject placedVisual, Collider triggerCol)
        {
            placedDoubleLadderVisual = placedVisual;
            placementCollider = triggerCol;
            _placed = false;
            if (placedDoubleLadderVisual != null) placedDoubleLadderVisual.SetActive(false);
            if (placementCollider != null) placementCollider.enabled = true;
        }

        private void Awake()
        {
            if (placedDoubleLadderVisual != null) placedDoubleLadderVisual.SetActive(_placed);
            if (placementCollider != null) placementCollider.enabled = !_placed;
        }

        public string PromptText => "[E] Place Double-Sided Ladder";

        public bool CanInteract(PlayerInteractor interactor) =>
            !_placed &&
            interactor != null &&
            interactor.Inventory != null &&
            interactor.Inventory.SelectedItem == InventoryItemId.DoubleSidedLadder;

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract(interactor)) return;
            if (interactor.Inventory.RemoveItem(InventoryItemId.DoubleSidedLadder))
            {
                _placed = true;
                if (placedDoubleLadderVisual != null) placedDoubleLadderVisual.SetActive(true);
                if (placementCollider != null) placementCollider.enabled = false;
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.45f);
                interactor.Hud?.SetInteractPrompt(string.Empty, false);
            }
        }
    }
}
