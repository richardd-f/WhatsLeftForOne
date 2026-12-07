using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay.Interactables
{
    public sealed class UVPaperRevealable : MonoBehaviour, IInteractable
    {
        [SerializeField] private MeshRenderer uvInkRenderer;
        [SerializeField] private FirstPersonHeldItem heldItem;
        [SerializeField] private Transform uvLightSource;
        [SerializeField] private Texture2D blankTexture;
        [SerializeField] private Texture2D revealedTexture;
        [SerializeField] private Texture2D[] revealedPages;
        [SerializeField] private string[] revealedPageLabels;
        [SerializeField] private string noteTitle = "Glued Shelf Paper";
        [SerializeField] private string examinePrompt = "[E] Examine Paper";
        [SerializeField] private bool allowExamine = true;
        [SerializeField] private float revealRange = 3.2f;
        [SerializeField] private float revealConeHalfAngle = 28f;

        private float _revealAlpha;
        private Material _runtimeInkMat;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public float CurrentRevealAlpha => _revealAlpha;

        public void Configure(
            MeshRenderer inkRend,
            FirstPersonHeldItem heldRig,
            Transform lightOrigin,
            Texture2D blankTex,
            Texture2D revealedTex,
            string title = "Glued Shelf Paper")
        {
            uvInkRenderer = inkRend;
            heldItem = heldRig;
            uvLightSource = lightOrigin;
            blankTexture = blankTex;
            revealedTexture = revealedTex;
            noteTitle = title;
            allowExamine = true;
            examinePrompt = "[E] Examine Paper";
        }

        public void ConfigureMultiPage(
            MeshRenderer inkRend,
            FirstPersonHeldItem heldRig,
            Transform lightOrigin,
            Texture2D blankTex,
            Texture2D[] pages,
            string[] labels,
            string title,
            string prompt = "[E] Examine Clipboard Paper",
            float range = 2.2f,
            float halfAngle = 24f)
        {
            uvInkRenderer = inkRend;
            heldItem = heldRig;
            uvLightSource = lightOrigin;
            blankTexture = blankTex;
            revealedTexture = (pages != null && pages.Length > 0) ? pages[0] : null;
            revealedPages = pages;
            revealedPageLabels = labels;
            noteTitle = title;
            examinePrompt = prompt;
            allowExamine = true;
            revealRange = range;
            revealConeHalfAngle = halfAngle;
        }

        public void ConfigureSurfaceOnly(
            MeshRenderer inkRend,
            FirstPersonHeldItem heldRig,
            Transform lightOrigin,
            float range = 2.0f,
            float halfAngle = 22f)
        {
            uvInkRenderer = inkRend;
            heldItem = heldRig;
            uvLightSource = lightOrigin;
            allowExamine = false;
            revealRange = range;
            revealConeHalfAngle = halfAngle;
        }

        public string PromptText => examinePrompt;

        public bool CanInteract(PlayerInteractor interactor) => allowExamine;

        private void Start()
        {
            if (uvInkRenderer != null)
            {
                _runtimeInkMat = uvInkRenderer.material;
                ApplyInkVisual(0f);
            }
        }

        private void Update()
        {
            if (uvInkRenderer == null) return;
            if (_runtimeInkMat == null) _runtimeInkMat = uvInkRenderer.material;

            float target = 0f;
            if (heldItem != null && heldItem.IsUVLightActive && uvLightSource != null)
            {
                Vector3 toPaper = transform.position - uvLightSource.position;
                float dist = toPaper.magnitude;
                if (dist > 0.05f && dist <= revealRange)
                {
                    float angle = Vector3.Angle(uvLightSource.forward, toPaper / dist);
                    if (angle <= revealConeHalfAngle)
                    {
                        float nearDist = Mathf.Min(0.85f, revealRange * 0.45f);
                        float distFactor = Mathf.Clamp01(1f - (dist - nearDist) / Mathf.Max(0.15f, revealRange - nearDist));
                        float angleFactor = Mathf.Clamp01(1f - angle / revealConeHalfAngle);
                        target = Mathf.Clamp01(Mathf.Min(1f, (distFactor * 0.45f + angleFactor * 0.75f)));
                    }
                }
            }

            _revealAlpha = Mathf.MoveTowards(_revealAlpha, target, Time.deltaTime * 5.5f);
            ApplyInkVisual(_revealAlpha);
        }

        private void ApplyInkVisual(float alpha)
        {
            if (_runtimeInkMat == null) return;
            _runtimeInkMat.SetColor(BaseColorId, new Color(0.72f, 0.48f, 1.0f, alpha));
            _runtimeInkMat.SetColor(EmissionColorId, new Color(0.68f, 0.40f, 1.0f, 1f) * (alpha * 2.2f));
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (!allowExamine || interactor.NoteOverlay == null) return;

            bool lit = _revealAlpha >= 0.40f;
            if (lit && revealedPages != null && revealedPages.Length > 0)
            {
                interactor.NoteOverlay.OpenPages(noteTitle, revealedPages, revealedPageLabels);
                return;
            }

            Texture2D tex = lit && revealedTexture != null ? revealedTexture : blankTexture;
            if (tex != null)
            {
                interactor.NoteOverlay.OpenPages(string.Empty, new[] { tex }, new[] { string.Empty });
            }
        }
    }
}
