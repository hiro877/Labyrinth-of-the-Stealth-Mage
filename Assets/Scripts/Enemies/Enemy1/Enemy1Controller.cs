using UnityEngine;
using IceMilkTea.Core;
using UnityEngine.Tilemaps;
using Unity.Mathematics;
using Hiro877.Utils;
using UnityEngine.Assertions;
using System.Collections.Generic;


public class Enemy1Controller : MonoBehaviour
{
    public enum StateEventId
    {
        Observing,
        Chasing,
        Returning,
        GameOver,
        OnCollidedMobileWall,
        SmokeSearching,
    }

    // private static string TAG ="Enemy1Controller: ";

    private Enemy1 enemy;
    private ImtStateMachine<Enemy1Controller> stateMachine;
    [SerializeField] private int enemyId;
    [SerializeField] private FloorLevel fixedFloor = FloorLevel.First;
    [SerializeField] internal float moveSpeed = 1f; //追跡スピード
    private Vector3 returningPos;
    internal Rigidbody2D rb2D;
    private SpriteRenderer spriteRenderer;
    // private AudioSource audioSource;
    [SerializeField] private AudioClip footstep;
    [SerializeField] private AudioClip roamingSound;

    [SerializeField] private Animator enemyAnim;

    [SerializeField] private GenericAnimState startAnimState;

    public bool isEnterRecognitionArea = false;
    public bool isActive{get; private set;} = false;
    [SerializeField] private Vector2 ChasingAreaMinVec;
    [SerializeField] private Vector2 ChasingAreaMaxVec;
    [SerializeField] private float returnArrivalDistance = 0.06f;
    [SerializeField] private float repathInterval = 1f;
    [SerializeField] private float minImmediateRepathInterval = 0.2f;
    [SerializeField] private int immediateRepathGridDriftThreshold = 1;
    [SerializeField] private bool debugStateLog = false;

    /* RaycastHit2D */
    private RaycastHit2D hit;
    [SerializeField] private LayerMask playerLayerMask = 1 << 6;
    [SerializeField] private LayerMask obstacleLayerMask1F = (1 << 7) | (1 << 8);
    [SerializeField] private LayerMask obstacleLayerMask2F = 1 << 8;
    [SerializeField] private Vector2 raycastBoxSize = new Vector2(0.8f, 0.5f);
    [SerializeField] private bool debugRaycast = false;
    [SerializeField] private Vector2 rayCastDirect;
    [SerializeField] private float raycastDistance = 0;
    private Vector3 tmpVec;
    private GenericAnimState tmpAnimState;
    private Vector2 smokeSearchDirection;
    private float smokeSearchEndTime;
    private int2 lastRequestedPlayerGrid;
    private bool hasLastRequestedPlayerGrid = false;
    private float nextImmediateRepathTime = 0f;
    private bool isRepathRegistered = false;
    private bool isReturnPathRegistered = false;

    /* Pathfinding */
    private Pathfinding pathfinding;
    private int2 gridOffset = new int2(-12, -12);
    [SerializeField] List<Vector3> gCosts;
    /* Pathfinding End */

