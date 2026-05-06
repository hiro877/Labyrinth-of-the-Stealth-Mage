using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Hiro877.Utils;
// using Unity.Entities.UniversalDelegates;

public class PlayerControllerCP : MonoBehaviour
{
    public enum OnEventObjectsState
    {
        None,
        EventObjects,
        SaveLoad,
        Dairy,
    }
    // static public PlayerController instance;
    private Player player;
    /* For Debug */
    [SerializeField] private bool DEBUG = false;
    private bool isOnMouseDrag = false;
#if ENABLE_DEBUG_PANEL
    private float dragMinX;
    private float dragMinY;
    private float dragMaxX;
    private float dragMaxY;
#endif

    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;
    public Animator playerAnim;
    public FixedJoystick joystick;  //インスペクターからプレファブの『Fixed Joystick』を追加。
    [SerializeField] private Rigidbody2D rb;
    AudioSource audioSource;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip footstepSound;
    private Player.AnimState animState = Player.AnimState.Front;

    /* Hint */
    [SerializeField] Image speechBubbleImage;
    private bool isOnEventObjects = false;
    private OnEventObjectsState onEventObjectsState=OnEventObjectsState.None;
    private string eventObjectName;
    private GameObject lastCollideObject = null;
    // public string objectName { get; private set; }

    /* External Moving */
    private bool isExternalMoving = false;
    private bool isMovingBackWord = false;
    private Vector3 externalMoveDirect;
    private float externalMoveSpeed = 0.5f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();


