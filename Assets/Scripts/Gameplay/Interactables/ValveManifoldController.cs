using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class ValveManifoldController : MonoBehaviour
    {
        [SerializeField] private SteamValveInteractable[] valves;
        [SerializeField] private GameObject steamBarrierVisual;
        [SerializeField] private Collider steamBarrierBlocker;
        [SerializeField] private Transform doorBLeaf;
        [SerializeField] private Collider doorBBlocker;

        private bool _solved;
        private Quaternion _doorTargetRot;

        public bool IsSolved => _solved;

        public void Configure(
            SteamValveInteractable[] valveList,
            GameObject steamObj,
            Collider steamCol,
            Transform doorLeaf,
            Collider doorCol)
        {
            valves = valveList;
            steamBarrierVisual = steamObj;
            steamBarrierBlocker = steamCol;
            doorBLeaf = doorLeaf;
            doorBBlocker = doorCol;
        }

        public void EvaluateState(PlayerInteractor interactor)
        {
            if (_solved || valves == null) return;

            int safeCount = 0;
            foreach (var v in valves)
            {
                if (v != null && v.IsSafe) safeCount++;
            }

            if (safeCount < valves.Length)
            {
                interactor.Hud?.ShowSubtitle($"Steam manifold: {safeCount}/{valves.Length} gauges aligned to SAFE.", 2.6f);
                return;
            }

            _solved = true;
            if (steamBarrierVisual != null) steamBarrierVisual.SetActive(false);
            if (steamBarrierBlocker != null) steamBarrierBlocker.enabled = false;
            if (doorBBlocker != null) doorBBlocker.enabled = false;
            if (doorBLeaf != null) _doorTargetRot = doorBLeaf.localRotation * Quaternion.Euler(0f, -95f, 0f);

            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.PuzzlesSolvedCount = Mathf.Max(GameFlowManager.Instance.PuzzlesSolvedCount, 2);
                GameFlowManager.Instance.Audio.PlaySfx("slam", 0.5f);
            }

            interactor.Hallucination?.SetLevel(2);
            interactor.Hud?.ShowSubtitle("Steam line vented — Maintenance Door B unlocked. The 5m ladder is just beyond.", 4.0f);
        }

        private void Update()
        {
            if (!_solved || doorBLeaf == null) return;
            doorBLeaf.localRotation = Quaternion.Slerp(doorBLeaf.localRotation, _doorTargetRot, Time.deltaTime * 2.5f);
        }
    }
}
