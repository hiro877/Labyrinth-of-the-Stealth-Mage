using IceMilkTea.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using Hiro877.Utils;

/*
PositionAfterGoalDistribution
Sta:  X     Y
1-A: -2.5　-2.9
2-A:  2.5　-3.9

*/

public class MainGameScene : MonoBehaviour
{
// #if UNITY_EDITOR
//     [SerializeField] private bool DEBUG=false;
// #endif

    static public MainGameScene instance;
    [SerializeField] private CameraController mainCameraController;
    [SerializeField] private List<int> clearedSceneIndex = null;
    [SerializeField] private Vector3 positionAfterGoal;
    [SerializeField] private Vector3 positionAfterGoalDistribution;
    [SerializeField] private Vector3 positionAfterGoalTrial; // Trial A
    // [SerializeField] private byte directionAfterGoal;
    //　DiedCanvas
    [SerializeField] private GameObject diedCanvas;
    [SerializeField] private GameObject deadPanel;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private ParticleSystem fogParticle;
    [SerializeField] private List<ParticleSystem> fogParticles;

    private enum StateEventId
    {
        Play,
        Retry,
        Exit,
        Finish,
    }

    private ImtStateMachine<MainGameScene> stateMachine;
    [SerializeField] private PlayerController playerController;
    // private AudioComponent audioComponent;
    [SerializeField] private AudioClip deathStateSound;
    private bool isPlaying = true;
    public bool isPlayerDieOrGoal = false;
    static private Vector3 playerPosition;
    private Vector3 playerColOffset = new Vector3(0f,  0.2f, 0f);  // 0.25f * 0.8 

    private void Awake()
    {
        if (instance == null){
            instance = this;
            // DontDestroyOnLoad(gameObject);
        }else{
            Destroy(gameObject);
            return;
        }
        // ステートマシンの遷移テーブルを構築（コンテキストのインスタンスはもちろん自分自身）
        stateMachine = new ImtStateMachine<MainGameScene>(this);
        stateMachine.AddTransition<StandbyState, PlayingState>((int)StateEventId.Play);
        stateMachine.AddTransition<PlayingState, GameOverState>((int)StateEventId.Exit);
        stateMachine.AddTransition<PlayingState, GameClearState>((int)StateEventId.Finish);
        // stateMachine.AddTransition<PlayingState, GameClearState>((int)StateEventId.AllBlockBloken);

        // 起動状態はReset
        stateMachine.SetStartState<PlayingState>();
        // audioComponent = new AudioComponent(GetComponent<AudioSource>());
        playerPosition=playerController.transform.position;

#if DISTRIBUTION_VERSION
        positionAfterGoal = positionAfterGoalDistribution;
#endif
#if TRIAL_VERSION
        positionAfterGoal = positionAfterGoalTrial;
#endif
    }

    // public static MainGameScene GetInstance()
    // {
    //     if (null == instance)
    //     {
    //         instance = FindObjectOfType<MainGameScene>();
    //     }
    //     return instance;
    // }

    void Start()
    {
        stateMachine.Update();
    }

    // Update is called once per frame
    // void Update()
    // {
    //     stateMachine.Update();
    // }

    private void FixedUpdate() {
        stateMachine.Update();  //moved 08/11
        playerPosition = playerController.transform.position;
    }

    private class StandbyState : ImtStateMachine<MainGameScene>.State
    {

    }

    private class PlayingState : ImtStateMachine<MainGameScene>.State
    {
        protected override void Update(){
            if(Context.playerController.playerState == PlayerController.PlayerState.Dead){
                Context.stateMachine.SendEvent((int)StateEventId.Exit);
                return;
            }
            if(Context.playerController.playerState == PlayerController.PlayerState.Clear){
                Context.stateMachine.SendEvent((int)StateEventId.Finish);
                return;
            }
        }

        protected override void Exit(){
            Context.isPlaying = false;
        }
    }

    private class GameClearState : ImtStateMachine<MainGameScene>.State
    {
        protected override void Enter()
        {
            // Debug.Log("GameClear!!!");
            Context.MoveGoalPoint();
        }
    }

    private class GameOverState : ImtStateMachine<MainGameScene>.State
    {
        protected override void Enter()
        {
            // Debug.Log("GameOver...");
            Context.GameOver();
            StateMachine.SendEvent((int)StateEventId.Finish);
        }
    }