        if(!DEBUG) transform.position = PlayerSceneData.position;
// #if TRIAL_VERSION
//         transform.position = new Vector3(-4.5f, -5.9f, 0);
// #endif
        // if(PlayerSceneData.isInSenario){
        //     player = new Player(new PlayerInputComponent(joystick), playerAnim, audioSource,
        //                         walkSpeed, runSpeed, deathSound, footstepSound, animState, PlayerSceneData.isInSenario);
        //     // InitBeforeScenario();
        // }
        // else{
        //     player = new Player(new PlayerInputComponent(joystick), playerAnim, audioSource,
        //                         walkSpeed, runSpeed, deathSound, footstepSound, animState, false);
        // }
        player = new Player(new PlayerInputComponent(joystick), playerAnim, audioSource,
                                walkSpeed, runSpeed, deathSound, footstepSound, animState, PlayerSceneData.isInSenario);


#if ENABLE_DEBUG_PANEL
        dragMinX = Screen.width*0.2f;
        dragMaxX = Screen.width*0.8f;
        dragMinY = Screen.height*0.2f;
        dragMaxY = Screen.height*0.8f;
#endif
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        switch (collision.gameObject.tag)
        {
            case "DoorShutter":
                if(collision.gameObject != lastCollideObject){
                    EnterDoor();
                    player.animatorTemp = collision.gameObject.GetComponent<Animator>();
                    player.animatorTemp.Play("doorshutter_open");
                    CheckPointManager.instance.PlaySe(0);
                    player.futuerInputVec = GameUtils.ConvertDirectStateToVec3(collision.gameObject.GetComponent<DoorShutter>().enterDirection);
                    lastCollideObject = collision.gameObject;
                }
                break;
            default:
                break;
        }
    }



    private void OnTriggerEnter2D(Collider2D collider) {
        switch (collider.gameObject.tag)
        {
            case "EventObjects":
                eventObjectName = collider.gameObject.name;
                // Check Difficulty State
                if(CheckPointManager.instance.GetDifficultyState() != CheckPointManager.DifficultyStateId.Story) return;
                // isOnEventObjects = true;
                if(PlayerSceneData.difficultyValue == 0){
                    // 難易度が"ストーリー"の時のみHint有り。
                    onEventObjectsState=OnEventObjectsState.EventObjects;
                    speechBubbleImage.enabled = true;
                }
                break;
            case "SaveLoad":
                // isOnEventObjects = true;
                onEventObjectsState=OnEventObjectsState.SaveLoad;
                speechBubbleImage.enabled = true;
                // objectName = collision.gameObject.name;
                string name = collider.gameObject.name;
                PlayerSceneData.savePointText = name;
                PlayerSceneData.levelText = "Level" + name[name.Length - 1];
                break;
            case "Diary":
                eventObjectName = collider.gameObject.name;
                onEventObjectsState=OnEventObjectsState.Dairy;
                speechBubbleImage.enabled = true;
                break;
            default:
                break;
        }
    }

    private void OnTriggerExit2D(Collider2D collider) {
        switch (collider.gameObject.tag)
        {
            case "DoorShutter":
                return;
            case "EventObjects":
                // onEventObjectsState=OnEventObjectsState.None;
                // speechBubbleImage.enabled = false;
                break;
            case "SaveLoad":
                // onEventObjectsState=OnEventObjectsState.None;
                // speechBubbleImage.enabled = false;
                break;
            case "Diary":
                // onEventObjectsState=OnEventObjectsState.None;
                // speechBubbleImage.enabled = false;
                break;
            default:
                return;
        }
        onEventObjectsState=OnEventObjectsState.None;
        speechBubbleImage.enabled = false;
    }

    void Update(){
        //  Debug.Log("Update");
        if(isExternalMoving) return;
        player.Update();
    }

    private void FixedUpdate() {
        // Debug.Log("FixedUpdate");
        if(isExternalMoving){
            rb.linearVelocity = externalMoveDirect * externalMoveSpeed;
            ExternalMovingAnim();
            return;
        }
        player.FixedUpdate(player, rb);
        animState = player.animState;
    }

    public Vector2 GetInputVec(){
        return player.inputVec;
    }

    private void InitBeforeScenario(){
        // From CheckPointManager.cs
        InitPlayer();
        // player.isPause = true;
        // gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().IgnoreClick();
        // CheckPointManager.instance.JumpScenario("Opening1");
    }

    public void InitPlayer(){
        rb.linearVelocity = Vector2.zero;
        player.inputVec = Vector2.zero;
        joystick.Init();
        playerAnim.SetBool("isMoving", false);
    }

    public bool GetIsOnEventObjects(){
        return isOnEventObjects; 
    }
    public OnEventObjectsState GetOnEventObjectsState(){
        return onEventObjectsState; 
    }
    public string GetEventObjectName(){
        return eventObjectName;
    }

    public Vector3 GetPosition(){
        return this.transform.position;
    }

    public void IgnoreInput(){
        player.IgnoreInput();
        player.isPause = true;
        this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().IgnoreClick();
    }

    public void Alive(){
        // From OnCompleteSenario() in CheckPointManager.cs
        // From LoadMap() in CheckPointManager.cs
        player.Alive();
        player.isPause = false;
        this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().ResumeClick();
    }

    public void SetEnabledSpeechBubble(bool isEnabled){
        speechBubbleImage.enabled = isEnabled;
    }

    public void SetHintFunction(bool isEnabled){
        speechBubbleImage.enabled = isEnabled;
        isOnEventObjects = isEnabled;
    }
    public void PauseInput(){
        // - PlayGoalSound() in CheckPointManager.cs
        player.isPause=true;
        this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().IgnoreClick();
    }
    public void ResumeInput(){
        player.isPause=false;
        this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().ResumeClick();
    }
    /* EnterDoor */
    private void EnterDoor(){
        player.EnterDoor();
        this.gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().IgnoreClick();
    }
    // public void WaitingLoadScene(){
    //     IgnoreInput();
    //     // this.gameObject.GetComponent<SpriteRenderer>().sortingOrder = -1;
    // }

    // Move Room //
    public void MoveRoom(Vector3 movePos){
        this.transform.position = movePos;
        CheckPointManager.instance.SetCameraOnPlayer(movePos);
    }
    /* EnterDoor End */

    /* EventScenario */
    public void DoEchoChamber(){
        gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().DoEchoChamber();
    }
    public void ConsecutiveDoEchoChamber(float startTime, float repeatTIme){
        gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().ConsecutiveDoEchoChamber(startTime, repeatTIme);
    }
    public void CancelInvokeEchoChamber(){
        gameObject.transform.GetChild(0).GetComponent<EchoChamberController>().CancelInvokeEchoChamber();
    }
    // public void ChangeEventMovingState(bool isBool){
    //     isExternalMoving = isBool;
    // }
    public void MovePlayerExternal(Vector3 moveDirect, float moveSpeed, bool isBackward){
        isExternalMoving = true;
        // player.isExternalMoving = true;
        externalMoveDirect = moveDirect;
        externalMoveSpeed = moveSpeed;
        isMovingBackWord = isBackward;
        // player.animState = AnimatorUtils.VectorToAnimState(animDirect);
    }

    public void StopExternalMoving(){
        isExternalMoving = false;
        rb.linearVelocity = Vector2.zero;
        // playerAnim.SetFloat("X", 0);
        // playerAnim.SetFloat("Y", 0);
    }

    private void ExternalMovingAnim(){
        // Debug.Log(player.inputVec);
        Vector3 moveDirect = externalMoveDirect;
        if(isMovingBackWord){
            moveDirect = -moveDirect;
        }
        if(moveDirect.x > 0f){
            // Debug.Log("Right");
            playerAnim.SetFloat("X", 1f);
            playerAnim.SetFloat("Y", 0);
            // player.animState = Player.AnimState.Right;
            return;
        }
        if(moveDirect.x < 0f){
            // Debug.Log("Left");
            playerAnim.SetFloat("X", -1f);
            playerAnim.SetFloat("Y", 0);
            // player.animState = Player.AnimState.Left;
            return;
        }
        if(moveDirect.y > 0f){
            // Debug.Log("Back");
            playerAnim.SetFloat("X", 0);
            playerAnim.SetFloat("Y", 1f);
            // player.animState = Player.AnimState.Back;
            return;
        }
        if(moveDirect.y < 0f){
            // Debug.Log("Front");
            playerAnim.SetFloat("X", 0);
            playerAnim.SetFloat("Y", -1f);
            // player.animState = Player.AnimState.Front;
            return;
        }
        // Debug.Log("Stop");
        playerAnim.SetFloat("X", 0);
        playerAnim.SetFloat("Y", 0);
        // player.animState = Player.AnimState.Wait;
    }


    /* EventScenario End */


    public void DebugMoveON(){
        isOnMouseDrag = !isOnMouseDrag;
        CheckPointManager.instance.DebugCameraChaseSwitch();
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

    public GenericAnimState GetPlayerAnimState(){
        // For TimelineController.cs
        return AnimatorUtils.VectorToGenericAnimState(new Vector2(playerAnim.GetFloat("X"), playerAnim.GetFloat("Y")));
    }
    public void SetAnimation(GenericAnimState animState){
        // Calling from TimelineController.cs
        switch (animState)
        {
            case GenericAnimState.Front:
                playerAnim.SetFloat("X", 0);
                playerAnim.SetFloat("Y", -1f);
                break;
            case GenericAnimState.Back:
                playerAnim.SetFloat("X", 0);
                playerAnim.SetFloat("Y", 1f);
                break;
            case GenericAnimState.Right:
                playerAnim.SetFloat("X", 1f);
                playerAnim.SetFloat("Y", 0);
                break;
            case GenericAnimState.Left:
                playerAnim.SetFloat("X", -1f);
                playerAnim.SetFloat("Y", 0);
                break;
            default:
                // default state is BACK;
                playerAnim.SetFloat("X", 0);
                playerAnim.SetFloat("Y", 1f);
                break;
        }
    }

    public void SetPlayerPosition(Vector3 position){
        this.transform.position = position;
    }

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
                CheckPointManager.instance.CameraChasePlayer(this.transform.position);
            }
        }
    }
    private void OnMouseUp() {
        if(isOnMouseDrag){
            Debug.Log("OnMouseUp");
            CheckPointManager.instance.SetCameraOnPlayer(this.transform.position);
        }
    }

    public void SetIsOnMouseDrag(bool flag){
        // LightがPlayerの子オブジェクト以外の場合に使用する
        // 例) Stage7-C: MainCammera(縦スクロール)
        isOnMouseDrag = flag;
    }
#endif
}
