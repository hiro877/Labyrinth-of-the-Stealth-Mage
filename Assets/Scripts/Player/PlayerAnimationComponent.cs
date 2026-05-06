using UnityEngine;
// using Hiro877.Utils;

public class PlayerAnimationComponent : AnimationComponent
{

    public PlayerAnimationComponent(Animator playerAnim, Player.AnimState animState){
        animator = playerAnim;
        SetAnimation(animState);
    }

    public override void FixedUpdate(Player player){
        if(player.inputVec == Vector2.zero){
            StopAnimation(player);
            return;
        }
        MovingAnimation(player);
        return;
    }

    public override void Dead(){
        animator.SetBool("isDead", true);
    }

    private void SetAnimation(Player.AnimState animState){
        switch (animState)
        {
            case Player.AnimState.Front:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                break;
            case Player.AnimState.Back:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                break;
            case Player.AnimState.Right:
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                break;
            case Player.AnimState.Left:
                animator.SetFloat("X", -1f);
                animator.SetFloat("Y", 0);
                break;
            default:
                // default state is BACK;
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                break;
        }

    }

    private void MovingAnimation(Player player){
        animator.SetBool("isMoving", true);
        if(player.isRunning){
            animator.SetFloat("Speed", 0.75f);
        }
        else {
            animator.SetFloat("Speed", 0.5f);
        }


        // MovingAnim8Direction(player);    //SAVE: 斜め移動有の処理
        MovingAnim4Direction(player);
    }

    private void MovingAnim8Direction(Player player){
        if(Mathf.Abs(player.inputVec.x) > Mathf.Abs(player.inputVec.y)){
            if(player.inputVec.x > 0f){
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                player.animState = Player.AnimState.Right;
            } else {
                animator.SetFloat("X", -1f);
                animator.SetFloat("Y", 0);
                player.animState = Player.AnimState.Left;
            }
        } else {
            if(player.inputVec.y > 0f){
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                player.animState = Player.AnimState.Back;
            } else {
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                player.animState = Player.AnimState.Front;
            }
        }
    }

    private void MovingAnim4Direction(Player player){
        // Debug.Log(player.inputVec);
        if(player.inputVec.x > 0f){
            // Debug.Log("Right");
            animator.SetFloat("X", 1f);
            animator.SetFloat("Y", 0);
            player.animState = Player.AnimState.Right;
            return;
        }
        if(player.inputVec.x < 0f){
            // Debug.Log("Left");
            animator.SetFloat("X", -1f);
            animator.SetFloat("Y", 0);
            player.animState = Player.AnimState.Left;
            return;
        }
        if(player.inputVec.y > 0f){
            // Debug.Log("Back");
            animator.SetFloat("X", 0);
            animator.SetFloat("Y", 1f);
            player.animState = Player.AnimState.Back;
            return;
        }
        if(player.inputVec.y < 0f){
            // Debug.Log("Front");
            animator.SetFloat("X", 0);
            animator.SetFloat("Y", -1f);
            player.animState = Player.AnimState.Front;
            return;
        }
        // Debug.Log("Stop");
        animator.SetFloat("X", 0);
        animator.SetFloat("Y", 0);
        player.animState = Player.AnimState.Wait;
    }

    private void StopAnimation(Player player){
        /*************************************************************/
        // stopの時間の方が長いため下記の処理はswitch分の内部に入れている
        // animator.SetBool("isMoving", false);
        // player.animState = Player.AnimState.Wait;
        /*************************************************************/
        switch(player.animState){
            case Player.AnimState.Right:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                player.animState = Player.AnimState.Wait;
                break;
            case Player.AnimState.Left:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", -1f);
                animator.SetFloat("Y", 0);
                player.animState = Player.AnimState.Wait;
                break;
            case Player.AnimState.Back:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                player.animState = Player.AnimState.Wait;
                break;
            case Player.AnimState.Front:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                player.animState = Player.AnimState.Wait;
                break;
            default:
                break;
        }
    }
}