    private void GameOver(){
        StartCoroutine(BackCheckPoint());
    }

    private IEnumerator BackCheckPoint(){
        /**********/
        // From MainGameScene.GameOver()
        // 1. PlayOneShot: deathStateSound
        // 2. ShakeCamera
        // 3. Show DiedCanvas
        // 4. LoadScene("CheckPoint")
        /**********/
        // audioComponent.PlayOneShot(deathStateSound);
        audioManager.PlaySe(deathStateSound, AudioManager.SePlayMode.Default);
        ShakeCamera(0.1f, 0.3f); // Shake
        diedCanvas.SetActive(true);

        yield return new WaitForSeconds(0.8f);

        int loopcount = 30;
        float waitsecond = 0.05f;
        float offsetScale = 1.0f / loopcount;

        var cachedWait = new WaitForSeconds(waitsecond);  
        float updateAlpha = 0;
        for (int loop = 0; loop < loopcount; loop++)
        {
            // update radius
            updateAlpha += offsetScale;
            SetAlphaUiImage(deadPanel,updateAlpha);
            yield return cachedWait;
        }
        SetAlphaUiImage(deadPanel,1f);
        yield return new WaitForSeconds(0.5f);

        /**********/
        // 1つ前のSceneが
        // CheckPoint: CheckPointへ戻る
        // TitleScene(Select Stage): Select Stage画面へ戻る
        /**********/
        if(PlayerSceneData.isSelectStage){
            PlayerSceneData.name = "TitleScene";
            SceneManager.LoadScene("TitleScene");
        }
        else{
            PlayerSceneData.name = "CheckPoint";
            // SceneManager.LoadScene("CheckPoint");
            SceneManager.LoadScene(ProductProperty.CheckPointScene);
        }

        // PlayerSceneData.name = "CheckPoint";
        // // SceneManager.LoadScene("CheckPoint");
        // SceneManager.LoadScene(ProductProperty.CheckPointScene);
        yield return null;
    }
    private void SetAlphaUiImage(GameObject self, float alpha )
    {
        var color = self.GetComponent<Image>().color;
        color.a = alpha;
        self.GetComponent<Image>().color = color;
    }

    private void MoveGoalPoint(){
        // From MainGameScene.GameClearState.Enter()
        PlayerSceneData.name = "CheckPoint";
        PlayerSceneData.position = positionAfterGoal;
        PlayerSceneData.clearedSceneIndex = clearedSceneIndex;
        // SceneManager.LoadScene("CheckPoint");
        SceneManager.LoadScene(ProductProperty.CheckPointScene);
    }

    public void ExitMazeScene(){
        /**********/
        // Call From Scripts:
        // - ExitMazeObject.cs
        /**********/
        // 1つ前のSceneが
        // CheckPoint: CheckPointへ戻る
        // TitleScene(Select Stage): Select Stage画面へ戻る
        /**********/
        if(PlayerSceneData.isSelectStage){
            PlayerSceneData.name = "TitleScene";
            SceneManager.LoadScene("TitleScene");
        }
        else{
            PlayerSceneData.name = "CheckPoint";
            PlayerSceneData.position = positionAfterGoal;
            PlayerSceneData.clearedSceneIndex = clearedSceneIndex;
            // SceneManager.LoadScene("CheckPoint");
            SceneManager.LoadScene(ProductProperty.CheckPointScene);
        }

    }

    public void ChengeMaingGameState(int id)
    {
        /*
        private enum StateEventId
        {
            Play,   :0
            Retry,  :1
            Exit,   :2
            Finish, :3
        }
        */
        stateMachine.SendEvent(id);
    }

    public void StopCameraScroll(){
        mainCameraController.StopScroll();
    }

    public void SwitchBossSprite(bool isEnable){
        mainCameraController.SwitchBossSprite(isEnable);
    }

    public bool GetIsPlaying(){
        /**********/
        // Call From Scripts:
        // - GameCanvas.cs
        //   -> Open Menu Screen
        // - CrystalBullet.cs
        // - AudioManager.cs
        //   -> PlayBGM()
        /**********/
        return isPlaying;
    }

