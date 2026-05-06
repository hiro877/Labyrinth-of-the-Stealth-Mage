using UnityEngine;
using IceMilkTea.Core;
using Unity.Mathematics;
using Hiro877.Utils;
using System.Collections.Generic;

public class Enemy2Controller : MonoBehaviour
{
private enum StateEventId
    {
        Observing,
        Chasing,
        Returning,
        MovingToEdge,
        EdgeToOnEdge,
        OnEdge,
        GameOver,
        GameOverEL,
    }
    // private enum MoveStateId
    // {
    //     Init,
    //     Neutral,
    //     Pause,
    //     Stop,
    // }

    [SerializeField] private bool DEBUG=false;
    private ImtStateMachine<Enemy2Controller> stateMachine;
    [SerializeField] public int enemyId;
    private Animator animator;
    private Animator electricalAnim;
    private float obElectRotZ = 0;
    // private Vector3 enterPubblePos=Vector3.zero;
    // [SerializeField] private bool isElectrified=false;   // 初期位置がPuddle内の場合、帯電エフェクトのためにTrueに設定
    [SerializeField] private GenericAnimState startAnimState;
    [SerializeField] internal float moveSpeed = 1f; //追跡スピード
    private Vector3 returningPos;
    // public bool isEnterRecognitionArea{private get; set;} = false;
    public bool isActive{get; private set;} = false;
    [SerializeField] public Vector2 ChasingAreaMinVecs;
    [SerializeField] public Vector2 ChasingAreaMaxVecs;

    /* Observing */
    [SerializeField] private Vector2 observeDirection;
    [SerializeField] private float raycastDistance;
    [SerializeField] private Vector2 initEdgePos;
    private RaycastHit2D hit;
    private int layerMask = 1 << 8| 1 << 11| 1 << 15;
    /* End Observing */

    /* OnEdgeState */
    private int layerMaskWalls = 1 << 11| 1 << 15;
    /* OnEdgeState End */

    private SpriteRenderer spriteRenderer;
    [SerializeField] SpriteRenderer electrifiedSprite;

    /* Enemy Move */
    private int findPathMaxIndex = 100;
    private List<Vector2> pathVectorList;
    private int currentPathIndex;
    // private Vector2 currentPosition = new Vector2(-100, -100);
    private int2 sourcePos;
    private int2 targetPos;
    private Vector3 gridOffsetVec3;
    // private MoveStateId moveStateId = MoveStateId.Init;
    private GenericAnimState currentAnimState;
    private Vector2 didntFindPathVec = new Vector2(0.01f, 0.01f);
    private bool isFoundPath = false;
    // private Vector3 leaveEdgePos;
    private Vector2 edgeObservingPos;
    private Vector2 edgeObservingDirection;
    private bool isChangingState=false;
    private int nextState;
    /*
    Bug: EnemyがMovingToEdgeStateの時にPlayerがRecognitionAreaへ入って直ぐ出た場合、
        Playerが外に出るので同時にEnemyはChasingStateに遷移する。
        このタイミングでEnemyがChasingSateに入ったにもかかわらず、Playerが外にいる状態になり、
        Enemyが端でずっと止まっている状態が出来上がる。
        対策：isChangingMov2Chaを導入。
    */
    private bool isChangingMov2Cha=false;
    /*
    === isChangingState ===
    - ChasingState      -> MovingToEdgeState Because:RecieveExitPyaler()
    - MovingToEdgeState -> ChasingState      Because:CheckEnterRecognitionArea()
    - ReturningState    -> ChasingState      Because:CheckEnterRecognitionArea()
    ChasingState -> MovingToEdgeStateの時Edgeでギリギリまで待っていると、
    Edgeの次のマスまで追跡してから次のStateに遷移してしまう。
    */
    /* Enemy Move End */
    private bool inPlayerCircle=false;

    /* Pathfinding */
    private Pathfinding pathfinding;
    private int2 gridOffset = new int2(-11, -11);
    [SerializeField] List<Vector3> gCosts;
    /* Pathfinding End */



