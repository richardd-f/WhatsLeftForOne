using System.Collections;
using BunkerEscape.Core;
using BunkerEscape.Gameplay.Interactables;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class EscapeHatchInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject repairedWheelVisual;
        [SerializeField] private Transform hatchLid;
        [SerializeField] private Zone4LadderPlacement requiredCenterLadder;
        private bool _triggered;
        private bool _cranking;
        private bool _openingLid;
        private Quaternion _lidTargetRot;

        public void Configure(GameObject mountedWheel, Transform lid, Zone4LadderPlacement centerLadder = null)
        {
            repairedWheelVisual = mountedWheel;
            hatchLid = lid;
            requiredCenterLadder = centerLadder;
            if (repairedWheelVisual != null) repairedWheelVisual.SetActive(false);
        }

        public string PromptText => "[E] Mount Wheel & Crank Overhead Hatch";

        public bool CanInteract(PlayerInteractor interactor) => !_triggered;

        public void Interact(PlayerInteractor interactor)
        {
            if (_triggered) return;
            if (requiredCenterLadder != null && !requiredCenterLadder.IsPlaced)
            {
                interactor.Hud?.ShowSubtitle("Too high to reach.", 2.6f);
                return;
            }
            var inv = interactor.Inventory;

            if (inv != null && inv.SelectedItem == InventoryItemId.RepairedHatchWheel)
            {
                inv.RemoveItem(InventoryItemId.RepairedHatchWheel);
                _triggered = true;
                StartCoroutine(EscapeSequenceRoutine(interactor));
                return;
            }

            if (inv != null && inv.HasItem(InventoryItemId.RepairedHatchWheel))
            {
                interactor.Hud?.ShowSubtitle("Hold the Repaired Hatch Wheel ([TAB] or [1–6]) to mount it onto the spindle.", 3.6f);
                return;
            }

            if (inv != null && inv.HasItem(InventoryItemId.DetachedHandwheel))
            {
                interactor.Hud?.ShowSubtitle("The loose wheel slips freely on the spindle.", 3.4f);
                return;
            }

            interactor.Hud?.ShowSubtitle("The ceiling hatch spindle is bare. Its handwheel has sheared off.", 4.0f);
        }

        public void PlayFloodKnocks()
        {
            StartCoroutine(KnockRoutine());
        }

        private IEnumerator KnockRoutine()
        {
            var clip = GameFlowManager.Instance?.Audio.GetClip("slam");
            if (clip == null) yield break;
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = 5f;
            source.pitch = 1.35f;
            source.volume = 0.7f * SettingsData.MasterVolume * SettingsData.SfxVolume;
            for (int knock = 0; knock < 3; knock++)
            {
                source.Play();
                yield return new WaitForSeconds(0.17f);
                source.Stop();
                yield return new WaitForSeconds(0.21f);
            }
            Destroy(source);
        }

        private IEnumerator EscapeSequenceRoutine(PlayerInteractor interactor)
        {
            if (repairedWheelVisual != null) repairedWheelVisual.SetActive(true);

            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.PuzzlesSolvedCount = 4;
                GameFlowManager.Instance.Audio.PlaySfx("slam", 0.55f);
            }

            interactor.Hud?.ShowSubtitle("Come on, turn! Please, just turn!", 2.5f);
            yield return new WaitForSeconds(0.9f);

            _cranking = true;
            yield return new WaitForSeconds(0.55f);
            _openingLid = true;
            if (hatchLid != null) _lidTargetRot = hatchLid.localRotation * Quaternion.Euler(85f, 0f, 0f);
            yield return new WaitForSeconds(0.75f);

            GameFlowManager.Instance?.TriggerMeadowEnding();
        }

        private void Update()
        {
            if (_cranking && repairedWheelVisual != null)
            {
                repairedWheelVisual.transform.Rotate(0f, 180f * Time.deltaTime, 0f, Space.Self);
            }
            if (_openingLid && hatchLid != null)
            {
                hatchLid.localRotation = Quaternion.Slerp(hatchLid.localRotation, _lidTargetRot, Time.deltaTime * 2.5f);
            }
        }
    }
}
