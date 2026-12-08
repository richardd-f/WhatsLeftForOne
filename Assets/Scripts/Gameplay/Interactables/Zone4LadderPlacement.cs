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

        private const float TopStepHeight = 1.35f;
        public string PromptText => _placed ? "[E] Climb toward hatch" : "[E] Place Double-Sided Ladder";

        public bool CanInteract(PlayerInteractor interactor) =>
            interactor != null &&
            interactor.Controller != null && !interactor.Controller.IsAutoMoving &&
            (_placed ? interactor.transform.position.y < transform.position.y + TopStepHeight - 0.2f :
                interactor.Inventory != null && interactor.Inventory.SelectedItem == InventoryItemId.DoubleSidedLadder);

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract(interactor)) return;
            if (_placed)
            {
                interactor.Controller.TeleportAndClimb(transform.position + Vector3.up * (TopStepHeight + 0.04f),
                    interactor.transform.eulerAngles.y, 1.2f);
                return;
            }
            if (interactor.Inventory.RemoveItem(InventoryItemId.DoubleSidedLadder))
            {
                _placed = true;
                if (placedDoubleLadderVisual != null) placedDoubleLadderVisual.SetActive(true);
                var step = gameObject.AddComponent<BoxCollider>();
                step.center = Vector3.up * (TopStepHeight - 0.06f);
                step.size = new Vector3(0.7f, 0.12f, 0.65f);
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.45f);
                interactor.Hud?.SetInteractPrompt(string.Empty, false);
            }
        }
    }
}
