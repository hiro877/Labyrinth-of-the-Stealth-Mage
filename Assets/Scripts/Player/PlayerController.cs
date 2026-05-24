using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Events;
using Hiro877.Utils;

// using UnityEngine.Experimental.Rendering.Universal;

[System.Serializable]
public class PlayerData
{
    public int currentEchoNum;
    public Vector2 pos;
}

public enum FloorLevel
{
    First = 1,
    Second = 2
}

public class PlayerController : MonoBehaviour
{
    private Player player;

    public enum PlayerState
    {
        Alive,
        Dead,
        Clear
    }
    /* For Debug */
    [SerializeField] private bool DEBUG = false;
    private bool isOnMouseDrag = false;
#if ENABLE_DEBUG_PANEL
    private float dragMinX;
    private float dragMinY;
    private float dragMaxX;
    private float dragMaxY;
#endif

    [SerializeField] private EnemyManagerBase enemyManagerBase=null;
    // [SerializeField] private CapsuleCollider2D collider1F;
    // [SerializeField] private Collider2D collider2F;
    [SerializeField] private Vector3 startPos;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;
    public Animator playerAnim;

    // public RotateWalls rotateWalls;
    public FixedJoystick joystick;  //インスペクターからプレファブの『Fixed Joystick』を追加。
    [SerializeField] private Rigidbody2D rb;
    AudioSource audioSource;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip footstepSound; //D:\00_DevelopGame\ShoujoMeikyu\UnityProject\ShojoMeikyu\Assets\AudioSources\Player\Moving\3_hashiri.ogg
    [SerializeField] private AudioClip pushWallSound;
    [SerializeField] private AudioClip doorShutterSound = null;

    // [SerializeField] public AudioManager audioManager;
    internal PlayerState playerState = PlayerState.Alive;
    private Player.AnimState animState = Player.AnimState.Front;
    private Vector3 previousStep = Vector3.zero;
    private Vector3 currentInputVec = Vector3.zero;
    // private Vector3 previousInputVec = Vector3.zero;
    // private SpriteRenderer spriteRenderer;
    // public bool isOnWallColliderInMoving { get; private set; } = false;
    // private bool isIgnoreXInput=false;

    /* FadeInCollider */
    // private bool isUpdateCollider = false;
    // private float maxColliderOffset;
    // private float updateCollDelta = 0.02f;
    // private bool useFootstepSound = false;

    /* OnCollider */
    private GameObject lastColliderObject = null;
    private IPlayerAction currentPlayerAction = null;
    private Coroutine floorMoveCoroutine = null;
    private bool isActionInputLocked = false;
    [SerializeField] private FloorLevel currentFloor = FloorLevel.First;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        player = new Player(new PlayerInputComponent(joystick), playerAnim, audioSource,
                            walkSpeed, runSpeed, deathSound, footstepSound);

