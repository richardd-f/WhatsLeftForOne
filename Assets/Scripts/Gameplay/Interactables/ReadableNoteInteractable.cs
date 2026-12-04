using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class ReadableNoteInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptLabel = "Inspect Notice";
        [SerializeField] private string noteTitle = "Emergency Notice";
        [SerializeField] [TextArea(3, 8)] private string transcript = "";
        [SerializeField] private Texture2D noteTexture;

        public void Configure(string prompt, string title, string bodyText, Texture2D tex)
        {
            promptLabel = prompt;
            noteTitle = title;
            transcript = bodyText;
            noteTexture = tex;
        }

        public string PromptText => $"[E] {promptLabel}";

        public bool CanInteract(PlayerInteractor interactor) => interactor.NoteOverlay != null;

        public void Interact(PlayerInteractor interactor)
        {
            interactor.NoteOverlay.Open(noteTitle, transcript, noteTexture);
        }
    }
}