    void Start()
    {
        // audioSource = GetComponent<AudioSource>();
        // audioSource.clip = footstep;
        rb2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        returningPos = transform.position;

        // ステートマシンの遷移テーブルを構築（コンテキストのインスタンスはもちろん自分自身）
        stateMachine = new ImtStateMachine<Enemy1Controller>(this);
        /* 1F(Observing) */
        stateMachine.AddTransition<ObservingState, ChasingState>((int)StateEventId.Chasing);
        stateMachine.AddTransition<ChasingState, ReturningState>((int)StateEventId.Returning);
        stateMachine.AddTransition<ReturningState, ObservingState>((int)StateEventId.Observing);
        stateMachine.AddTransition<ChasingState, OnCollidedMobileWallState>((int)StateEventId.OnCollidedMobileWall);
        stateMachine.AddTransition<OnCollidedMobileWallState, ReturningState>((int)StateEventId.Returning);
        stateMachine.AddTransition<ChasingState, SmokeSearchingState>((int)StateEventId.SmokeSearching);
        stateMachine.AddTransition<SmokeSearchingState, ReturningState>((int)StateEventId.Returning);
        stateMachine.AddTransition<SmokeSearchingState, ChasingState>((int)StateEventId.Chasing);

        stateMachine.AddAnyTransition<GameOverState>((int)StateEventId.GameOver);

        stateMachine.SetStartState<ObservingState>();

        enemy = new Enemy1(this, gridOffset, enemyAnim, startAnimState);


        /* PathFinding */
        // Vector3 gridOffsetVec3 = new Vector3(gridOffset.x, gridOffset.y, 0);
        pathfinding = EnemyManager1F.instance.GetSharedPathfinding(fixedFloor, gCosts);

    }

    public void FixedUpdate(){
        stateMachine.Update();
    }