    /* Player Controller */
    public Vector3 GetPlayerPostion(){
        /**********/
        // Call From Scripts:
        // - Enemy1Controller.cs
        //   -> FindPath
        /**********/
        // return playerController.transform.position;  // comment out in 08/11
        return playerPosition;
    }

    public Vector3 GetPlayerColCenter(){
        /**********/
        // Call From Scripts:
        // - Puddle.cs
        /**********/
        return playerPosition + playerColOffset;
    }

    // public void InitPlayer(){
    //     playerController.InitPlayer();
    // }

    public void PlayerIsDead(){
        /**********/
        // Call From Scripts:
        // - MovingWallControllerV3.cs
        // - Enemy3Animation.cs
        // - Enemy4Animation.cs
        // - Enemy4Controller.cs
        // - CrystalBullet.cs
        // - EnemyBossController.cs
        /**********/
        // MainGameScene.instance.StopBGM();
        // Debug.Log("PlayerIsDead()");
        playerController.Dead();
    }

    public void PlayerIsElectrocution(List<bool> isElectrifiedList){
        /**********/
        // Call From Scripts:
        // - Puddle.cs
        /**********/
        Enemy2Manager.instance.electrocutionSprite.enabled =true;
        Enemy2Manager.instance.GameOverWithElectrocution(isElectrifiedList);
        playerController.Electrocution();
    }

    public void PausePlayer(){
        /**********/
        // Call From Scripts:
        // - CanvasManager.cs
        //   -> GameToSetting
        /**********/
        playerController.PausePlayer();
    }

    public void UnPausePlayer(){
        /**********/
        // Call From Scripts:
        // - CanvasManager.cs
        //   -> SettingToGame
        /**********/
        playerController.UnPausePlayer();
    }

    public void SetEchoInfinity(){
        /**********/
        // Call From Scripts:
        // - CanvasManager.cs
        //   -> SettingToGame
        /**********/
        playerController.SetEchoInfinity();
    }

    // public float GetEchoRadius(){
    //     /**********/
    //     // Call From Scripts:
    //     // - Enemy4Light.cs
    //     //   -> FixedUpdate
    //     /**********/
    //     return playerController.GetEchoRadius();
    // }

    public void WaitingLoadScene(){
        /**********/
        // Call From Scripts:
        // - ExitMazeObject.cs
        //   -> OnCollisionEnter2D: Player
        /**********/
        // StopBGM();
        // PlayBGM(AudioManager.BgmStateId.Default);   //敵に見つかったままゴールした時にBGMを戻す
        isPlaying = false;
        playerController.IgnoreInput();
        playerController.GetComponent<SpriteRenderer>().enabled = false;
    }

    // public void SetIsIgnoreXInput(bool isignore){
    //     playerController.SetIsIgnoreXInput(isignore);
    // }
    public bool GetIsOnWallColliderInMoving(){
        /**********/
        // Call From Scripts:
        // - StairTop.cs
        //   -> OnTriggerExit2D
        /**********/
        // Attention: StairTop.cs is not currently used.
        // return playerController.isOnWallColliderInMoving;
        return false;
    }

    // public void FixFloorState(Vector3 targetPos){
    //     // TODO: This function may not be necessary.
    //     if(FloorChangePoint.instance.GetFloorNum() == 1){
    //         if(playerController.CheckPlayerPositionInTarget(targetPos)){
    //             FloorChangePoint.instance.SetFloorStateToStair();
    //         }
    //     }
    // }

    public Vector2 GetPlayerColliderSize(){
        return playerController.GetComponent<CapsuleCollider2D>().size;
    }

    public SpriteRenderer GetPlayerSpriteRenderer(){
        return playerController.GetComponent<SpriteRenderer>();
    }

    public void ChangePlayerAudioClip(AudioClip clip){
        // From Enemy2Manager.cs
        playerController.ChangePlayerAudioClip(clip);
    }

    /* Player Controller End */

