using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class SteamValveInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private ValveManifoldController manifold;
        [SerializeField] private string valveName = "Valve 1";
        [SerializeField] private Transform wheelVisual;
        [SerializeField] private Renderer[] barSegmentRenderers;
        [SerializeField] private int currentStep; // 0 = White, 1 = Yellow, 2 = Red
        [SerializeField] private int targetStep = 1;
        [SerializeField] private SteamValveInteractable[] coupledTargets;
        [SerializeField] private int[] coupledShifts;
        [SerializeField] private Quaternion wheelBaseRotation = Quaternion.identity;

        private float _wheelVisualAngle;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public int CurrentStep => currentStep;
        public int TargetStep => targetStep;
        public bool IsCorrect => currentStep == targetStep;
        public bool IsSafe => IsCorrect;

        private void Awake()
        {
            _wheelVisualAngle = currentStep * 90f;
            ApplyImmediate();
            if (Application.isPlaying) RefreshBarVisuals();
        }

        public void Configure(
            ValveManifoldController owner,
            string displayName,
            Transform wheel,
            Renderer[] barSegments,
            int initialStep,
            int goalStep)
        {
            manifold = owner;
            valveName = displayName;
            wheelVisual = wheel;
            barSegmentRenderers = barSegments;
            wheelBaseRotation = wheel != null ? wheel.localRotation : Quaternion.identity;
            currentStep = ((initialStep % 3) + 3) % 3;
            targetStep = ((goalStep % 3) + 3) % 3;
            _wheelVisualAngle = currentStep * 90f;
            ApplyImmediate();
        }

        public void SetCouplings(SteamValveInteractable[] targets, int[] shifts)
        {
            coupledTargets = targets;
            coupledShifts = shifts;
        }

        public string PromptText => $"[E] Turn {valveName}";

        public bool CanInteract(PlayerInteractor interactor) => manifold == null || !manifold.IsSolved;

        public void Interact(PlayerInteractor interactor)
        {
            if (manifold != null && manifold.IsSolved) return;
            AdvanceStep(1);
            if (coupledTargets != null && coupledShifts != null)
            {
                int n = Mathf.Min(coupledTargets.Length, coupledShifts.Length);
                for (int i = 0; i < n; i++)
                {
                    coupledTargets[i]?.AdvanceStep(coupledShifts[i]);
                }
            }

            if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("water_groan", 0.35f);
            manifold?.EvaluateState(interactor);
        }

        public void AdvanceStep(int delta = 1)
        {
            currentStep = ((currentStep + delta) % 3 + 3) % 3;
            _wheelVisualAngle += delta * 90f;
            if (Application.isPlaying) RefreshBarVisuals();
        }

        private void RefreshBarVisuals()
        {
            if (barSegmentRenderers == null) return;
            for (int i = 0; i < barSegmentRenderers.Length; i++)
            {
                Renderer r = barSegmentRenderers[i];
                if (r == null) continue;
                bool lit = i <= currentStep;
                Color baseCol;
                Color emissive;
                if (lit)
                {
                    switch (i)
                    {
                        case 0:
                            baseCol = new Color(0.92f, 0.94f, 0.96f, 1f);
                            emissive = baseCol * 1.4f;
                            break;
                        case 1:
                            baseCol = new Color(0.96f, 0.78f, 0.14f, 1f);
                            emissive = baseCol * 1.6f;
                            break;
                        default:
                            baseCol = new Color(0.92f, 0.18f, 0.15f, 1f);
                            emissive = baseCol * 1.8f;
                            break;
                    }
                }
                else
                {
                    baseCol = new Color(0.14f, 0.14f, 0.14f, 1f);
                    emissive = Color.black;
                }

                Material mat = r.material;
                mat.SetColor(BaseColorId, baseCol);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor(EmissionColorId, emissive);
            }
        }

        private void ApplyImmediate()
        {
            if (wheelVisual != null) wheelVisual.localRotation = wheelBaseRotation * Quaternion.Euler(0f, 0f, _wheelVisualAngle);
        }

        private void Update()
        {
            if (wheelVisual != null)
            {
                wheelVisual.localRotation = Quaternion.Slerp(wheelVisual.localRotation, wheelBaseRotation * Quaternion.Euler(0f, 0f, _wheelVisualAngle), Time.deltaTime * 10f);
            }
        }
    }
}