    public FloorLevel GetFixedFloor(){
        return fixedFloor;
    }

    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.tag == "MobileWalls"){
             if(stateMachine.IsCurrentState<ChasingState>()){
                tmpAnimState = enemy.GetAnimState();
                enemy.Pause();
                stateMachine.SendEvent((int)StateEventId.OnCollidedMobileWall);
             }
        }

        if(collision.gameObject.tag == "Player"){
            if(IsSameFloorAsPlayer()){
                // Game End;
                GameOver();
                EnemyManager1F.instance.GameOver();
                GameUtils.SetAlpha(spriteRenderer, 1f);
                // TODO: 以下の処理は不必要の可能性があるため、検討する in 2024/01/07
                Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();
                if (rigidbody2D != null)
                {
                    rigidbody2D.linearVelocity = Vector2.zero;
                    rigidbody2D.bodyType = RigidbodyType2D.Static;
                }
            }
            return;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.name.Contains("[Magic]Smoke")){
            EnterSmoke();
            return;
        }

        if(collision.gameObject.tag == "PlayerCircle" && IsSameFloorAsPlayer()){
            GameUtils.SetAlpha(spriteRenderer, 1f);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "PlayerCircle"){
            GameUtils.SetAlpha(spriteRenderer, 0f);
        }
    }

    // private void SetStartState(){
    //     switch (startState)
    //     {
    //         case StateEventId.Observing:
    //             stateMachine.SetStartState<ObservingState>();
    //             break;
    //         case StateEventId.Chasing:
    //             stateMachine.SetStartState<ChasingState>();
    //             break;
    //         case StateEventId.Returning:
    //             stateMachine.SetStartState<ReturningState>();
    //             break;
    //         default:
    //             break;
    //     }
    // }

    private class ObservingState : ImtStateMachine<Enemy1Controller>.State
    {
        protected override void Enter(){
            if(Context.debugStateLog) Debug.Log("ObservingState: Enter");
            Context.isEnterRecognitionArea = false;
            Context.isActive = false;
            Context.StopMoving();
            Context.hasLastRequestedPlayerGrid = false;
        }

        protected override void Update(){
            if(Context.isEnterRecognitionArea){
                if(Context.debugStateLog) Debug.Log("ObservingState: PlayerDetected");
                Context.stateMachine.SendEvent((int)StateEventId.Chasing);
                // Context.audioSource.PlayOneShot(Context.roamingSound); //Thinking: Specification
                return;
            }
            Context.RayCastToPlayer();
        }
    }

    private class ChasingState : ImtStateMachine<Enemy1Controller>.State
    {
        protected override void Enter(){
            if(Context.debugStateLog) Debug.Log("ChasingState: Enter");
            Context.hasLastRequestedPlayerGrid = false;
            Context.nextImmediateRepathTime = 0f;
            Context.RegisterRepath();
            Context.isActive=true;
            EnemyManager1F.instance.isActive=true;
            MainGameScene.instance.PlayBGM(AudioManager.BgmStateId.EnemyIsActive);
        }
        protected override void Update(){
            if(Context.CheckExitChasingArea()){
                Context.stateMachine.SendEvent((int)StateEventId.Returning);
                return;
            }
            Context.TryImmediateRepath();
            if(Context.enemy.Chase()){
                /* Save Script for Foot Step Sound */
                // Context.MovingSoundManagement();
            }
            else{
                // Didn't find a path!
                Context.stateMachine.SendEvent((int)StateEventId.Returning);
            }

            /* Audio FootStep */
            // if (!Context.audioSource.isPlaying) {
            //     Context.audioSource.Stop();
            //     Context.audioSource.loop = true;
            //     Context.audioSource.Play();
            // }
            // AudioManager.instance.Adjust3DSound(Context.audioSource, Context.transform.position);
        }


        protected override void Exit(){
            Context.UnregisterRepath();

            // CancelInvoke("PlaySound");
            // if (audioSource.isPlaying) {
            //     audioSource.Stop();
            // }
        }
    }

    private class ReturningState : ImtStateMachine<Enemy1Controller>.State
    {
        protected override void Enter(){
            // Debug.Log("ReturningState: Enter");
            Context.RegisterReturnPath();
            Context.isActive=false;
            Context.hasLastRequestedPlayerGrid = false;
        }
        protected override void Update(){
            if(Context.HasReturnedToStart()){
                Context.SnapToReturningPosition();
                Context.stateMachine.SendEvent((int)StateEventId.Observing);
                return;
            }

            if(!Context.enemy.Chase()){
                // If the Player is out of the tracking range immediately after starting the tracking
                Context.enemy.MoveTowards(Context.transform.position, Context.returningPos, GameUtils.ReverseGeneric4DirectState(Context.startAnimState));
                if(Context.HasReturnedToStart()){
                    Context.SnapToReturningPosition();
                    Context.stateMachine.SendEvent((int)StateEventId.Observing);
                }
            }
        }

        protected override void Exit(){
            Context.UnregisterReturnPath();
        }
    }

    private class OnCollidedMobileWallState : ImtStateMachine<Enemy1Controller>.State
    {
        protected override void Enter(){
            // Debug.Log("OnCollidedMobileWallState: Enter");
            Context.tmpVec = Context.transform.position + GameUtils.ConvertDirectStateToVec3(GameUtils.ReverseGeneric4DirectState(Context.tmpAnimState));
            Context.isActive=false;
        }
        protected override void Update(){
            Context.enemy.MoveTowards(Context.transform.position, Context.tmpVec, GameUtils.ReverseGeneric4DirectState(Context.tmpAnimState));
            if(Context.transform.position == Context.tmpVec){
                Context.stateMachine.SendEvent((int)StateEventId.Returning);
            }
        }
    }

    private class SmokeSearchingState : ImtStateMachine<Enemy1Controller>.State
    {
        protected override void Enter(){
            Context.tmpAnimState = Context.enemy.GetAnimState();
            Context.smokeSearchDirection = Context.ConvertAnimStateToDirection(Context.tmpAnimState);
            Context.smokeSearchEndTime = Time.time + 1f;
            Context.UnregisterRepath();
            Context.enemy.Pause();
        }

        protected override void Update(){
            if(Context.RayCastToPlayer(Context.smokeSearchDirection)){
                Context.stateMachine.SendEvent((int)StateEventId.Chasing);
                return;
            }

            if(Time.time >= Context.smokeSearchEndTime){
                Context.stateMachine.SendEvent((int)StateEventId.Returning);
            }
        }
    }

    private class GameOverState : ImtStateMachine<Enemy1Controller>.State
    {
        protected override void Enter(){
            // Debug.Log("GameOverState: Enter");
            // Context.GameOver();
        }
    }

    private void FindPath1F(bool force = false){
        if(!IsSameFloorAsPlayer()){
            stateMachine.SendEvent((int)StateEventId.Returning);
            return;
        }

        Vector3 playerPosition = MainGameScene.instance.GetPlayerPostion()+new Vector3(0f, -0.125f, 0f);
        int2 playerGrid = pathfinding.GetXY(playerPosition);
        if(!force && hasLastRequestedPlayerGrid && playerGrid.Equals(lastRequestedPlayerGrid)){
            return;
        }

        lastRequestedPlayerGrid = playerGrid;
        hasLastRequestedPlayerGrid = true;

        /* PlayerPos=playerPos+offset(player_scale*0.5f) */
        // enemy.FindPath(transform.position, MainGameScene.instance.GetPlayerPostion()+new Vector3(0f, 0.05f, 0f), EnemyManager1F.instance.pathfinding);
        enemy.FindPath(transform.position, playerPosition, pathfinding);
    }
    private void PeriodicFindPath1F(){
        // InvokeRepeating("FindPath1F", 0f, 2f);   //TODO 秒数の調整必要アリ
        InvokeRepeating("FindPath1F", 0f, repathInterval);
    }

    private void CancelPeriodicFindPath(string periodicName){
        CancelInvoke(periodicName);
    }


    public void RunScheduledRepath(){
        if(!stateMachine.IsCurrentState<ChasingState>()){
            return;
        }

        FindPath1F();
    }

    public void RunScheduledReturnPath(){
        if(!stateMachine.IsCurrentState<ReturningState>()){
            return;
        }

        enemy.InitFinding(returningPos, pathfinding);
        isReturnPathRegistered = false;
    }

    public float GetRepathInterval(){
        return repathInterval;
    }

    private void TryImmediateRepath(){
        if(Time.time < nextImmediateRepathTime){
            return;
        }

        int2 playerGrid = pathfinding.GetXY(GetCurrentPlayerChasePosition());
        if(hasLastRequestedPlayerGrid && GetGridDistance(playerGrid, lastRequestedPlayerGrid) < immediateRepathGridDriftThreshold){
            return;
        }

        FindPath1F(true);
        nextImmediateRepathTime = Time.time + minImmediateRepathInterval;
        EnemyManager1F.instance.DelayNextRepath(this, repathInterval);
    }

    private int GetGridDistance(int2 a, int2 b){
        return Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
    }

    private void RegisterRepath(){
        if(isRepathRegistered){
            EnemyManager1F.instance.MarkRepathDueNow(this);
            return;
        }

        EnemyManager1F.instance.RegisterChasingEnemy(this);
        isRepathRegistered = true;
    }

    private void UnregisterRepath(){
        if(!isRepathRegistered){
            return;
        }

        EnemyManager1F.instance.UnregisterChasingEnemy(this);
        isRepathRegistered = false;
    }

    private void RegisterReturnPath(){
        if(isReturnPathRegistered){
            return;
        }

        EnemyManager1F.instance.RegisterReturningEnemy(this);
        isReturnPathRegistered = true;
    }

    private void UnregisterReturnPath(){
        if(!isReturnPathRegistered){
            return;
        }

        EnemyManager1F.instance.UnregisterReturningEnemy(this);
        isReturnPathRegistered = false;
    }

    internal void EndFindingPath(){
        rb2D.linearVelocity = Vector2.zero;
        if(stateMachine.IsCurrentState<ChasingState>()){
            FindPath1F(true);
            return;
        }

        if(stateMachine.IsCurrentState<ReturningState>()){
            SnapToReturningPosition();
            stateMachine.SendEvent((int)StateEventId.Observing);
            return;
        }
    }

    internal Vector3 GetCurrentPlayerChasePosition(){
        return MainGameScene.instance.GetPlayerPostion()+new Vector3(0f, -0.125f, 0f);
    }

    private void StopMoving(){
        // if (audioSource.isPlaying) {
        //     audioSource.Stop();
        // }
        rb2D.linearVelocity = Vector2.zero;
        enemy.StopAnimation(startAnimState);
    }

    public void GameOver(){
        // if (audioSource.isPlaying) {
        //     audioSource.Stop();
        // }
        rb2D.linearVelocity = Vector2.zero;
        enemy.GameOver();
        stateMachine.SendEvent((int)StateEventId.GameOver);
    }

    private void RayCastToPlayer(){
        if(TryRayCastToPlayer(rayCastDirect)){
            isEnterRecognitionArea = true;
        }
    }

    private bool RayCastToPlayer(Vector2 direction){
        return TryRayCastToPlayer(direction);
    }

    private bool TryRayCastToPlayer(Vector2 direction){
        int layerMask = GetRaycastLayerMask();
        hit = Physics2D.BoxCast(
            transform.position,
            raycastBoxSize,
            0,
            direction,
            raycastDistance,
            layerMask);

        if(debugRaycast && hit.collider != null){
            Debug.Log($"Enemy1 Raycast Hit: {name}, floor={fixedFloor}, hit={hit.collider.name}, tag={hit.collider.tag}");
        }

        return hit.collider != null && hit.collider.CompareTag("Player") && IsSameFloorAsPlayer();
    }

    private int GetRaycastLayerMask(){
        LayerMask obstacleLayerMask = fixedFloor == FloorLevel.First ? obstacleLayerMask1F : obstacleLayerMask2F;
        return playerLayerMask | obstacleLayerMask;
    }

    private bool IsSameFloorAsPlayer(){
        return MainGameScene.instance.GetPlayerFloor() == fixedFloor;
    }

    private void EnterSmoke(){
        if(!stateMachine.IsCurrentState<ChasingState>()) return;
        stateMachine.SendEvent((int)StateEventId.SmokeSearching);
    }

    private Vector2 ConvertAnimStateToDirection(GenericAnimState animState){
        switch(animState){
            case GenericAnimState.Front:
                return Vector2.down;
            case GenericAnimState.Back:
                return Vector2.up;
            case GenericAnimState.Right:
                return Vector2.right;
            case GenericAnimState.Left:
                return Vector2.left;
            default:
                return rayCastDirect;
        }
    }

    private bool CheckExitChasingArea(){
        if(transform.position.x < ChasingAreaMinVec.x || transform.position.x > ChasingAreaMaxVec.x) return true;
        if(transform.position.y < ChasingAreaMinVec.y || transform.position.y > ChasingAreaMaxVec.y) return true;
        return false;
    }

    private bool HasReturnedToStart(){
        return Vector2.Distance(transform.position, returningPos) <= returnArrivalDistance;
    }

    private void SnapToReturningPosition(){
        rb2D.linearVelocity = Vector2.zero;
        rb2D.position = returningPos;
        transform.position = returningPos;
    }

    private void OnDrawGizmosSelected(){
        Vector3 direction = new Vector3(rayCastDirect.x, rayCastDirect.y, 0f);
        if(direction.sqrMagnitude <= 0f){
            return;
        }

        Gizmos.color = fixedFloor == FloorLevel.Second ? Color.cyan : Color.yellow;
        Gizmos.DrawWireCube(transform.position + direction.normalized * raycastDistance, raycastBoxSize);
        Gizmos.DrawLine(transform.position, transform.position + direction.normalized * raycastDistance);
    }
    /*********************/
    /*** BackUp Script ***/
    /*********************/
    // private void MovingSoundManagement(){
    //     if (!audioSource.isPlaying) {
    //         audioSource.Stop();
    //         audioSource.loop = true;
    //         audioSource.Play();
    //     }
    //     GameUtils.Adjust3DSound(audioSource, transform.position, MainGameScene.instance.GetPlayerPostion(), PlayerSceneData.seVolume);
    // }
    /***********************/
    /*** BackUp Script End */
    /**********************/
}


