using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class SteamValveInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private ValveManifoldController manifold;
        [SerializeField] private string valveName = "Valve A";
        [SerializeField] private Transform wheelVisual;
        [SerializeField] private Transform gaugeNeedle;
        [SerializeField] private int currentStep; // 0 = Low, 1 = SAFE Green, 2 = High
        [SerializeField] private Quaternion wheelBaseRotation = Quaternion.identity;
        [SerializeField] private Quaternion needleBaseRotation = Quaternion.identity;

        private float _targetWheelAngle;
        private float _targetNeedleAngle;

        public bool IsSafe => currentStep == 1;

        public void Configure(ValveManifoldController owner, string displayName, Transform wheel, Transform needle, int initialStep)
        {
            manifold = owner;
            valveName = displayName;
            wheelVisual = wheel;
            gaugeNeedle = needle;
            wheelBaseRotation = wheel != null ? wheel.localRotation : Quaternion.identity;
            needleBaseRotation = needle != null ? needle.localRotation : Quaternion.identity;
            currentStep = initialStep;
            UpdateTargets();
            ApplyImmediate();
        }

        public string PromptText => IsSafe
            ? $"[E] Turn {valveName} (SAFE GREEN)"
            : $"[E] Turn {valveName} ({(currentStep == 0 ? "LOW PRESSURE" : "OVERPRESSURE")})";

        public bool CanInteract(PlayerInteractor interactor) => manifold == null || !manifold.IsSolved;

        public void Interact(PlayerInteractor interactor)
        {
            if (manifold != null && manifold.IsSolved) return;
            currentStep = (currentStep + 1) % 3;
            UpdateTargets();

            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("water_groan", 0.35f);
            manifold?.EvaluateState(interactor);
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