        // if(collider1F!=null) maxColliderOffset = collider1F.offset.y;
        if(!DEBUG) transform.position = startPos;
#if ENABLE_DEBUG_PANEL
    dragMinX = Screen.width*0.2f;
    dragMaxX = Screen.width*0.8f;
    dragMinY = Screen.height*0.2f;
    dragMaxY = Screen.height*0.8f;
    // Debug.Log(dragMinX);
    // Debug.Log(dragMaxX);
    // Debug.Log(dragMinY);
    // Debug.Log(dragMaxY);
#endif
    }

    void Update(){
        // Debug.Log("CrystalBullet: Update()");
        player.Update();
    }

    private void FixedUpdate() {
        // Debug.Log("CrystalBullet: FixedUpdate()");
        previousStep = transform.position;
        currentInputVec = player.inputVec;
        player.FixedUpdate(player, rb);
        animState = player.animState;

        // FixedUpdateCollider();
    }

    // private void OnAnimatorMove() {
    //     Debug.Log("CrystalBullet: OnAnimatorMove()");
    // }

    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.tag == "Enemies" || collision.gameObject.tag == "HiddenEnemies" || collision.gameObject.tag =="EnemyB"){
            if(!IsEnemyCollisionOnCurrentFloor(collision.gameObject)){
                return;
            }

            // Debug.Log("TTTTTTTTTTTTTTTTTTTTT");
            // if(MainGameScene.instance.isPlayerDieOrGoal) return;
            MainGameScene.instance.isPlayerDieOrGoal = true;

            if(!DEBUG)Dead(collision.gameObject.GetComponent<SpriteRenderer>());
            // Dead(collision.gameObject.GetComponent<SpriteRenderer>());
            return;
        }

        if(collision.gameObject.tag=="DoorShutter" && !MainGameScene.instance.isPlayerDieOrGoal){
            // collision.gameObject.GetComponent<Animator>().Play("doorshutter_open");
            // if(doorShutterSound != null)
            //     MainGameScene.instance.PlaySe(doorShutterSound);
            if(collision.gameObject != lastColliderObject){
                MainGameScene.instance.isPlayerDieOrGoal = true;
                Animator doorAnimator = collision.gameObject.GetComponent<Animator>();
                DoorShutter doorShutter = collision.gameObject.GetComponent<DoorShutter>();
                AudioClip doorEnterSound = doorShutter != null && doorShutter.enterSound != null
                    ? doorShutter.enterSound
                    : doorShutterSound;

                player.animatorTemp = doorAnimator;
                player.futuerInputVec = doorShutter != null
                    ? GameUtils.ConvertDirectStateToVec3(doorShutter.enterDirection)
                    : Vector2.zero;
                EnterDoor(doorEnterSound != null ? doorEnterSound.length : 0f);
                // UI EchoNumを削除する
                CanvasManager.instance.RemoveUIEchonum();

                // 動いているEnemyをStopする。
                if(enemyManagerBase) enemyManagerBase.GameOver();

                if(doorAnimator != null) doorAnimator.Play("doorshutter_open");
                MainGameScene.instance.PlaySe(doorEnterSound);
                lastColliderObject = collision.gameObject;
            }
        }

        SetCurrentPlayerAction(collision.gameObject.GetComponent<PlayerActionZone>());

        // if(collision.gameObject.tag == "Goal"){
        //     // MoveGoalPoint();
        //     playerState = PlayerState.Clear;
        //     return;
        // }

        // if(collision.gameObject.tag == "WallColliderInMoving"){
        //     if(!isOnWallColliderInMoving){
        //         isOnWallColliderInMoving=true;
        //         Vector3 vec = this.transform.position;
        //         this.transform.position = new Vector3(Mathf.Floor(vec.x)+0.5f, Mathf.Floor(vec.y+0.1f)+0.5f, vec.z);
        //         IgnoreInput();
        //         StartCoroutine(DelayCoroutine(1.3f, () => {
        //             ResumeInput();
        //             isOnWallColliderInMoving=false;
        //         }));
        //     }
        // }

        if(collision.gameObject.tag == "MobileWalls"){
            audioSource.clip = pushWallSound;
        }
    }

    private void FixedInputVec(){
        float fixedInputValue = 0.01f;
        if(currentInputVec.x == 0 && currentInputVec.y > 0){         //上
            transform.position += new Vector3(0, -fixedInputValue);
        }
        else if(currentInputVec.x == 0 && currentInputVec.y < 0){    //下
            transform.position += new Vector3(0, fixedInputValue);
        }
        else if(currentInputVec.x < 0 && currentInputVec.y == 0){     //左
            transform.position += new Vector3(-fixedInputValue, 0);
        }
        else if(currentInputVec.x > 0 && currentInputVec.y == 0){     //右
            transform.position += new Vector3(fixedInputValue, 0);
        }
        else if(currentInputVec.x > 0 && currentInputVec.y > 0){     //右上
            transform.position += new Vector3(fixedInputValue, fixedInputValue);
        }
        else if(currentInputVec.x > 0 && currentInputVec.y < 0){     //右下
            transform.position += new Vector3(fixedInputValue, -fixedInputValue);
        }
        else if(currentInputVec.x < 0 && currentInputVec.y > 0){     //左上
            transform.position += new Vector3(-fixedInputValue, fixedInputValue);
        }
        else if(currentInputVec.x < 0 && currentInputVec.y < 0){     //左下
            transform.position += new Vector3(-fixedInputValue, -fixedInputValue);
        }
        else{
            //do noting
        }
    }

    // private void OnCollisionStay2D(Collision2D collision) {
    //     // Debug.Log("PlayerController: OnCollisionStay2D -> MovingWalls");
    //     // FixedInputVec();
    //     if(collision.gameObject.tag == "WallColliderInMoving"){
    //         isOnWallColliderInMoving = true;
    //     }
    //     // if(collision.gameObject.tag == "HiddenEnemies"){
    //     //     Debug.Log("HiddenEnemies HiddenEnemies HiddenEnemies");
    //     //     MainGameScene.instance.ShakeCamera();
    //     // }
    // }

    private void OnCollisionExit2D(Collision2D collision) {
        // if(collision.gameObject.tag == "WallColliderInMoving"){
        //     isOnWallColliderInMoving = false;
        // }
        // if(!useFootstepSound) return;
        if(collision.gameObject.tag == "MobileWalls"){
            audioSource.clip = footstepSound;
            // if(useFootstepSound) footstepSound = pushWallSound;
            audioSource.clip = null;

        }

        ClearCurrentPlayerAction(collision.gameObject.GetComponent<PlayerActionZone>());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        SetCurrentPlayerAction(collision.gameObject.GetComponent<PlayerActionZone>());
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        ClearCurrentPlayerAction(collision.gameObject.GetComponent<PlayerActionZone>());
    }

    private void SetAlphaUiImage(GameObject self, float alpha )
    {
        var color = self.GetComponent<Image>().color;
        color.a = alpha;
        self.GetComponent<Image>().color = color;
    }

    public delegate void audioPoling();
    private IEnumerator AudioChecking (audioPoling callback) {
        while(true) {
            yield return new WaitForFixedUpdate();
            if (!audioSource.isPlaying) {
                callback();
                break;
            }
        }
    }

    public Vector2 GetInputVec(){
        return player.inputVec;
    }

    public bool CanReceiveActionInput(){
        return !isActionInputLocked && playerState == PlayerState.Alive;
    }

    public bool TryCurrentAction(){
        if(!CanReceiveActionInput() || currentPlayerAction == null){
            return false;
        }

        if(!currentPlayerAction.CanExecute(this)){
            return false;
        }

        IPlayerAction actionToExecute = currentPlayerAction;
        currentPlayerAction = null;
        actionToExecute.HideActionIcon();
        actionToExecute.Execute(this);
        return true;
    }

    public FloorLevel GetCurrentFloor(){
        return currentFloor;
    }

    public void MoveByLadder(float moveDuration, float climbYOffset, float descendYOffset){
        if(floorMoveCoroutine != null){
            return;
        }

        floorMoveCoroutine = StartCoroutine(MoveByLadderCoroutine(moveDuration, climbYOffset, descendYOffset));
    }

    public void Dead(SpriteRenderer sr=null){
        /* 死んだときにぶつかった見えないオブジェクトを出現させる */
        /* Bug1: Playerが近づく場合は足音が再生されており、それを止めてから死ぬ音を再生するためラグが生じていた。 */
        /* Bug1 Fix: AudioChecking()が始まる前にplayer.Dead()内で強制的に再生中の音を停止する */
        if(sr!=null) GameUtils.SetAlpha(sr, 1f);
        rb.isKinematic = true;  //敵に押されて死んだ時に移動しないようにするため

        // spriteRenderer.sortingOrder = 2;
        MainGameScene.instance.StopBGM();
        player.Dead();
        // this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().EndGame();
        // Debug.Log("AudioCheckingAudioCheckingAudioChecking");
        // StartCoroutine(AudioChecking( ()=>{
        //     playerState = PlayerState.Dead;
        //     // Debug.Log("EndPunchEndPunchEndPunch");
        //     // MainGameScene.instance.ChengeMaingGameState(2);
        // } ));
        playerState = PlayerState.Dead;
        return;
    }

    public void Electrocution(SpriteRenderer sr=null){
        /* 死んだときにぶつかった見えないオブジェクトを出現させる */
        if(sr!=null) GameUtils.SetAlpha(sr, 1f);
        rb.isKinematic = true;  //敵に押されて死んだ時に移動しないようにするため

        // spriteRenderer.sortingOrder = 2;
        MainGameScene.instance.StopBGM();
        player.ChangeDeathSound(Enemy2Manager.instance.electrocutionSound);
        player.Dead();
        this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().EndGame();
        // StartCoroutine(AudioChecking( ()=>{
        //     playerState = PlayerState.Dead;
        //     // MainGameScene.instance.ChengeMaingGameState(2);
        // } ));
        playerState = PlayerState.Dead;
        return;
    }

    public void InitPlayer(){
        rb.linearVelocity = Vector2.zero;
        player.inputVec = Vector2.zero;
        joystick.Init();
        playerAnim.SetBool("isMoving", false);
    }

    public void PausePlayer(){
        player.isPause = true;
        InitPlayer();
    }

    public void UnPausePlayer(){
        InitPlayer();
        player.isPause = false;
    }

    public void IgnoreInput(){
        player.IgnoreInput();
        // this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().IgnoreClick();
    }

    public void ResumeInput(){
        InitPlayer();
        player.Alive();
        // this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().ResumeClick();
    }

    private void SetCurrentPlayerAction(IPlayerAction playerAction){
        if(playerAction == null){
            return;
        }

        if(currentPlayerAction == playerAction){
            currentPlayerAction.ShowActionIcon();
            return;
        }

        currentPlayerAction?.HideActionIcon();
        currentPlayerAction = playerAction;
        currentPlayerAction.ShowActionIcon();
    }

    private void ClearCurrentPlayerAction(IPlayerAction playerAction){
        if(playerAction == null){
            return;
        }

        playerAction.HideActionIcon();
        if(currentPlayerAction == playerAction){
            currentPlayerAction = null;
        }
    }

    private bool IsEnemyCollisionOnCurrentFloor(GameObject enemyObject){
        Enemy1Controller enemy1Controller = enemyObject.GetComponent<Enemy1Controller>();
        if(enemy1Controller != null){
            return enemy1Controller.GetFixedFloor() == currentFloor;
        }

        return true;
    }

    private IEnumerator MoveByLadderCoroutine(float moveDuration, float climbYOffset, float descendYOffset){
        isActionInputLocked = true;
        IgnoreInput();

        Vector3 currentPosition = transform.position;
        Vector3 basePosition = currentPosition + new Vector3(0f, -0.2f, 0f);
        Vector3 centerPosition = GameUtils.GetCentralCoordinate(basePosition);
        Vector3 startPosition = currentPosition;
        float yOffset = currentFloor == FloorLevel.First ? climbYOffset : -descendYOffset;
        FloorLevel nextFloor = currentFloor == FloorLevel.First ? FloorLevel.Second : FloorLevel.First;
        Vector3 targetPosition = new Vector3(centerPosition.x, centerPosition.y + yOffset, currentPosition.z);
        float elapsed = 0f;
        bool previousRbSimulated = false;

        if(rb != null){
            rb.linearVelocity = Vector2.zero;
            previousRbSimulated = rb.simulated;
            rb.simulated = false;
        }

        while(elapsed < moveDuration){
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / moveDuration);
            float smoothedProgress = Mathf.SmoothStep(0f, 1f, progress);
            Vector3 nextPosition = Vector3.Lerp(startPosition, targetPosition, smoothedProgress);

            transform.position = nextPosition;

            yield return null;
        }

        transform.position = targetPosition;
        if(rb != null){
            rb.simulated = previousRbSimulated;
            rb.linearVelocity = Vector2.zero;
        }

        ResumeInput();
        currentFloor = nextFloor;
        isActionInputLocked = false;
        floorMoveCoroutine = null;
    }

    public void SetEchoInfinity(){
        this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().isInfinity=true;
    }

    // public float GetEchoRadius(){
    //     return gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().GetColliderRadius();
    // }

    // public void SetIsIgnoreXInput(bool isignore){
    //     if(isignore) player.inputVec.x=0f;
    //     isIgnoreXInput=isignore;
    // }

    // public void PausePlayer(){
    //     rb.velocity = Vector2.zero;
    //     playerAnim.SetBool("isMoving", false);
    // }

    // private void ChangeFloor(int nextFloornum){
    //     switch (floorNum)
    //     {
    //         case 0:
    //             objectsTop.GetComponent<TilemapRenderer>().sortingOrder = 0;
    //             SetCurrentFloor(nextFloornum);
    //             floorNum = 1;
    //             break;
    //         case 1:
    //         case 2:
    //             collision.transform.GetComponent<Player>().SetZPos(8f);
    //             break;
    //     }
    // }

    public bool CheckPlayerPositionInTarget(Vector3 targetPos){
        if((transform.position.x >= targetPos.x - 0.5f) && (transform.position.x <= targetPos.x + 0.5f)){
            if((transform.position.y >= targetPos.y - 0.5f) && (transform.position.y <= targetPos.y + 0.5f)){
                return true;
            }
        }
        return false;
    }
    // public void SetCollider(bool is2F){
    //     if(is2F){
    //         // On 2F
    //         collider1F.offset = new Vector2(collider1F.offset.x, 0.01f);
    //         collider1F.enabled = false;
    //         collider2F.enabled = true;

    //     }
    //     else{
    //         // On 1F
    //         collider1F.enabled = true;
    //         isUpdateCollider = true;

    //         collider2F.enabled = false;

    //     }
    // }

    // private void FixedUpdateCollider(){
    //     if(isUpdateCollider){
    //         collider1F.offset = new Vector2(collider1F.offset.x, collider1F.offset.y+updateCollDelta);
    //         if(collider1F.offset.y >= maxColliderOffset){
    //             collider1F.offset = new Vector2(collider1F.offset.x, maxColliderOffset);
    //             isUpdateCollider=false;
    //         }
    //     }
    // }
  
    private IEnumerator DelayCoroutine(float seconds, UnityAction callback)
    {
        yield return new WaitForSeconds(seconds);
        callback?.Invoke();
    }

    /* EnterDoor */
    private void EnterDoor(float minimumWaitSeconds = 0f){
        player.EnterDoor(minimumWaitSeconds);
        // this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().EndGame();
    }

    /* Debug用の関数 */
    public void DebugMoveON(){
        isOnMouseDrag = !isOnMouseDrag;
        MainGameScene.instance.DebugCameraChaseSwitch();
        if(isOnMouseDrag) {
            Time.timeScale = 0;
            this.transform.GetChild(1).gameObject.SetActive(false); //Light2D Stage
            // this.transform.GetChild(3).gameObject.SetActive(true); //DebugGlobalLight
            foreach (Transform child in transform)
            {
                // if (child.gameObject.name == "Light 2D Stage"){
                //     child.gameObject.SetActive(false);
                // }
                if(child.gameObject.name == "DebugGlobalLight"){
                    child.gameObject.SetActive(true);
                }
                else if(child.gameObject.name == "DebugCollider"){
                    child.gameObject.SetActive(true);
                }
                else{
                    // do nothing
                }
            }
        }
        else {
            // this.transform.GetChild(3).gameObject.SetActive(false);
            this.transform.GetChild(1).gameObject.SetActive(true);
            foreach (Transform child in transform)
            {
                // if (child.gameObject.name == "Light2D Stage"){
                //     child.gameObject.SetActive(true);
                // }
                if(child.gameObject.name == "DebugGlobalLight"){
                    child.gameObject.SetActive(false);
                }
                else if(child.gameObject.name == "DebugCollider"){
                    child.gameObject.SetActive(false);
                }
                else{
                    // do nothing
                }
            }
            Time.timeScale = 1;
        }
    }

    /* Player Component */
    public void ChangePlayerAudioClip(AudioClip clip){
        // From EnemyManager2.cs
        player.ChangeAudioComponentClip(clip);
    }
    /* Player Component End */
    
#if ENABLE_DEBUG_PANEL
    void OnMouseDrag()
    {
        if(isOnMouseDrag){

            //マウスの座標を取得してスクリーン座標を更新
            Vector3 thisPosition = Input.mousePosition;
            // Debug.Log(thisPosition);
            //スクリーン座標→ワールド座標
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(thisPosition);
            // Debug.Log(worldPosition);
            worldPosition.z = 0f;

            this.transform.position = worldPosition;

            if(thisPosition.x < dragMinX || thisPosition.y < dragMinY || thisPosition.x > dragMaxX || thisPosition.y > dragMaxY){
                MainGameScene.instance.CameraChasePlayer(this.transform.position);
            }
        }
    }
    private void OnMouseUp() {
        if(isOnMouseDrag){
            Debug.Log("OnMouseUp");
            MainGameScene.instance.SetCameraOnPlayer(this.transform.position);
        }
    }

    public void SetIsOnMouseDrag(bool flag){
        // LightがPlayerの子オブジェクト以外の場合に使用する
        // 例) Stage7-C: MainCammera(縦スクロール)
        isOnMouseDrag = flag;
    }
#endif

}