    private void Start() {
        returningPos = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        electricalAnim = this.transform.GetChild(0).gameObject.GetComponent<Animator>();
        obElectRotZ = electricalAnim.transform.localEulerAngles.z;


        stateMachine = new ImtStateMachine<Enemy2Controller>(this);

        stateMachine.AddTransition<ObservingState, ChasingState>((int)StateEventId.Chasing);
        stateMachine.AddTransition<ChasingState, MovingToEdgeState>((int)StateEventId.MovingToEdge);
        stateMachine.AddTransition<MovingToEdgeState, OnEdgeState>((int)StateEventId.OnEdge);
        stateMachine.AddTransition<OnEdgeState, ReturningState>((int)StateEventId.Returning);
        stateMachine.AddTransition<ReturningState, ObservingState>((int)StateEventId.Observing);

        // stateMachine.AddTransition<ChasingState, EdgeToOnEdgeState>((int)StateEventId.EdgeToOnEdge);
        // stateMachine.AddTransition<EdgeToOnEdgeState, OnEdgeState>((int)StateEventId.OnEdge);

        stateMachine.AddTransition<ObservingState, MovingToEdgeState>((int)StateEventId.MovingToEdge);
        // stateMachine.AddTransition<ReturningState, ChasingState>((int)StateEventId.Chasing);
        stateMachine.AddTransition<MovingToEdgeState, ChasingState>((int)StateEventId.Chasing);

        stateMachine.AddAnyTransition<GameOverState>((int)StateEventId.GameOver);
        stateMachine.AddAnyTransition<GameOverELState>((int)StateEventId.GameOverEL);

        stateMachine.SetStartState<ObservingState>();

        /* Move */
        // gridOffsetVec3 = new Vector3(-11, -11, 0);
        // GameUtils.SetAlpha(electrifiedSprite, 1f);

        /* PathFinding */
        gridOffsetVec3 = new Vector3(gridOffset.x, gridOffset.y, 0);
        pathfinding = new Pathfinding(new int2(100, 100), gridOffset);
        pathfinding.SetWallsPlace(Enemy2Manager.instance.cantWalk1F);
        pathfinding.SetGCost(gCosts, 1000000);

    }
    void FixedUpdate(){
        stateMachine.Update();
        // // x, y軸方向の移動範囲制限
        // Vector3 pos = transform.position;
        // pos.x = Mathf.Clamp(pos.x, ChasingAreaMinVecs.x+0.5f, ChasingAreaMaxVecs.x-0.5f);
        // pos.y = Mathf.Clamp(pos.y, ChasingAreaMinVecs.y+0.5f, ChasingAreaMaxVecs.y-0.5f);
        // transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.tag == "PlayerCircle"){
            GameUtils.SetAlpha(spriteRenderer, 1f);
            // if(isElectrified) GameUtils.SetAlpha(electrifiedSprite, 1f);
            GameUtils.SetAlpha(electrifiedSprite, 1f);
            inPlayerCircle=true;
        }
        if(collider.gameObject.tag=="MovingWalls"){
            // Debug.Log("1111111111111111");
            /* Stage 2では tag"MovingWalls"をPuddles objectに割り当てる */
            // isElectrified = true;
            collider.gameObject.GetComponent<Puddle>().isElectrifiedList[enemyId] = true;
            if(inPlayerCircle) GameUtils.SetAlpha(electrifiedSprite, 1f);
        }
        // if(collider.gameObject.tag=="Player"){
        //     Debug.Log("Enemy2Controller: OnTriggerEnter2D(): Player");
        // }
        if(collider.gameObject.tag == "Player" && !MainGameScene.instance.isPlayerDieOrGoal){
            MainGameScene.instance.isPlayerDieOrGoal = true;
            GameUtils.SetAlpha(spriteRenderer, 1);
            Enemy2Manager.instance.GameOver();
            // Debug.Log("GameOverGameOverGameOverGameOver");
            MainGameScene.instance.PlayerIsDead();
            // Debug.Log("PlayerIsDeadPlayerIsDeadPlayerIsDead");
        }
    }
    void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.gameObject.tag == "PlayerCircle"){
            GameUtils.SetAlpha(spriteRenderer, 0f);
            GameUtils.SetAlpha(electrifiedSprite, 0f);
            inPlayerCircle=false;
        }
        // if(collider.gameObject.tag=="MovingWalls"){
        //     /* Stage 2では tag"MovingWalls"をPuddles objectに割り当てる */
        //    if(!collider.bounds.Contains(transform.position)){
        //         Debug.Log("2222222222222222222");
        //         isElectrified = false;
        //         // electricalAnim.Play("IsIdle",0,0);
        //         GameUtils.SetAlpha(electrifiedSprite, 0f);
        //         collider.gameObject.GetComponent<Puddle>().isElectrifiedList[enemyId] = false;
        //     }
        // }
    }

    private void OnDestroy() {
        pathfinding.Destroy();
    }

    // public void RecieveExitPuddle(){
    //     // Debug.Log("2222222222222222222");
    //     isElectrified = false;
    //     GameUtils.SetAlpha(electrifiedSprite, 0f);
    //     // collider.gameObject.GetComponent<Puddle>().isElectrifiedList[enemyId] = false;
    // }

    private bool RayCastToPlayer(Vector2 direction, float raycastDistance){
        if(raycastDistance == 0) return false;
        // hit = Physics2D.Raycast(transform.position, direction, raycastDistance+0.5f, layerMask);
        // Debug.Log(new Vector2(transform.position.x, transform.position.y) + direction);
        hit = Physics2D.BoxCast(new Vector2(transform.position.x, transform.position.y) + direction,new Vector2(0.8f, 0.7f), 0, direction, raycastDistance+0.5f, layerMask);
        if (hit.collider != null)
        {
            if(hit.collider.tag == "Player"){
                // Debug.Log(hit.collider.gameObject.transform.position);
                // Debug.Log(hit.collider.gameObject.name);
                // return true;
                // Debug.Log(CheckAhead(observeDirection));
                // return CheckAhead(observeDirection);
                return true;
            }
        }
        return false;
    }

    private bool RayCastToWalls(Vector2 direction){
        /*
            float raycastDistance=20f; //Stageの端まで届く距離（Stage2は最大12）
        */
        hit = Physics2D.BoxCast(new Vector2(transform.position.x, transform.position.y) + direction,new Vector2(0.8f, 0.7f), 0, direction, 20f, layerMaskWalls);
        if (hit.collider != null)
        {
            if(hit.collider.tag == "Walls"){
                // Debug.Log(hit.collider.gameObject.transform.position);
                // Debug.Log(hit.collider.gameObject.name);
                // return true;
                // Debug.Log(CheckAhead(observeDirection));
                // return CheckAhead(observeDirection);
                return true;
            }
        }
        return false;
    }

    private bool CheckAhead(Vector2 direction){
        /*
        return true;  -> Playerがまだ目の前にいる
        return false; -> Playerが目の前からいなくなった
        */
        // Debug.Log("CheckAhead");
        /* Tempolaly Added by hiro877 in 2024/01/07 */
        if(RayCastToWalls(direction)) return false;
        /* End Tempolaly Added by hiro877 in 2024/01/07 */

        if(direction == Vector2.up || direction == Vector2.down){
            float upLimit=Mathf.Ceil(transform.position.x);
            float lowLimit=Mathf.Floor(transform.position.x);
            // if(MainGameScene.instance.GetPlayerPostion().x < lowLimit || MainGameScene.instance.GetPlayerPostion().x > upLimit){
            if(MainGameScene.instance.GetPlayerColCenter().x < lowLimit || MainGameScene.instance.GetPlayerColCenter().x > upLimit){
                return false;
           }
            else{
                return true;
            }

        }
        // else if(edgeObservingDirection == Vector2.right || edgeObservingDirection == Vector2.left){
        else{
            float upLimit=Mathf.Ceil(transform.position.y);
            float lowLimit=Mathf.Floor(transform.position.y);
            // if(MainGameScene.instance.GetPlayerPostion().y < lowLimit || MainGameScene.instance.GetPlayerPostion().y > upLimit){
            if(MainGameScene.instance.GetPlayerColCenter().y < lowLimit || MainGameScene.instance.GetPlayerColCenter().y > upLimit){
                return false;
                }
            else{
                return true;
            }
        }
    }


    private class ObservingState : ImtStateMachine<Enemy2Controller>.State
    {
        protected override void Enter(){
            if(Context.DEBUG) Debug.Log("ObservingState: Enter, "+Context.enemyId);
            Context.transform.position=Context.returningPos;
            Context.isChangingState = false;
            Context.StopAnimation(Context.startAnimState);
            Context.electricalAnim.transform.rotation = Quaternion.Euler(0.0f, 0.0f, Context.obElectRotZ);
            Context.isChangingMov2Cha = false;
            // Context.animator.Play("Idle",0,0);
        }
        protected override void Update(){
            if(Context.RayCastToPlayer(Context.observeDirection, Context.raycastDistance)){
                // 前方に敵を発見した時、追いかけるStateへ遷移
                if(Context.CheckEnterRecognitionArea()){
                    // ChasingArea内にPlayerがいる場合はChasingStateへ
                    Context.stateMachine.SendEvent((int)StateEventId.Chasing);
                }
                else{
                    // ChasingArea外にPlayerがいる場合はMovingToEdgeStateへ
                    Context.stateMachine.SendEvent((int)StateEventId.MovingToEdge);
                    Context.edgeObservingPos = Context.initEdgePos;
                    Context.edgeObservingDirection = Context.observeDirection;
                }
                
            }
        }
    }
    private class ChasingState : ImtStateMachine<Enemy2Controller>.State
    {
        protected override void Enter(){
            if(Context.DEBUG) Debug.Log("ChasingState: Enter, "+Context.enemyId);
            if(Context.isChangingMov2Cha){
                Context.stateMachine.SendEvent((int)StateEventId.MovingToEdge);
                // Context.isChangingMov2Cha = false;
                // return;
            }
            Context.PeriodicFindPath1F();
            Context.isActive=true;
            Context.isChangingState = false;
            Enemy2Manager.instance.isActive=true;
            MainGameScene.instance.PlayBGM(AudioManager.BgmStateId.EnemyIsActive);
            Context.isChangingMov2Cha = false;
        }
        protected override void Update(){
            if(Context.Chase()){    //ChaseWithFindPath
                // do nothing
            }
            else{
                // Didn't find a path!
                Context.stateMachine.SendEvent((int)StateEventId.Returning);
            }
            // x, y軸方向の移動範囲制限
            Vector3 pos = Context.transform.position;
            pos.x = Mathf.Clamp(pos.x, Context.ChasingAreaMinVecs.x+0.5f, Context.ChasingAreaMaxVecs.x-0.5f);
            pos.y = Mathf.Clamp(pos.y, Context.ChasingAreaMinVecs.y+0.5f, Context.ChasingAreaMaxVecs.y-0.5f);
            Context.transform.position = pos;
        }


        protected override void Exit(){
            Context.CancelPeriodicFindPath("FindPath1F");
        }
    }

    private class MovingToEdgeState : ImtStateMachine<Enemy2Controller>.State
    {
        protected override void Enter(){
            if(Context.DEBUG) Debug.Log("MovingToEdgeState: Enter, "+Context.enemyId);
            // Debug.Log(Context.edgePos);
            if((Vector2)Context.transform.position == Context.edgeObservingPos){
                Context.stateMachine.SendEvent((int)StateEventId.OnEdge);
            }
            else{
                Context.FindingToEdge(Context.edgeObservingPos, Context.pathfinding);
            }
            if(!Context.isActive){
                Context.isActive=true;
                Context.isChangingState = false;
                Enemy2Manager.instance.isActive=true;
                MainGameScene.instance.PlayBGM(AudioManager.BgmStateId.EnemyIsActive);
            }
        }
        protected override void Update(){
            /* 
                Edgeから離れた後、Playerが侵入してきた場合は再度追いかける。
            */
            // if((Vector2)Context.transform.position == Context.edgePos){
            //     Context.stateMachine.SendEvent((int)StateEventId.Chasing);
            // }

            if(Context.CheckEnterRecognitionArea()){
                Context.isChangingState = true;
                Context.nextState = (int)StateEventId.Chasing;
            }

            if(!Context.Chase()){
                // If the Player is out of the tracking range immediately after starting the tracking
                // Debug.Log("If the Player is out of the tracking range immediately after starting the tracking");
                // Context.MoveTowards(Context.transform.position, Context.returningPos);
                Context.transform.position = Vector3.MoveTowards(Context.transform.position, Context.returningPos, Time.fixedDeltaTime*Context.moveSpeed);
                if(Context.transform.position == Context.returningPos){
                    Context.stateMachine.SendEvent((int)StateEventId.Observing);
                }
            }
        }
    }

    // private class EdgeToOnEdgeState : ImtStateMachine<Enemy2Controller>.State
    // {
    //     protected override void Enter(){
    //         if(Context.DEBUG) Debug.Log("EdgeToOnEdgeState: Enter, "+Context.enemyId);
    //     }
    //     protected override void Update(){
    //         /* 
    //             Edgeから離れた後、Playerが侵入してきた場合は再度追いかける。
    //         */
    //         if((Vector2)Context.transform.position == Context.edgeObservingPos){
    //             Context.stateMachine.SendEvent((int)StateEventId.OnEdge);
    //         }
    //         Context.transform.position = Vector3.MoveTowards(Context.transform.position, Context.edgeObservingPos, Time.fixedDeltaTime*Context.moveSpeed);
    //         // currentAnimState = MovingAnimation(targetPosition - sourcePosition);
    //     }
    // }

    private class OnEdgeState : ImtStateMachine<Enemy2Controller>.State
    {
        protected override void Enter(){
            if(Context.DEBUG) Debug.Log("OnEdgeState: Enter, "+Context.enemyId+": "+Context.transform.position);
            Context.isChangingState = false;
            // Context.StopMoving();
            /* 
                １．先にEdgeから離れる向きを保存する（進行方向と反対）。
                ２．弾の発射方向を設定する（プレイヤーがExitした方向）。Edgeに到達下方向と異なるパターンがあるため
            */
            // Context.SetLeaveEdgePos();
            Context.MovingAnimation(Context.edgeObservingDirection);
        }
        protected override void Update(){
            if(Context.CheckAhead(Context.edgeObservingDirection)){
                // Context.Shoot();
            }
            else{
                // Context.stateMachine.SendEvent((int)StateEventId.LeavingEdge);
                Context.stateMachine.SendEvent((int)StateEventId.Returning);
            }
        }
    }

    private class ReturningState : ImtStateMachine<Enemy2Controller>.State
    {
        // protected override void Enter(){
        //     // Debug.Log("EnemyBController: ReturningState");
        //     if(Context.CheckInOriginalPos(Context.originalPos)) Context.stateMachine.SendEvent((int)StateEventId.Observing);
        //     if(Context.CheckInOriginalPos(Context.originalPos+GameUtils.ConvertDirectStateToVec3(Context.stateObservingId))) Context.stateMachine.SendEvent((int)StateEventId.Observing);
        //     Context.PlayReturnAnimation();
        //     Enemy5Manager.instance.SetIsActiveList(Context.enemyId, false);
        // }
        // protected override void Update(){
        //     if (Context.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f)
        //     {
        //         if(!Context.CheckInOriginalPos(Context.originalPos))return;
        //         Context.stateMachine.SendEvent((int)StateEventId.Observing);
        //         return;
        //     }
        // }
        protected override void Enter(){
            if(Context.DEBUG) Debug.Log("ReturningState: Enter, "+Context.enemyId);
            Context.InitFinding(Context.returningPos, Context.pathfinding);
            Context.isActive=false;
        }
        protected override void Update(){
            /* 
                Edgeから離れた後、Playerが侵入してきた場合は再度追いかける。
            */
            // if(Context.CheckEnterRecognitionArea()){
            //     // Context.stateMachine.SendEvent((int)StateEventId.Chasing);
            //     // return;
            // }


            if(!Context.Chase()){
                // If the Player is out of the tracking range immediately after starting the tracking
                // Debug.Log("If the Player is out of the tracking range immediately after starting the tracking");
                Context.transform.position = Vector3.MoveTowards(Context.transform.position, Context.returningPos, Time.fixedDeltaTime*Context.moveSpeed);
                if(Context.transform.position == Context.returningPos){
                    Context.stateMachine.SendEvent((int)StateEventId.Observing);
                }
            }

            if(Context.transform.position == Context.returningPos){
                Context.stateMachine.SendEvent((int)StateEventId.Observing);
                return;
            }
            // if(Context.CheckEnterRecognitionArea()){
            //     // Context.stateMachine.SendEvent((int)StateEventId.Chasing);
            //     // return;
            //     Context.isChangingState = true;
            //     Context.nextState = (int)StateEventId.Chasing;
            // }
        }
    }

    private class GameOverState : ImtStateMachine<Enemy2Controller>.State
    {
        protected override void Enter(){
            if(Context.DEBUG) Debug.Log("GameOverState: Enter, "+Context.enemyId);
        }
    }

    private class GameOverELState : ImtStateMachine<Enemy2Controller>.State
    {
        protected override void Enter(){
            if(Context.DEBUG) Debug.Log("GameOverELState: Enter, "+Context.enemyId);
            // Context.GameOver();
            // Context.endSprite = Context.electrifiedSprite.sprite;
            // Debug.Log(Context.enemyId+", "+Context.electrifiedSprite.sprite.name);
            if(Context.electrifiedSprite.color.a == 0){
                Context.electricalAnim.Play("isElectrified",0,0);
            }
            else{
                Context.electricalAnim.enabled = false;
            }
            // Context.electricalAnim.Play("isElectrified",0,0);
            // Context.electrifiedSprite.sprite = sprite;
        }

        protected override void Update(){
            if(Enemy2Manager.instance.currentElectrifiedList!=null){
                // Debug.Log(Context.enemyId);
                if(Enemy2Manager.instance.currentElectrifiedList[Context.enemyId]){
                    GameUtils.SetAlpha(Context.electrifiedSprite, 1f);
                    GameUtils.SetAlpha(Context.spriteRenderer, 1f);
                    Context.stateMachine.SendEvent((int)StateEventId.GameOver);
                }
                else{
                    GameUtils.SetAlpha(Context.electrifiedSprite, 0f);
                    GameUtils.SetAlpha(Context.spriteRenderer, 0f);
                }
            }
        }
    }

    public void RecieveExitPyaler(Vector3 edgePos, Vector3 exitDirection){
        if(DEBUG) Debug.Log("RecieveExitPyaler(), CurrentStateName="+stateMachine.CurrentStateName+", enemyId="+enemyId);
        // if(!stateMachine.IsCurrentState<ChasingState>()) return;
        // edgeObservingPos = edgePos;
        // edgeObservingDirection = exitDirection;
        // stateMachine.SendEvent((int)StateEventId.MovingToEdge);
        if(stateMachine.IsCurrentState<ChasingState>()){
            edgeObservingPos = edgePos;
            edgeObservingDirection = exitDirection;
            stateMachine.SendEvent((int)StateEventId.MovingToEdge);
        }
        else if(stateMachine.IsCurrentState<MovingToEdgeState>()){
            edgeObservingPos = edgePos;
            edgeObservingDirection = exitDirection;
            isChangingMov2Cha = true;
        }
        else{
            //  do nothing
        }


        // Debug.Log("stateMachine.SendEvent((int)StateEventId.MovingToEdge);");
        // if(!stateMachine.IsCurrentState<ChasingState>()) return;
        
        // if(edgePos != new Vector3(1000, 1000)){
        //     edgeObservingPos = edgePos;
        //     edgeObservingDirection = exitDirection;
        //     // stateMachine.SendEvent((int)StateEventId.MovingToEdge); //Save
        //     Debug.Log("RecieveExitPyaler:"+edgePos+", isChangingState="+isChangingState);
        //     if(GameUtils.GetCentralCoordinate(transform.position) == edgePos){
        //         stateMachine.SendEvent((int)StateEventId.EdgeToOnEdge);
        //     }
        //     else{
        //         // isChangingState = true;
        //         // nextState = (int)StateEventId.MovingToEdge;
        //         stateMachine.SendEvent((int)StateEventId.MovingToEdge);
        //     }
        // }

    }

    private bool CheckEnterRecognitionArea(){
        Vector3 playerPos=MainGameScene.instance.GetPlayerPostion();
        // for (int i = 0; i < ChasingAreaMaxVecs.Count; i++)
        // {
        //     if( ( (playerPos.x >= ChasingAreaMinVecs[i].x) && (playerPos.x <= ChasingAreaMaxVecs[i].x) ) &&
        //      (playerPos.y >= (ChasingAreaMinVecs[i].y) && playerPos.y <= (ChasingAreaMaxVecs[i].y)) ) return true;
        // }
        if( ( (playerPos.x >= ChasingAreaMinVecs.x) && (playerPos.x <= ChasingAreaMaxVecs.x) ) &&
            (playerPos.y >= (ChasingAreaMinVecs.y) && playerPos.y <= (ChasingAreaMaxVecs.y)) ) {
                return true;
        }
        return false;
    }

    /********** Move Start ***********/
    private bool Chase(){
        /*
        Pathが見つからなかった時　False　を返す。
        */

        // if(isElectrified){
        //     Debug.Log("AAAAAAAAAAAAA");
        //     // if (colliderPuddles.OverlapPoint(this.transform.position)) 
        //     // {
        //     //     Debug.Log ("重なってるよー！");
        //     // }
        //     if(colliderPuddles.bounds.Contains(this.transform.position)){
        //         Debug.Log ("重なってるよー！");
        //     }
        //     else{
        //         // isElectrified = false;
        //         // electricalAnim.SetBool("isMoving", false);
        //     }
        // }

        if(isFoundPath){
            AStarMovement();
            return true;
        }
        else{
            return false;
        }
    }
    // private bool ChaseWithFindPath(){
    //     /*
    //     Pathが見つからなかった時　False　を返す。
    //     */
    //     if(isFoundPath){
    //         AStarMovement2();
    //         return true;
    //     }
    //     else{
    //         return false;
    //     }
    // }

    private void AStarMovement() {
        if (pathVectorList != null) {
            Vector2 targetPosition = pathVectorList[currentPathIndex];
            Vector2 sourcePosition = transform.position; 
            // Debug.Log("targetPosition: "+targetPosition + "sourcePosition: "+sourcePosition+ ", "+(targetPosition-sourcePosition));

            if (sourcePosition == targetPosition) {
                // if(isUpdatingCurrentPathIndex) return;
                
                currentPathIndex++;
                if(isChangingState) {
                    // Debug.Log("AStarMovement: isChangingState="+isChangingState);
                    stateMachine.SendEvent(nextState);
                    isChangingState = false;
                }
                // isUpdatingCurrentPathIndex = true;
                if (currentPathIndex >= findPathMaxIndex){
                    pathVectorList = null;
                    EndFindingPath();
                    return;
                }
            }
            else{
                // Debug.Log("www");
                // isUpdatingCurrentPathIndex = false;
                // currentDirerction = GameUtils.AngleTo4Direction( GameUtils.GetAngle(sourcePosition, targetPosition) );
                // Debug.Log(targetPosition - sourcePosition);
                // Vector3 vec = targetPosition - sourcePosition;
                // if(vec.x > vec.y){
                //     vec.y = 0;
                // }
                // else{
                //     vec.x = 0;
                // }
                transform.position = Vector3.MoveTowards(sourcePosition, targetPosition, Time.fixedDeltaTime*moveSpeed);
                currentAnimState = MovingAnimation(targetPosition - sourcePosition);
            }
        }
    }

