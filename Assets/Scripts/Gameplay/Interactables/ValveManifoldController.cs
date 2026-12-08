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
                if (v != null && v.IsCorrect) safeCount++;
            }

            if (safeCount < valves.Length)
            {
                return;
            }

            _solved = true;
            DisableSteamJetCopies();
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
            interactor.Hud?.ShowSubtitle("Steam line vented — Maintenance Door B unlocked.", 3.6f);
        }

        private void DisableSteamJetCopies()
        {
            if (steamBarrierVisual == null || !steamBarrierVisual.TryGetComponent<Renderer>(out var original)) return;
            var material = original.sharedMaterial;
            if (material == null) return;

            // Duplicated jets retain the inspect interaction and the steam shader, even if renamed.
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                foreach (var interaction in root.GetComponentsInChildren<DialogueInteractable>(true))
                {
                    if (interaction.TryGetComponent<Renderer>(out var renderer) &&
                        renderer.sharedMaterial != null && renderer.sharedMaterial.shader == material.shader)
                    {
                        interaction.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void Update()
        {
            if (!_solved || doorBLeaf == null) return;
            doorBLeaf.localRotation = Quaternion.Slerp(doorBLeaf.localRotation, _doorTargetRot, Time.deltaTime * 2.5f);
        }
    }
}
