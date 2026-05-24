using UnityEngine;
using Unity.Mathematics;
using System.Collections.Generic;
using Hiro877.Utils;
using UnityEngine.Tilemaps;

public class Enemy1
{
    private const float ARRIVAL_DISTANCE = 0.05f;
    private const float DIRECT_CHASE_ARRIVAL_DISTANCE = 0.005f;

    private Enemy1Controller enemy1Controller;
    // private float moveSpeed = 0;
    private int findPathMaxIndex = 100;
    // private Pathfinding pathfinding;
    // private ImtStateMachine<EnemyA> stateMachine;
    private List<Vector2> pathVectorList;
    private int pathStartIndex;
    private int currentPathIndex;
    private int2 sourcePos;
    private int2 targetPos;
    private Vector3 gridOffsetVec3;
    private EnemyAnimationComponent animation;
    private GenericAnimState animState;
    private Vector2 didntFindPathVec = new Vector2(0.01f, 0.01f);
    private bool isFoundPath = false;
    private bool isDirectChase = false;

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
        if(isDirectChase){
            DirectChaseMovement();
        }
        else if(isFoundPath){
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
        if(sourcePos.Equals(targetPos)){
            SetDirectChase();
            return;
        }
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
            Vector2 targetPosition = pathVectorList[currentPathIndex + pathStartIndex];
            Vector2 sourcePosition = enemy1Controller.transform.position; 
            Vector2 relativePos = targetPosition - sourcePosition;

            if (relativePos.magnitude > ARRIVAL_DISTANCE) {
                // Debug.Log("targetPosition " + targetPosition + " sourcePosition" + sourcePosition + " " + Vector2.Distance(sourcePosition, targetPosition) + ", moveStateId: " + moveStateId);

                Vector2 nextPosition = Vector2.MoveTowards(
                    sourcePosition,
                    targetPosition,
                    Time.fixedDeltaTime * enemy1Controller.moveSpeed);
                enemy1Controller.rb2D.linearVelocity = Vector2.zero;
                enemy1Controller.rb2D.MovePosition(nextPosition);
                animState = animation.MovingAnimation(animState, relativePos);
                
            } else {
                enemy1Controller.rb2D.linearVelocity = Vector2.zero;
                enemy1Controller.rb2D.position = targetPosition;
                currentPathIndex++;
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

    private void DirectChaseMovement() {
        Vector2 targetPosition = enemy1Controller.GetCurrentPlayerChasePosition();
        Vector2 sourcePosition = enemy1Controller.transform.position;
        Vector2 relativePos = targetPosition - sourcePosition;

        if (relativePos.magnitude > DIRECT_CHASE_ARRIVAL_DISTANCE) {
            Vector2 nextPosition = Vector2.MoveTowards(
                sourcePosition,
                targetPosition,
                Time.fixedDeltaTime * enemy1Controller.moveSpeed);
            enemy1Controller.rb2D.linearVelocity = Vector2.zero;
            enemy1Controller.rb2D.MovePosition(nextPosition);
            animState = animation.MovingAnimation(animState, relativePos);
        } else {
            enemy1Controller.rb2D.linearVelocity = Vector2.zero;
            animation.SetIsMoving(false);
        }
    }


    private void SetTargetPosition(List<Vector2>  targetVectorList) {
        isDirectChase = false;
        currentPathIndex = 0;
        pathVectorList = targetVectorList;
        pathStartIndex = 1;
        if (pathVectorList != null && pathVectorList.Count > 1) {
            findPathMaxIndex = (int)pathVectorList[0].x;
        } else {
            findPathMaxIndex = 0;
        }
    }

    internal void InitFinding(Vector3 targetP, Pathfinding pathfinding){
        isFoundPath = true;
        pathVectorList = null;
        enemy1Controller.rb2D.linearVelocity = Vector2.zero;
        animation.SetIsMoving(false);

        GameUtils.GetXY(enemy1Controller.transform.position, gridOffsetVec3, out sourcePos);
        GameUtils.GetXY(targetP, gridOffsetVec3, out targetPos);
        if(sourcePos.Equals(targetPos)){
            isFoundPath = false;
            isDirectChase = false;
            return;
        }
        // Debug.Log(enemy1Controller.transform.position + ", " + targetP);
        // Debug.Log(sourcePos + ", " + targetPos);
        List<Vector2> targetVectorList = pathfinding.FindPath(sourcePos, targetPos);
        // foreach (var item in targetVectorList)
        // {
        //     Debug.Log(item);
        // }

        if(targetVectorList[0] == didntFindPathVec){
            isFoundPath = false;
            return;
        }
        SetTargetPosition(targetVectorList);
    }

    public void Pause(){
        pathVectorList = null;
        isDirectChase = false;
        pathStartIndex = 1;
        enemy1Controller.rb2D.linearVelocity = Vector2.zero;
        animation.StopAnimation(animState);
    }

    private void SetDirectChase(){
        isFoundPath = true;
        isDirectChase = true;
        pathVectorList = null;
        pathStartIndex = 1;
        currentPathIndex = 0;
    }

    public void StopAnimation(GenericAnimState startAnimState){
        animation.StopAnimation(startAnimState);
    }

    public void GameOver(){
        animation.GameOver();
    }

    public void MoveTowards(Vector3 source, Vector3 target, Generic4DirectState directionState){
        Vector2 nextPosition = Vector2.MoveTowards(source, target, Time.fixedDeltaTime*enemy1Controller.moveSpeed);
        enemy1Controller.rb2D.linearVelocity = Vector2.zero;
        enemy1Controller.rb2D.MovePosition(nextPosition);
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