    /* AudioManager */
    public AudioClip GetSEAudio(int seClipId){
        /**********/
        // Call From Scripts:
        // - MovingWallControllerV3.cs
        //   -> Start(): audioSource.clip = MainGameScene.instance.GetSEAudio(0);
        /**********/
        return audioManager.GetSEAudio(seClipId);
    }
    public void PlayBGM(AudioManager.BgmStateId bgmStateId){
        /**********/
        // Call From Scripts:
        // - EnemyManager1F.cs   In Stage1 (Default)
        // - Enemy1Controller.cs In Stage1 (EnemyIsActive)
        // - Enemy5Manager.cs    In Stage5 (Default, EnemyIsActive)
        /**********/
        // Debug.Log("PlayBGM()");
        audioManager.PlayBGM(bgmStateId);
    }
    public void StopBGM(){
        /**********/
        // Call From Scripts:
        // - PlayerController.cs   Dead()
        /**********/
        // Debug.Log("StopBGM()");
        audioManager.StopBGM();
        isPlaying = false;
    }
    public void FadeOutAndPlayBGM(AudioManager.BgmStateId bgmStateId, float fadeTime){
        /**********/
        // Call From Scripts:
        // - EnemyManager1F.cs   In Stage1 (Default)
        // - Enemy1Controller.cs In Stage1 (EnemyIsActive)
        // - Enemy5Manager.cs    In Stage5 (Default, EnemyIsActive)
        /**********/
        // Debug.Log("PlayBGM()");
        audioManager.FadeOutAndPlayBGM(bgmStateId, fadeTime);
    }
    public void PlaySe(AudioClip clip, AudioManager.SePlayMode mode=AudioManager.SePlayMode.Default){
        /**********/
        // Call From Scripts:
        // - UguiButtonSeInStage.cs
        //  -> GameCanvas: SettingButton
        //  -> MenuCanvas: CloseButton, ShareButton, RetrayButton
        // - CanvasManager.cs        TakePhoto()
        // - PlayerController.cs     OnCollisionEnter2D(): "DoorShutter"
        /**********/
        audioManager.PlaySe(clip, mode);
    }
    // public void PlaySe(int clipId, AudioManager.SePlayMode mode){
    //     audioManager.PlaySe(clipId, mode);
    // }
    public void PlayClickSe()
    {
        // - GameCanvas.cs
        //   -> Open Menu Screen
        audioManager.PlayClickSe();
    }
    public void PlayCancelSe()
    {
        // - MenuCanvas.cs
        //   -> Close Menu Screen
        audioManager.PlayCancelSe();
    }

    /* MainCamera */
    private void ShakeCamera(float duration, float magnitude){
        /*
            From BackCheckPoint() in this Script.
        */
        // fogParticle.Pause();
        // fogParticle.Stop();
        // if(fogParticle!=null) Destroy(fogParticle.gameObject);
        DestroyFogParticles();
        StartCoroutine(mainCameraController.Shake(duration, magnitude));
    }

    // public CameraController.RenderingStateId GetRenderingState(){
    //     Debug.Log("<color=red>"+mainCameraController.renderingStateId + "</color>");
    //     return mainCameraController.renderingStateId;
    // }

    public void DestroyFogParticles(){
        if(fogParticles==null || fogParticles.Count==0) return;
        foreach (ParticleSystem particle in fogParticles)
        {
            Destroy(particle.gameObject);
        }
    }

    /* For Destribution Build */
    public void SetAfterGoalPos(Vector3 vec){
        positionAfterGoal = vec;
    }

    /* For Debug */
    public void DebugCameraChaseSwitch(){
        mainCameraController.isChasePlayer=!mainCameraController.isChasePlayer;
    }
    public void SetCameraOnPlayer(Vector3 playerPos){
        mainCameraController.SetCameraOnPlayer(playerPos);
    }
    public void CameraChasePlayer(Vector3 playerPos){
        mainCameraController.CameraChasePlayer(playerPos);
    }
#if ENABLE_DEBUG_PANEL
    // [SerializeField] List<SpriteRenderer> visualizations;
    public void SetIsOnMouseDrag(bool flag){
        // LightがPlayerの子オブジェクト以外の場合に使用する
        // 例) Stage7-C: MainCammera(縦スクロール)
        playerController.SetIsOnMouseDrag(flag);
    }
    // private float changAlpha=0f;
    // public void DebugVisualizeSprites(){
    //     if(changAlpha==0){
    //         changAlpha = 1f;
    //     }
    //     else{
    //         changAlpha = 0f;
    //     }
    //     foreach (var spriteRenderer in visualizations)
    //     {
    //         GameUtils.SetAlpha(spriteRenderer, changAlpha);
    //     }
    // }
#endif
}
