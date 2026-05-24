using UnityEngine;

public class LadderClimbAction : PlayerActionZone
{
    [SerializeField] private float moveDuration = 1f;
    [SerializeField] private float climbYOffset = 1.25f;
    [SerializeField] private float descendYOffset = 1f;

    public override bool CanExecute(PlayerController playerController)
    {
        return base.CanExecute(playerController) && playerController.CanReceiveActionInput();
    }

    public override void Execute(PlayerController playerController)
    {
        playerController.MoveByLadder(moveDuration, climbYOffset, descendYOffset);
    }
}
