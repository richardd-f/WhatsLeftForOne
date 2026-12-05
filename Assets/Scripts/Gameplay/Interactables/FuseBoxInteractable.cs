using System.Collections.Generic;
using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class FuseBoxInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform doorPivot;
        [SerializeField] private Collider closedDoorCollider;
        [SerializeField] private Collider[] socketColliders;
        [SerializeField] private Collider breakerCollider;
        [SerializeField] private GameObject[] socketBlueVisuals;
        [SerializeField] private GameObject[] socketRedVisuals;
        [SerializeField] private GameObject[] socketYellowVisuals;
        [SerializeField] private Transform breakerLever;
        [SerializeField] private Transform bulkheadDoorLeaf;
        [SerializeField] private Collider bulkheadDoorBlocker;
        [SerializeField] private Renderer statusLedRenderer;
        [SerializeField] private Light statusLedLight;
        [SerializeField] private GameObject[] unlockedPowerLights;

        private readonly InventoryItemId[] _installed = new InventoryItemId[3];
        private readonly List<InventoryItemId> _insertOrder = new List<InventoryItemId>(3);

        private bool _doorOpen;
        private bool _solved;
        private Quaternion _panelDoorTargetRot;
        private Quaternion _panelDoorBaseRot;
        private Quaternion _doorTargetRot;
        private Quaternion _leverBaseRot;
        private float _leverKickTimer;

        public bool IsDoorOpen => _doorOpen;
        public bool IsSolved => _solved;

        private void Awake()
        {
            _panelDoorBaseRot = doorPivot != null ? doorPivot.localRotation : Quaternion.identity;
            _panelDoorTargetRot = _panelDoorBaseRot;
            _leverBaseRot = breakerLever != null ? breakerLever.localRotation : Quaternion.identity;
            if (closedDoorCollider != null) closedDoorCollider.enabled = !_doorOpen && !_solved;
            SetInnerCollidersEnabled(_doorOpen && !_solved);
            RefreshSocketVisuals();
        }

        public void Configure(
            Transform panelDoorPivot,
            Collider doorCol,
            Collider[] bayColliders,
            Collider leverCol,
            GameObject[] blueVis,
            GameObject[] redVis,
            GameObject[] yellowVis,
            Transform lever,
            Transform doorLeaf,
            Collider doorBlocker,
            Renderer ledRend,
            Light ledLight,
            GameObject[] powerLights)
        {
            doorPivot = panelDoorPivot;
            closedDoorCollider = doorCol;
            socketColliders = bayColliders;
            breakerCollider = leverCol;
            socketBlueVisuals = blueVis;
            socketRedVisuals = redVis;
            socketYellowVisuals = yellowVis;
            breakerLever = lever;
            bulkheadDoorLeaf = doorLeaf;
            bulkheadDoorBlocker = doorBlocker;
            statusLedRenderer = ledRend;
            statusLedLight = ledLight;
            unlockedPowerLights = powerLights;

            _panelDoorBaseRot = doorPivot != null ? doorPivot.localRotation : Quaternion.identity;
            _panelDoorTargetRot = _panelDoorBaseRot;
            _leverBaseRot = breakerLever != null ? breakerLever.localRotation : Quaternion.identity;

            if (closedDoorCollider != null) closedDoorCollider.enabled = true;
            SetInnerCollidersEnabled(false);
            RefreshSocketVisuals();
        }

        public static bool IsFuse(InventoryItemId id)
        {
            return id == InventoryItemId.RedFuse ||
                   id == InventoryItemId.YellowFuse ||
                   id == InventoryItemId.BlueFuse;
        }

        public static string BayLabel(int bayIndex)
        {
            return bayIndex switch
            {
                0 => "I (Left)",
                1 => "II (Center)",
                2 => "III (Right)",
                _ => "?"
            };
        }

        public InventoryItemId GetInstalled(int bayIndex)
        {
            return bayIndex >= 0 && bayIndex < _installed.Length ? _installed[bayIndex] : InventoryItemId.None;
        }

        public string PromptText => "[E] Open Auxiliary Fuse Panel";

        public bool CanInteract(PlayerInteractor interactor) => !_doorOpen && !_solved;

        public void Interact(PlayerInteractor interactor)
        {
            if (_doorOpen || _solved) return;
            _doorOpen = true;
            _panelDoorTargetRot = _panelDoorBaseRot * Quaternion.Euler(0f, 95f, 0f);
            if (closedDoorCollider != null) closedDoorCollider.enabled = false;
            SetInnerCollidersEnabled(true);

            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.30f);
            interactor.Hud?.ShowSubtitle("Fuse panel unlatched. Bays I, II, and III are empty.", 3.4f);
        }

        public void InteractSocket(int bayIndex, PlayerInteractor interactor)
        {
            if (_solved || !_doorOpen || bayIndex < 0 || bayIndex >= 3) return;
            var inv = interactor.Inventory;

            InventoryItemId existing = _installed[bayIndex];
            if (existing != InventoryItemId.None)
            {
                _installed[bayIndex] = InventoryItemId.None;
                _insertOrder.Remove(existing);
                inv?.AddItem(existing);
                RefreshSocketVisuals();
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.25f);
                interactor.Hud?.ShowSubtitle($"Removed {ItemCatalog.Get(existing).DisplayName} from Bay {BayLabel(bayIndex)}.", 2.6f);
                return;
            }

            InventoryItemId held = inv != null ? inv.SelectedItem : InventoryItemId.None;
            if (!IsFuse(held))
            {
                interactor.Hud?.ShowSubtitle($"Hold a fuse first ([TAB] or [1–6]) to insert into Bay {BayLabel(bayIndex)}.", 3.0f);
                return;
            }

            if (inv.RemoveItem(held))
            {
                _installed[bayIndex] = held;
                _insertOrder.Add(held);
                RefreshSocketVisuals();
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.32f);
                interactor.Hud?.ShowSubtitle($"Inserted {ItemCatalog.Get(held).DisplayName} into Bay {BayLabel(bayIndex)}.", 2.6f);
            }
        }

        public void PullBreakerLever(PlayerInteractor interactor)
        {
            if (_solved || !_doorOpen) return;

            int count = 0;
            for (int i = 0; i < 3; i++)
            {
                if (_installed[i] != InventoryItemId.None) count++;
            }

            if (count < 3)
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.2f);
                interactor.Hud?.ShowSubtitle("All three fuse bays (I, II, III) must be seated before pulling the Master Breaker.", 3.4f);
                return;
            }

            bool baysMatch =
                _installed[0] == InventoryItemId.YellowFuse &&
                _installed[1] == InventoryItemId.RedFuse &&
                _installed[2] == InventoryItemId.BlueFuse;

            bool orderMatches =
                _insertOrder.Count == 3 &&
                _insertOrder[0] == InventoryItemId.BlueFuse &&
                _insertOrder[1] == InventoryItemId.YellowFuse &&
                _insertOrder[2] == InventoryItemId.RedFuse;

            if (baysMatch && orderMatches)
            {
                CompletePuzzle(interactor);
                return;
            }

            // Fault: recoil lever and eject all 3 fuses back into player's inventory
            _leverKickTimer = 0.35f;
            var inv = interactor.Inventory;
            for (int i = 0; i < 3; i++)
            {
                if (_installed[i] != InventoryItemId.None)
                {
                    inv?.AddItem(_installed[i]);
                    _installed[i] = InventoryItemId.None;
                }
            }
            _insertOrder.Clear();
            RefreshSocketVisuals();

            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.6f);

            if (!baysMatch)
            {
                interactor.Hud?.ShowSubtitle("BREAKER TRIPPED — Bus routing fault! Fuses ejected. Check the Auxiliary Bus Log.", 4.2f);
            }
            else
            {
                interactor.Hud?.ShowSubtitle("STARTUP SURGE — Sequence fault! Bays matched, but cartridges must seat from lowest amperage to highest.", 4.6f);
            }
        }

        private void CompletePuzzle(PlayerInteractor interactor)
        {
            _solved = true;
            SetInnerCollidersEnabled(false);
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

        private void SetInnerCollidersEnabled(bool state)
        {
            if (socketColliders != null)
            {
                foreach (var c in socketColliders)
                {
                    if (c != null) c.enabled = state;
                }
            }
            if (breakerCollider != null) breakerCollider.enabled = state;
        }

        private void RefreshSocketVisuals()
        {
            for (int i = 0; i < 3; i++)
            {
                InventoryItemId id = _installed[i];
                if (socketBlueVisuals != null && i < socketBlueVisuals.Length && socketBlueVisuals[i] != null)
                {
                    socketBlueVisuals[i].SetActive(id == InventoryItemId.BlueFuse);
                }
                if (socketRedVisuals != null && i < socketRedVisuals.Length && socketRedVisuals[i] != null)
                {
                    socketRedVisuals[i].SetActive(id == InventoryItemId.RedFuse);
                }
                if (socketYellowVisuals != null && i < socketYellowVisuals.Length && socketYellowVisuals[i] != null)
                {
                    socketYellowVisuals[i].SetActive(id == InventoryItemId.YellowFuse);
                }
            }
        }

        private void Update()
        {
            if (_doorOpen && doorPivot != null)
            {
                doorPivot.localRotation = Quaternion.Slerp(doorPivot.localRotation, _panelDoorTargetRot, Time.deltaTime * 6f);
            }

            if (breakerLever != null)
            {
                if (_solved)
                {
                    Quaternion target = _leverBaseRot * Quaternion.Euler(-55f, 0f, 0f);
                    breakerLever.localRotation = Quaternion.Slerp(breakerLever.localRotation, target, Time.deltaTime * 8f);
                }
                else if (_leverKickTimer > 0f)
                {
                    _leverKickTimer -= Time.deltaTime;
                    Quaternion kick = _leverBaseRot * Quaternion.Euler(-28f * (_leverKickTimer / 0.35f), 0f, 0f);
                    breakerLever.localRotation = kick;
                }
                else
                {
                    breakerLever.localRotation = Quaternion.Slerp(breakerLever.localRotation, _leverBaseRot, Time.deltaTime * 10f);
                }
            }

            if (_solved && bulkheadDoorLeaf != null)
            {
                bulkheadDoorLeaf.localRotation = Quaternion.Slerp(bulkheadDoorLeaf.localRotation, _doorTargetRot, Time.deltaTime * 2.5f);
            }
        }
    }
}
