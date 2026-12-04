namespace BunkerEscape.Gameplay
{
    public interface IInteractable
    {
        string PromptText { get; }
        bool CanInteract(PlayerInteractor interactor);
        void Interact(PlayerInteractor interactor);
    }
}
