using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class SteamValveInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private ValveManifoldController manifold;
        [SerializeField] private SteamValveInteractable coupledNeighbor;
        [SerializeField] private string valveName = "Valve A";
        [SerializeField] private Transform wheelVisual;
        [SerializeField] private Transform gaugeNeedle;
        [SerializeField] private int currentStep; // 0 = Low, 1 = SAFE Green, 2 = High
        [SerializeField] private Quaternion wheelBaseRotation = Quaternion.identity;
        [SerializeField] private Quaternion needleBaseRotation = Quaternion.identity;

        private float _targetWheelAngle;
        private float _targetNeedleAngle;

        public bool IsSafe => currentStep == 1;

        public void Configure(
            ValveManifoldController owner,
            string displayName,
            Transform wheel,
            Transform needle,
            int initialStep,
            SteamValveInteractable neighbor = null)
        {
            manifold = owner;
            coupledNeighbor = neighbor;
            valveName = displayName;
            wheelVisual = wheel;
            gaugeNeedle = needle;
            wheelBaseRotation = wheel != null ? wheel.localRotation : Quaternion.identity;
            needleBaseRotation = needle != null ? needle.localRotation : Quaternion.identity;
            currentStep = initialStep;
            UpdateTargets();
            ApplyImmediate();
        }

        public void SetCoupledNeighbor(SteamValveInteractable neighbor)
        {
            coupledNeighbor = neighbor;
        }

        public string PromptText => $"[E] Turn {valveName}";

        public bool CanInteract(PlayerInteractor interactor) => manifold == null || !manifold.IsSolved;

        public void Interact(PlayerInteractor interactor)
        {
            if (manifold != null && manifold.IsSolved) return;
            AdvanceStep(1);
            coupledNeighbor?.AdvanceStep(1);

            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("water_groan", 0.35f);
            manifold?.EvaluateState(interactor);
        }

        public void AdvanceStep(int delta = 1)
        {
            currentStep = (currentStep + delta + 3) % 3;
            UpdateTargets();
        }

        private void UpdateTargets()
        {
            _targetWheelAngle = currentStep * 90f;
            // Gauge needle: -55 deg = Low, 0 deg = SAFE Green center, +55 deg = High
            _targetNeedleAngle = (currentStep - 1) * -55f;
        }

        private void ApplyImmediate()
        {
            if (wheelVisual != null) wheelVisual.localRotation = wheelBaseRotation * Quaternion.Euler(0f, 0f, _targetWheelAngle);
            if (gaugeNeedle != null) gaugeNeedle.localRotation = needleBaseRotation * Quaternion.Euler(0f, 0f, _targetNeedleAngle);
        }

        private void Update()
        {
            if (wheelVisual != null)
            {
                wheelVisual.localRotation = Quaternion.Slerp(wheelVisual.localRotation, wheelBaseRotation * Quaternion.Euler(0f, 0f, _targetWheelAngle), Time.deltaTime * 10f);
            }
            if (gaugeNeedle != null)
            {
                gaugeNeedle.localRotation = Quaternion.Slerp(gaugeNeedle.localRotation, needleBaseRotation * Quaternion.Euler(0f, 0f, _targetNeedleAngle), Time.deltaTime * 10f);
            }
        }
    }
}
