using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hiro877.Utils;
public class EnemyAnimationComponent : AnimationComponent
{
    public EnemyAnimationComponent(Animator enemyAnim, GenericAnimState animState){
        animator = enemyAnim;
        SetAnimation(animState);
    }

    public override void FixedUpdate(Player player){
        // if(player.inputVec == Vector2.zero){
        //     StopAnimation(player);
        //     return;
        // }
        // MovingAnimation(player);
        return;
    }

    public override void Dead(){
        animator.SetBool("isDead", true);
    }

    public void SetAnimation(GenericAnimState animState){
        animator.SetBool("isMoving", false);
        switch (animState)
        {
            case GenericAnimState.Front:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                break;
            case GenericAnimState.Back:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                break;
            case GenericAnimState.Right:
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                break;
            case GenericAnimState.Left:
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

    public GenericAnimState MovingAnimation(GenericAnimState animState, Vector2 relativePos){
        animator.SetBool("isMoving", true);
        if(Mathf.Abs(relativePos.x) > Mathf.Abs(relativePos.y)){
            if(relativePos.x > 0f){
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                animState = GenericAnimState.Right;
                // moveDirect = 90f;
            } else {
                animator.SetFloat("X", -1f);
                animator.SetFloat("Y", 0);
                animState = GenericAnimState.Left;
                // moveDirect = 270f;
            }
        } else {
            if(relativePos.y > 0f){
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                animState = GenericAnimState.Back;
                // moveDirect = 0f;
            } else {
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                animState = GenericAnimState.Front;
                // moveDirect = 180f;
            }
        }
        return animState;
    }

    public void MoveAnimation(Generic4DirectState animState){
        animator.SetBool("isMoving", true);
        switch (animState)
        {
            case Generic4DirectState.Front:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                animState = Generic4DirectState.Front;
                break;
            case Generic4DirectState.Back:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                animState = Generic4DirectState.Back;
                break;
            case Generic4DirectState.Left:
                animator.SetFloat("X", -1f);
                animator.SetFloat("Y", 0);
                animState = Generic4DirectState.Left;
                break;
            case Generic4DirectState.Right:
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                animState = Generic4DirectState.Right;
                break;
            default:
                animator.SetBool("isMoving", false);
                break;
        }
    }

    public void StopAnimation(GenericAnimState animState){
        /*************************************************************/
        // stopの時間の方が長いため下記の処理はswitch分の内部に入れている
        // animator.SetBool("isMoving", false);
        // player.animState = Player.AnimState.Wait;
        /*************************************************************/
        switch(animState){
            case GenericAnimState.Right:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                // player.animState = Player.AnimState.Wait;
                break;
            case GenericAnimState.Left:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", -1f);
                animator.SetFloat("Y", 0);
                // player.animState = Player.AnimState.Wait;
                break;
            case GenericAnimState.Back:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                // player.animState = Player.AnimState.Wait;
                break;
            case GenericAnimState.Front:
                animator.SetBool("isMoving", false);
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                // player.animState = Player.AnimState.Wait;
                break;
            default:
                break;
        }
    }

    public void StopAnimation(Generic4DirectState animState){
        animator.SetBool("isMoving", false);
        switch (animState)
        {
            case Generic4DirectState.Front:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", -1f);
                break;
            case Generic4DirectState.Back:
                animator.SetFloat("X", 0);
                animator.SetFloat("Y", 1f);
                break;
            case Generic4DirectState.Left:
                animator.SetFloat("X", -1f);
                animator.SetFloat("Y", 0);
                break;
            case Generic4DirectState.Right:
                animator.SetFloat("X", 1f);
                animator.SetFloat("Y", 0);
                break;
            default:
                break;
        }
    }

    // Play(string stateName, int layer= -1, float normalizedTime= float.NegativeInfinity)
    public void Play(string stateName){
        animator.Play(stateName,0,0);
    }

    public void GameOver(){
        animator.SetBool("isMoving", false);
    }

    public void SetIsMoving(bool isMoving){
        animator.SetBool("isMoving", isMoving);
    }
}
