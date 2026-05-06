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
    }

    // private static string TAG ="Enemy1Controller: ";

    private Enemy1 enemy;
    private ImtStateMachine<Enemy1Controller> stateMachine;
    [SerializeField] private int enemyId;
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

    /* RaycastHit2D */
    private RaycastHit2D hit;
    private int layerMask = 1 << 6| 1 << 7; //Player, MobileWalls, Collider1F
    [SerializeField] private Vector2 rayCastDirect;
    [SerializeField] private float raycastDistance = 0;
    private Vector3 tmpVec;
    private GenericAnimState tmpAnimState;

    /* Pathfinding */
    private Pathfinding pathfinding;
    private int2 gridOffset = new int2(-11, -11);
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

        stateMachine.AddAnyTransition<GameOverState>((int)StateEventId.GameOver);

        stateMachine.SetStartState<ObservingState>();

        enemy = new Enemy1(this, new int2(-11, -11), enemyAnim, startAnimState);


        /* PathFinding */
        // Vector3 gridOffsetVec3 = new Vector3(gridOffset.x, gridOffset.y, 0);
        pathfinding = new Pathfinding(new int2(100, 100), gridOffset);
        pathfinding.SetWallsPlace(EnemyManager1F.instance.cantWalk1F);
        pathfinding.SetGCost(gCosts, 1000000);

    }

    public void FixedUpdate(){
        stateMachine.Update();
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
            if(transform.position.z == collision.gameObject.transform.position.z){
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
        if(collision.gameObject.tag == "PlayerCircle"){
            GameUtils.SetAlpha(spriteRenderer, 1f);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "PlayerCircle"){
            GameUtils.SetAlpha(spriteRenderer, 0f);
        }
    }

    private void OnDestroy() {
        pathfinding.Destroy();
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
            Debug.Log("ObservingState: Enter");
            Context.isEnterRecognitionArea = false;
            Context.isActive = false;
            Context.StopMoving();
        }

        protected override void Update(){
            if(Context.isEnterRecognitionArea){
                Debug.Log("ObservingState: !!!!!!!!!!!!!!!!!!!!!!!!!!");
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
            Debug.Log("ChasingState: Enter");
            Context.PeriodicFindPath1F();
            Context.isActive=true;
            EnemyManager1F.instance.isActive=true;
            MainGameScene.instance.PlayBGM(AudioManager.BgmStateId.EnemyIsActive);
        }
        protected override void Update(){
            if(Context.CheckExitChasingArea()){
                Context.stateMachine.SendEvent((int)StateEventId.Returning);
                return;
            }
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
            Context.CancelPeriodicFindPath("FindPath1F");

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
            // Context.enemy.InitFinding(Context.returningPos, EnemyManager1F.instance.pathfinding);
            Context.enemy.InitFinding(Context.returningPos, Context.pathfinding);
            Context.isActive=false;
        }
        protected override void Update(){
            if(!Context.enemy.Chase()){
                // If the Player is out of the tracking range immediately after starting the tracking
                Context.enemy.MoveTowards(Context.transform.position, Context.returningPos, GameUtils.ReverseGeneric4DirectState(Context.startAnimState));
                if(Context.transform.position == Context.returningPos){
                    Context.stateMachine.SendEvent((int)StateEventId.Observing);
                }
            }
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

    private class GameOverState : ImtStateMachine<Enemy1Controller>.State
    {
        protected override void Enter(){
            // Debug.Log("GameOverState: Enter");
            // Context.GameOver();
        }
    }

    private void FindPath1F(){
        /* PlayerPos=playerPos+offset(player_scale*0.5f) */
        // enemy.FindPath(transform.position, MainGameScene.instance.GetPlayerPostion()+new Vector3(0f, 0.05f, 0f), EnemyManager1F.instance.pathfinding);
        enemy.FindPath(transform.position, MainGameScene.instance.GetPlayerPostion()+new Vector3(0f, 0.05f, 0f), pathfinding);
    }
    private void PeriodicFindPath1F(){
        // InvokeRepeating("FindPath1F", 0f, 2f);   //TODO 秒数の調整必要アリ
        InvokeRepeating("FindPath1F", 0f, 0.5f);
    }

    private void CancelPeriodicFindPath(string periodicName){
        CancelInvoke(periodicName);
    }


    internal void EndFindingPath(){
        rb2D.linearVelocity = Vector2.zero;
        if(stateMachine.IsCurrentState<ReturningState>()){
            stateMachine.SendEvent((int)StateEventId.Observing);
            return;
        }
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
        // hit = Physics2D.Raycast(transform.position, rayCastDirect, raycastDistance, layerMask);
        hit = Physics2D.BoxCast(transform.position,new Vector2(0.8f, 0.5f), 0, rayCastDirect, raycastDistance, layerMask);
        if (hit.collider != null)
        {
            // Debug.Log("RayCast Hit: " + hit.collider.gameObject.name);
            if (hit.collider.tag == "Player")
            {
                if (transform.position.z == hit.collider.gameObject.transform.position.z)
                {
                    isEnterRecognitionArea = true;
                }
            }
        }
    }

    private bool CheckExitChasingArea(){
        if(transform.position.x < ChasingAreaMinVec.x || transform.position.x > ChasingAreaMaxVec.x) return true;
        if(transform.position.y < ChasingAreaMinVec.y || transform.position.y > ChasingAreaMaxVec.y) return true;
        return false;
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