// private void AStarMovement2() {
//         if (pathVectorList != null) {
//             Vector2 targetPosition = pathVectorList[currentPathIndex];
//             Vector2 sourcePosition = transform.position; 
//             // Debug.Log("targetPosition: "+targetPosition + "sourcePosition: "+sourcePosition+ ", "+(targetPosition-sourcePosition));

//             if (sourcePosition == targetPosition) {
//                 // if(isUpdatingCurrentPathIndex) return;
//                 FindPath1F();
                
//                 currentPathIndex++;
//                 if(isChangingState) {
//                     Debug.Log("AStarMovement: isChangingState="+isChangingState);
//                     stateMachine.SendEvent(nextState);
//                     isChangingState = false;
//                 }
//                 // isUpdatingCurrentPathIndex = true;
//                 // if (currentPathIndex >= findPathMaxIndex){
//                 //     pathVectorList = null;
//                 //     EndFindingPath();
//                 //     return;
//                 // }
//             }
//             else{
//                 // Debug.Log("www");
//                 // isUpdatingCurrentPathIndex = false;
//                 // currentDirerction = GameUtils.AngleTo4Direction( GameUtils.GetAngle(sourcePosition, targetPosition) );
//                 // Debug.Log(targetPosition - sourcePosition);
//                 // Vector3 vec = targetPosition - sourcePosition;
//                 // if(vec.x > vec.y){
//                 //     vec.y = 0;
//                 // }
//                 // else{
//                 //     vec.x = 0;
//                 // }
//                 transform.position = Vector3.MoveTowards(sourcePosition, targetPosition, Time.fixedDeltaTime*moveSpeed);
//                 currentAnimState = MovingAnimation(targetPosition - sourcePosition);
//             }
//         }
//     }

    // private void AStarMovement() {
    //     if (pathVectorList != null) {
    //         // Debug.Log(pathVectorList[currentPathIndex]);
    //         if (currentPathIndex >= findPathMaxIndex){
    //             pathVectorList = null;
    //             EndFindingPath();
    //             return;
    //         }

    //         Vector2 targetPosition = pathVectorList[currentPathIndex];
    //         Vector2 sourcePosition = transform.position; 

    //         if (sourcePosition == targetPosition) {
    //             currentPathIndex++;
    //         }

    //         // currentDirerction = GameUtils.AngleTo4Direction( GameUtils.GetAngle(sourcePosition, targetPosition) );
    //         Debug.Log(targetPosition);
    //         transform.position = Vector3.MoveTowards(sourcePosition, targetPosition, Time.fixedDeltaTime*moveSpeed);
    //         animState = MovingAnimation(targetPosition - sourcePosition);
    //     }
    // }

    private void FindPath(Vector3 enemyPos, Vector3 playerPos, Pathfinding pf){
        isFoundPath = true;
        // Debug.Log("FindPath()");

        GameUtils.GetXY(enemyPos, gridOffsetVec3, out sourcePos);
        GameUtils.GetXY(playerPos, gridOffsetVec3, out targetPos);
        // Debug.Log(enemyPos + ", " +   playerPos + ": " + sourcePos + ", " +   targetPos);
        List<Vector2> targetVectorList = pf.FindPath(sourcePos, targetPos);
        // Debug.Log("<color=yellow>targetVectorList.Count = " +   targetVectorList.Count + "</color>");
        // for (int i = 0; i < targetVectorList.Count; i++)
        // {
        //     Debug.Log("<color=green>"+targetVectorList[i]+"</color>");   
        // }

        /* Add by hiro877 2024 */
        if(sourcePos.x == targetPos.x && sourcePos.y == targetPos.y){
            // stateMachine.SendEvent((int)StateEventId.OnEdge);
            return;
        }
        /* Add by hiro877 2024 */

        if(targetVectorList[0] == didntFindPathVec){
            Debug.Log("<color=red>FindPath, statemachine="+ stateMachine.CurrentStateName + "</color>");
            isFoundPath = false;
            return;
        }
        SetTargetPosition(targetVectorList);
    }

    private void FindPath1F(){
        /* PlayerPos=playerPos+offset(player_scale*0.5f) */
        FindPath(transform.position, MainGameScene.instance.GetPlayerPostion()+new Vector3(0f, 0.05f, 0f), pathfinding);
    }
    private void PeriodicFindPath1F(){
        // InvokeRepeating("FindPath1F", 0f, 2f);   //TODO 秒数の調整必要アリ
        InvokeRepeating("FindPath1F", 0f, 0.5f);
    }

    private void CancelPeriodicFindPath(string periodicName){
        CancelInvoke(periodicName);
    }


    private void EndFindingPath(){
        // Debug.Log("EndFindingPath()");
        // rb2D.velocity = Vector2.zero;
        if(stateMachine.IsCurrentState<ReturningState>()){
            stateMachine.SendEvent((int)StateEventId.Observing);
            return;
        }
        if(stateMachine.IsCurrentState<MovingToEdgeState>()){
            stateMachine.SendEvent((int)StateEventId.OnEdge);
            return;
        }
    }

    private void SetTargetPosition(List<Vector2>  targetVectorList) {
        currentPathIndex = 0;
        pathVectorList = targetVectorList;
        // moveStateId = MoveStateId.Init;
        if (pathVectorList != null && pathVectorList.Count > 1) {
            findPathMaxIndex = (int)pathVectorList[0].x;
            // Debug.Log("SetTargetPosition "+pathVectorList[1]);
            pathVectorList.RemoveAt(0);
        }
    }

    private void InitFinding(Vector3 targetP, Pathfinding pf){
        isFoundPath = true;
        // moveStateId = MoveStateId.Init;
        pathVectorList = null;
        // rb2D.velocity = Vector2.zero;

        GameUtils.GetXY(transform.position, gridOffsetVec3, out sourcePos);
        GameUtils.GetXY(targetP, gridOffsetVec3, out targetPos);
        // Debug.Log(enemy6Controller.transform.position + ", " + targetP);
        // Debug.Log(sourcePos + ", " + targetPos);
        List<Vector2> targetVectorList = pf.FindPath(sourcePos, targetPos);
        // foreach (var item in targetVectorList)
        // {
        //     Debug.Log(item);
        // }

        if(targetVectorList[0] == didntFindPathVec){
            Debug.Log("<color=red>InitFindPath, statemachine="+ stateMachine.CurrentStateName + "</color>");
            isFoundPath = false;
            return;
        }
        SetTargetPosition(targetVectorList);
    }

    private void FindingToEdge(Vector3 targetP, Pathfinding pf){
        isFoundPath = true;
        pathVectorList = null;

        GameUtils.GetXY(transform.position, gridOffsetVec3, out sourcePos);
        GameUtils.GetXY(targetP, gridOffsetVec3, out targetPos);
        // Debug.Log(enemy6Controller.transform.position + ", " + targetP);
        // Debug.Log(sourcePos + ", " + targetPos);

        List<Vector2> targetVectorList = pf.FindPath(sourcePos, targetPos);
        // foreach (var item in targetVectorList)
        // {
        //     Debug.Log(item);
        // }

        if(targetVectorList[0] == didntFindPathVec){
            Debug.Log("<color=red>FindingToEdge, statemachine="+ stateMachine.CurrentStateName + "</color>");
            isFoundPath = false;
            stateMachine.SendEvent((int)StateEventId.OnEdge);
            return;
        }
        SetTargetPosition(targetVectorList);
    }

    // private void StopAnimation(GenericAnimState startAnimState){
    //     this.GetComponent<Animator>().enabled = false;
    // }
    /* Move End */

    /* Animation Start */
    private GenericAnimState MovingAnimation(Vector2 relativePos){
        animator.SetBool("isMoving", true);
        GenericAnimState animState;
        if(Mathf.Abs(relativePos.x) > Mathf.Abs(relativePos.y)){
            electricalAnim.transform.rotation = Quaternion.AngleAxis(0, Vector3.forward);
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
            electricalAnim.transform.rotation = Quaternion.AngleAxis(90, Vector3.forward);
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

    private void StopAnimation(GenericAnimState animState){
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
    /* Animation End */

    public void GameOver(){
        if(!stateMachine.IsCurrentState<GameOverState>()){
            animator.enabled = false;
            electricalAnim.enabled = false;
            stateMachine.SendEvent((int)StateEventId.GameOver);
        }
    }
    public void GameOverEL(){
        if(!stateMachine.IsCurrentState<GameOverState>() && !stateMachine.IsCurrentState<GameOverELState>()){
            // if(isElectrocution){
            //     GameUtils.SetAlpha(spriteRenderer, 1f);
            // }
            // else{
            //     animator.enabled = false;
            // }
            animator.enabled = false;
            // Debug.Log(enemyId+", "+isElectrocution+", "+electrifiedSprite.sprite.name);
            stateMachine.SendEvent((int)StateEventId.GameOverEL);
        }
    }
}
