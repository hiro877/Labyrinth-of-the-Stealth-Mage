public interface IPlayerAction
{
    bool CanExecute(PlayerController playerController);
    void Execute(PlayerController playerController);
    void ShowActionIcon();
    void HideActionIcon();
}
