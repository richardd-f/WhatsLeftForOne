using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class ReadableNoteInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptLabel = "Inspect Document";
        [SerializeField] private string noteTitle = "Document";
        [SerializeField] private Texture2D[] pageTextures;
        [SerializeField] private string[] pageLabels;

        public void Configure(string prompt, string title, Texture2D[] pages, string[] labels = null)
        {
            promptLabel = prompt;
            noteTitle = title;
            pageTextures = pages;
            pageLabels = labels;
        }

        public string PromptText => $"[E] {promptLabel}";

        public bool CanInteract(PlayerInteractor interactor) =>
            interactor.NoteOverlay != null && pageTextures != null && pageTextures.Length > 0;

        public void Interact(PlayerInteractor interactor)
        {
            if (interactor.NoteOverlay != null && pageTextures != null && pageTextures.Length > 0)
            {
                interactor.NoteOverlay.OpenPages(noteTitle, pageTextures, pageLabels);
            }
        }
    }
}
