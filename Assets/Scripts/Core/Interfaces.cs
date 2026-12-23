namespace EchoesBelow.Core
{
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        bool CanInteract { get; }
        void Interact(UnityEngine.GameObject interactor);
    }

    public interface IScannable
    {
        string ScanId { get; }
        string ScanTitle { get; }
        string ScanDescription { get; }
        bool IsScanned { get; }
        bool IsObjectiveTarget { get; }
        void OnScanned();
    }

    public interface ISaveable
    {
        string SaveKey { get; }
        string CaptureStateJson();
        void RestoreStateJson(string json);
    }
}
