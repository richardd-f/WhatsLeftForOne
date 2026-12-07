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
        [SerializeField] private Vector3 leverOffEuler = new Vector3(135f, 0f, 0f);
        [SerializeField] private Vector3 leverOnEuler = new Vector3(45f, 0f, 0f);
        [SerializeField] private Zone1Co2System co2System;

        private readonly InventoryItemId[] _installed = new InventoryItemId[3];
        private readonly List<InventoryItemId> _insertOrder = new List<InventoryItemId>(3);

        private bool _doorOpen;
        private bool _solved;
        private bool _doorUnlocked;
        private Quaternion _panelDoorTargetRot;
        private Quaternion _panelDoorBaseRot;
        private Quaternion _doorTargetRot;
        private float _leverTripTimer;
        private bool _tripFaultPending;
        private string _tripFaultMessage;
        private PlayerInteractor _tripInteractor;

        public bool IsDoorOpen => _doorOpen;
        public bool IsSolved => _solved;
        public bool IsTripping => _leverTripTimer > 0f;

        private void Awake()
        {
            _panelDoorBaseRot = doorPivot != null ? doorPivot.localRotation : Quaternion.identity;
            _panelDoorTargetRot = _panelDoorBaseRot;
            if (breakerLever != null) breakerLever.localRotation = Quaternion.Euler(_solved ? leverOnEuler : leverOffEuler);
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
            GameObject[] powerLights,
            Zone1Co2System co2 = null)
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
            co2System = co2;

            _panelDoorBaseRot = doorPivot != null ? doorPivot.localRotation : Quaternion.identity;
            _panelDoorTargetRot = _panelDoorBaseRot;
            if (breakerLever != null) breakerLever.localRotation = Quaternion.Euler(leverOffEuler);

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
            interactor.Hud?.ShowSubtitle("Fuse panel unlatched.", 2.6f);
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
                interactor.Hud?.ShowSubtitle("Breaker won't hold with empty bays.", 2.8f);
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

            // Fault: switch swings UP toward ON, trips at 0.22s, ejects fuses, and snaps back DOWN to OFF
            _leverTripTimer = 0.55f;
            _tripFaultPending = true;
            _tripInteractor = interactor;
            _tripFaultMessage = "Breaker tripped. Fuses kicked out.";
        }

        private void ExecuteBreakerTrip()
        {
            _tripFaultPending = false;
            var inv = _tripInteractor != null ? _tripInteractor.Inventory : null;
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
            if (_tripInteractor != null && !string.IsNullOrEmpty(_tripFaultMessage))
            {
                _tripInteractor.Hud?.ShowSubtitle(_tripFaultMessage, 4.4f);
            }
        }

        public void SetCo2System(Zone1Co2System co2)
        {
            co2System = co2;
        }

        private void CompletePuzzle(PlayerInteractor interactor)
        {
            _solved = true;
            SetInnerCollidersEnabled(false);

            if (co2System != null)
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.40f);
                co2System.ActivateVentilation(interactor);
                interactor?.Hud?.ShowSubtitle("Breaker ON — Zone 1 ventilation fan spinning up...", 3.0f);
                return;
            }

            UnlockBulkheadDoor(interactor);
        }

        public void UnlockBulkheadDoor(PlayerInteractor interactor)
        {
            if (_doorUnlocked) return;
            _doorUnlocked = true;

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

            interactor?.Hallucination?.SetLevel(1);
            interactor?.Hud?.ShowSubtitle("CO2 levels dropping — Bulkhead Door A unlocked. (...did someone whisper ahead?)", 4.2f);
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
                Quaternion offRot = Quaternion.Euler(leverOffEuler);
                Quaternion onRot = Quaternion.Euler(leverOnEuler);
                if (_solved)
                {
                    breakerLever.localRotation = Quaternion.Slerp(breakerLever.localRotation, onRot, Time.deltaTime * 10f);
                }
                else if (_leverTripTimer > 0f)
                {
                    _leverTripTimer -= Time.deltaTime;
                    if (_leverTripTimer > 0.33f)
                    {
                        // Phase 1 (0.55 -> 0.33): swing UP toward ON
                        float tUp = Mathf.Clamp01((0.55f - _leverTripTimer) / 0.22f);
                        breakerLever.localRotation = Quaternion.Slerp(offRot, onRot, tUp);
                    }
                    else
                    {
                        if (_tripFaultPending) ExecuteBreakerTrip();
                        // Phase 2 (0.33 -> 0.0): snap sharply back DOWN to OFF
                        float tDown = Mathf.Clamp01((0.33f - _leverTripTimer) / 0.24f);
                        breakerLever.localRotation = Quaternion.Slerp(onRot, offRot, tDown * tDown);
                    }
                }
                else
                {
                    breakerLever.localRotation = Quaternion.Slerp(breakerLever.localRotation, offRot, Time.deltaTime * 12f);
                }
            }

            if (_doorUnlocked && bulkheadDoorLeaf != null)
            {
                bulkheadDoorLeaf.localRotation = Quaternion.Slerp(bulkheadDoorLeaf.localRotation, _doorTargetRot, Time.deltaTime * 2.5f);
            }
        }
    }
}
