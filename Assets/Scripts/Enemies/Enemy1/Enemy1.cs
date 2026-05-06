using UnityEngine;
using Unity.Mathematics;
using System.Collections.Generic;
using Hiro877.Utils;
using UnityEngine.Tilemaps;

public class Enemy1
{
    private enum MoveStateId
    {
        Init,
        Neutral,
        Pause,
        Stop,
    }
    private Enemy1Controller enemy1Controller;
    // private float moveSpeed = 0;
    private int findPathMaxIndex = 100;
    // private Pathfinding pathfinding;
    // private ImtStateMachine<EnemyA> stateMachine;
    private List<Vector2> pathVectorList;
    private int currentPathIndex;
    private int2 sourcePos;
    private int2 targetPos;
    private Vector3 gridOffsetVec3;
    private MoveStateId moveStateId = MoveStateId.Init;
    private EnemyAnimationComponent animation;
    private GenericAnimState animState;
    private Vector2 didntFindPathVec = new Vector2(0.01f, 0.01f);
    private bool isFoundPath = false;

    public Enemy1(Enemy1Controller enemy1Controller, int2 gridOffset,
                Animator animator, 
                GenericAnimState animState=GenericAnimState.Back){
        this.enemy1Controller = enemy1Controller;
        this.animation = new EnemyAnimationComponent(animator, animState);
        this.animState = animState;

        gridOffsetVec3 = new Vector3(gridOffset.x, gridOffset.y, 0);
        // pathfinding = new Pathfinding(new int2(100, 100), gridOffset);

        // this.moveSpeed = moveSpeed;

        // // ステートマシンの遷移テーブルを構築（コンテキストのインスタンスはもちろん自分自身）
        // stateMachine = new ImtStateMachine<EnemyA>(this);
        // stateMachine.AddTransition<AliveState, DeadState>((int)StateEventId.Dead);

        // stateMachine.SetStartState<AliveState>();
    }

    public bool Chase(){
        if(isFoundPath){
            AStarMovement();
        }
        else{
            return false;
        }
        return true;
    }
    public void FindPath(Vector3 enemyPos, Vector3 playerPos, Pathfinding pathfinding){
        isFoundPath = true;

        GameUtils.GetXY(enemyPos, gridOffsetVec3, out sourcePos);
        GameUtils.GetXY(playerPos, gridOffsetVec3, out targetPos);
        // Debug.Log(enemyPos + ", " +   playerPos + ": " + sourcePos + ", " +   targetPos);
        List<Vector2> targetVectorList = pathfinding.FindPath(sourcePos, targetPos);
        // Debug.Log("<color=yellow>targetVectorList.Count = " +   targetVectorList.Count + "</color>");
        // for (int i = 0; i < targetVectorList.Count; i++)
        // {
        //     Debug.Log("<color=green>"+targetVectorList[i]+"</color>");   
        // }
        if(targetVectorList[0] == didntFindPathVec){
            isFoundPath = false;
            return;
        }
        SetTargetPosition(targetVectorList);
    }

    // public void ChangePathNode(Tilemap cantWalkTilemap){
    //     // pathfinding.ChangePathNode(cantWalkTilemap);
    //     EnemyManager.instance.pathfinding.ChangePathNode(cantWalkTilemap);
    // }

    private void AStarMovement() {
        if (pathVectorList != null) {
            Vector2 targetPosition = pathVectorList[currentPathIndex];
            Vector2 sourcePosition = enemy1Controller.transform.position; 

            if (Vector2.Distance(sourcePosition, targetPosition) > 0.05f) {
                // Debug.Log("targetPosition " + targetPosition + " sourcePosition" + sourcePosition + " " + Vector2.Distance(sourcePosition, targetPosition) + ", moveStateId: " + moveStateId);

                switch (moveStateId)
                {
                    case MoveStateId.Init:
                        Vector2 relativePos = targetPosition - sourcePosition;
                        enemy1Controller.rb2D.linearVelocity = relativePos*enemy1Controller.moveSpeed;
                        // enemy1Controller.rb2D.MovePosition(relativePos);
                        animState = animation.MovingAnimation(animState, relativePos);
                        moveStateId = MoveStateId.Neutral;
                        break;
                    default:
                        break;
                }
                
            } else {
                currentPathIndex++;
                moveStateId = MoveStateId.Init;
                // Debug.Log("findPathMaxIndex: " + findPathMaxIndex + " currentPathIndex " + currentPathIndex);
                if (currentPathIndex >= findPathMaxIndex){
                    // Debug.Log("enemy1Controller.EndFindingPath();");
                    // StopMoving();
                    pathVectorList = null;
                    enemy1Controller.EndFindingPath();
                }
            }
        }
    }


    private void SetTargetPosition(List<Vector2>  targetVectorList) {
        currentPathIndex = 0;
        pathVectorList = targetVectorList;
        moveStateId = MoveStateId.Init;
        if (pathVectorList != null && pathVectorList.Count > 1) {
            findPathMaxIndex = (int)pathVectorList[0].x;
            // Debug.Log("SetTargetPosition "+pathVectorList[1]);
            pathVectorList.RemoveAt(0);
        }
    }

    internal void InitFinding(Vector3 targetP, Pathfinding pathfinding){
        isFoundPath = true;
        moveStateId = MoveStateId.Init;
        pathVectorList = null;
        enemy1Controller.rb2D.linearVelocity = Vector2.zero;
        animation.SetIsMoving(false);

        GameUtils.GetXY(enemy1Controller.transform.position, gridOffsetVec3, out sourcePos);
        GameUtils.GetXY(targetP, gridOffsetVec3, out targetPos);
        // Debug.Log(enemy1Controller.transform.position + ", " + targetP);
        // Debug.Log(sourcePos + ", " + targetPos);
        List<Vector2> targetVectorList = pathfinding.FindPath(sourcePos, targetPos);
        // foreach (var item in targetVectorList)
        // {
        //     Debug.Log(item);
        // }

        if(targetVectorList[0] == didntFindPathVec){
            Debug.Log("<color=red>InitFindPath" + "</color>");
            isFoundPath = false;
            return;
        }
        SetTargetPosition(targetVectorList);
    }

    public void Pause(){
        moveStateId = MoveStateId.Stop;
        pathVectorList = null;
        enemy1Controller.rb2D.linearVelocity = Vector2.zero;
        animation.StopAnimation(animState);
    }

    public void StopAnimation(GenericAnimState startAnimState){
        animation.StopAnimation(startAnimState);
    }

    public void GameOver(){
        animation.GameOver();
    }

    public void MoveTowards(Vector3 source, Vector3 target, Generic4DirectState directionState){
        enemy1Controller.transform.position =Vector3.MoveTowards(source, target, Time.fixedDeltaTime*enemy1Controller.moveSpeed);
        animation.MoveAnimation(directionState);
    }

    // public void ResetPathVectorList(){
    //     pathVectorList = null;
    // }

    // public void Destroy(){
    //     pathfinding.Destroy();
    // }

    public GenericAnimState GetAnimState(){
        return animState;
    }
}
