using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class FuseBoxInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject redFuseVisual;
        [SerializeField] private GameObject yellowFuseVisual;
        [SerializeField] private Transform breakerLever;
        [SerializeField] private Transform bulkheadDoorLeaf;
        [SerializeField] private Collider bulkheadDoorBlocker;
        [SerializeField] private Renderer statusLedRenderer;
        [SerializeField] private Light statusLedLight;
        [SerializeField] private GameObject[] unlockedPowerLights;

        private bool _hasRed;
        private bool _hasYellow;
        private bool _solved;
        private bool _openingDoor;
        private Quaternion _doorTargetRot;
        private Vector3 _leverTargetEuler;

        public void Configure(
            GameObject redVis,
            GameObject yellowVis,
            Transform lever,
            Transform doorLeaf,
            Collider doorCol,
            Renderer ledRend,
            Light ledLight,
            GameObject[] powerLights)
        {
            redFuseVisual = redVis;
            yellowFuseVisual = yellowVis;
            breakerLever = lever;
            bulkheadDoorLeaf = doorLeaf;
            bulkheadDoorBlocker = doorCol;
            statusLedRenderer = ledRend;
            statusLedLight = ledLight;
            unlockedPowerLights = powerLights;
            if (redFuseVisual != null) redFuseVisual.SetActive(false);
            if (yellowFuseVisual != null) yellowFuseVisual.SetActive(false);
        }

        public string PromptText
        {
            get
            {
                if (_solved) return "Power Restored";
                if (!_hasRed || !_hasYellow) return "[E] Insert Missing Fuses";
                return "[E] Pull Master Breaker Lever";
            }
        }

        public bool CanInteract(PlayerInteractor interactor) => !_solved;

        public void Interact(PlayerInteractor interactor)
        {
            if (_solved) return;

            var inv = interactor.Inventory;
            bool insertedAny = false;

            if (!_hasRed && inv != null && inv.RemoveItem(InventoryItemId.RedFuse))
            {
                _hasRed = true;
                if (redFuseVisual != null) redFuseVisual.SetActive(true);
                insertedAny = true;
            }

            if (!_hasYellow && inv != null && inv.RemoveItem(InventoryItemId.YellowFuse))
            {
                _hasYellow = true;
                if (yellowFuseVisual != null) yellowFuseVisual.SetActive(true);
                insertedAny = true;
            }

            if (insertedAny)
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.35f);
                if (!_hasRed || !_hasYellow)
                {
                    string missing = !_hasRed ? "Red Fuse (check Supply Shelf)" : "Yellow Fuse (check on top of the Supply Crate in the East Alcove)";
                    interactor.Hud?.ShowSubtitle($"Fuse socketed. Still missing: {missing}.", 3.5f);
                    return;
                }
                interactor.Hud?.ShowSubtitle("All three fuses slotted. Pulling Master Breaker Lever...", 2.8f);
                CompletePuzzle(interactor);
                return;
            }

            if (_hasRed && _hasYellow)
            {
                CompletePuzzle(interactor);
            }
            else
            {
                interactor.Hud?.ShowSubtitle("Blue fuse is intact. Find the Red and Yellow fuses in the airlock.", 3.6f);
            }
        }

        private void CompletePuzzle(PlayerInteractor interactor)
        {
            _solved = true;
            _openingDoor = true;
            if (breakerLever != null) _leverTargetEuler = new Vector3(-55f, 0f, 0f);
            if (bulkheadDoorLeaf != null) _doorTargetRot = bulkheadDoorLeaf.localRotation * Quaternion.Euler(0f, -95f, 0f);
            if (bulkheadDoorBlocker != null) bulkheadDoorBlocker.enabled = false;

            if (statusLedRenderer != null && statusLedRenderer.material != null)
            {
                statusLedRenderer.material.color = RetroPalette.AccentGreen;
                statusLedRenderer.material.SetColor("_EmissionColor", RetroPalette.AccentGreen * 2.5f);
            }
            if (statusLedLight != null) statusLedLight.color = RetroPalette.AccentGreen;

            if (unlockedPowerLights != null)
            {
                foreach (var obj in unlockedPowerLights)
                {
                    if (obj != null) obj.SetActive(true);
                }
            }

            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.PuzzlesSolvedCount = Mathf.Max(GameFlowManager.Instance.PuzzlesSolvedCount, 1);
                GameFlowManager.Instance.Audio.PlaySfx("slam", 0.55f);
            }

            interactor.Hallucination?.SetLevel(1);
            interactor.Hud?.ShowSubtitle("Auxiliary power restored — Bulkhead Door A unlocked. (...did someone whisper ahead?)", 4.2f);
        }

        private void Update()
        {
            if (!_openingDoor) return;
            if (breakerLever != null)
            {
                breakerLever.localRotation = Quaternion.Slerp(breakerLever.localRotation, Quaternion.Euler(_leverTargetEuler), Time.deltaTime * 8f);
            }
            if (bulkheadDoorLeaf != null)
            {
                bulkheadDoorLeaf.localRotation = Quaternion.Slerp(bulkheadDoorLeaf.localRotation, _doorTargetRot, Time.deltaTime * 2.5f);
            }
        }
    }
}
