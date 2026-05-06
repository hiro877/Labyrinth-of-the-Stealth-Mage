using IceMilkTea.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using Hiro877.Utils;
using Hiro877.SaveLoad;
public class CheckPointManager : MonoBehaviour
{
    public enum DifficultyStateId{
        Story,
        Normal,
        Challenge,
    }
    static public CheckPointManager instance;
    [SerializeField] public bool isDebug=false;
    [SerializeField] private CameraController mainCameraController;
    // [SerializeField] private AudioClip deathStateSound;
    [SerializeField] private PlayerControllerCP playerController;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] AudioSource bgmAudioSource;
    [SerializeField] AudioSource seAudioSource;
    // [SerializeField] public SampleAdvEngineController sampleAdvEngineController;
    [SerializeField] private CanvasManagerCP canvasManagerCP;
    [SerializeField] private Sprite clearedStageBoardBackground;
    [SerializeField] private Transform ClearHintsTran;
    [SerializeField] private List<SpriteRenderer> clearedStageSpriteRendererList;
    /* Utage */
    // [SerializeField] private Utage.AdvUguiManager advUguiManager;
    private string hintName;
    public event System.Action completeHandler;
    private AudioManager.SePlayMode sePlayMode = AudioManager.SePlayMode.Default;
    private DifficultyStateId difficultyStateId = DifficultyStateId.Story;

	/* Loading Screen */
	private AsyncOperation async;   //　非同期動作で使用するAsyncOperation
    private string loadSceneName = null;
	[SerializeField] private GameObject loadUI;  //　シーンロード中に表示するUI画面
	// [SerializeField] private Slider slider;     //　読み込み率を表示するスライダー

    // /* SE */
    // [SerializeField] private AudioClip clickClip;     //クリック時のSE
    // [SerializeField] private AudioClip cancelClip;   //ハイライト時のSE

    // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    // static void Init()
    // {
        // TitleManagerでLoad時にPlayerSceneの値を設定することでDataが反映される
    // }

    /* Map Room */
    [SerializeField] private RoomId currentRoomId = RoomId.Lv0;
    private RoomId lastRoomId = RoomId.Lv0;
    [SerializeField] private SpriteRenderer[] mapCoverSpriteRenderers;

    private void Awake()
    {
        if (instance == null)
        {

            instance = this;
            if(Time.timeScale == 0f) Time.timeScale = 1f;;
            // CheckClearedSceneList();
            completeHandler += OnCompleteSenario;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {

            Destroy(gameObject);
            return;
        }

    }

    void Start()
    {
        /*
            Clear後はClearのSE終了後にBGMを流す。
            その他は直ぐに再生。
        */
        // if(PlayerSceneData.clearedSceneIndex == null) {
        //     Debug.Log("Start: PlayBGM");
        //     if(!PlayerSceneData.isInSenario){
        //         PlayBGM(AudioManager.BgmStateId.Default);
        //     }            
        // }
        CheckClearedSceneList();
        // StartCoroutine(mainCameraController.Shake(15.1f, 0.3f));
    }
#if UNITY_EDITOR
    private void OnDestroy() {
        Debug.Log("CheckPointMager.cs: OnDestroy()");
    }
#endif

    public void MoveGameScene(string sceneName, Vector3 initPos){
        PlayerSceneData.name = sceneName;
        PlayerSceneData.position = initPos;
        PlayerSceneData.bgmVolume = bgmAudioSource.volume;
        PlayerSceneData.seVolume = seAudioSource.volume;
        Debug.Log("MoveGameScene()");
        if(PlayerSceneData.bgmVolume < 0.01f) PlayerSceneData.bgmVolume = 0;
        if(PlayerSceneData.seVolume < 0.01f) PlayerSceneData.seVolume = 0;

        LoadScene(sceneName);

        // /* Save Config Data */
        // // binarySaveLoad.IsSimpleEncryption = false;
        // AudioManager.ConfigData configData = new AudioManager.ConfigData(){
        //     resolutionValue = PlayerSceneData.resolutionValue,
        //     bgmVolume = PlayerSceneData.bgmVolume,
        //     seVolume = PlayerSceneData.seVolume,
        // };
        // binarySaveLoad.Save("configData", configData);

        // /* Loading Screen */
        // loadSceneName = sceneName;
        // loadUI.SetActive(true);     //　ロード画面UIをアクティブにする
        // async = SceneManager.LoadSceneAsync(loadSceneName);
        // // StartCoroutine("LoadScene");
        // // SceneManager.LoadScene(sceneName);
    }

    public void MoveMapRoom(RoomId nextRoomId, Animator doorShutterAnimator){
        Debug.Log("MoveMapRoom()");
        // PlayerSceneData.name = sceneName;
        // PlayerSceneData.position = initPos;
        // PlayerSceneData.bgmVolume = bgmAudioSource.volume;
        // PlayerSceneData.seVolume = seAudioSource.volume;
        
        // if(PlayerSceneData.bgmVolume < 0.01f) PlayerSceneData.bgmVolume = 0;
        // if(PlayerSceneData.seVolume < 0.01f) PlayerSceneData.seVolume = 0;

        LoadMap(nextRoomId, doorShutterAnimator);
    }

    public void InitPlayer(){
        playerController.InitPlayer();
    }

    public bool GetIsOnEventObjects(){
        return playerController.GetIsOnEventObjects();
    }

    public void MovePlayer(Vector3 moveDirect, float moveSpeed, bool isBackward){
        // Vector3 current = playerController.GetPosition();
        // transform.position = Vector3.MoveTowards(current, current+direction, maxDistanceDelta);
        playerController.MovePlayerExternal(moveDirect, moveSpeed, isBackward);

    }

    public void StopExternalMoving(){
        playerController.StopExternalMoving();
    }

    // public PlayerControllerCP.OnEventObjectsState GetOnEventObjectsState(){
    //     return playerController.GetOnEventObjectsState(); 
    // }
    public bool TryEventAction(){
        switch (playerController.GetOnEventObjectsState())
        {
            case PlayerControllerCP.OnEventObjectsState.None:
                break;
            case PlayerControllerCP.OnEventObjectsState.EventObjects:
                // JumpHint();
                return true;
            case PlayerControllerCP.OnEventObjectsState.SaveLoad:
                canvasManagerCP.GameToSaveLoad();
                return true;
            case PlayerControllerCP.OnEventObjectsState.Dairy:
                ReleaseDiary();
                return true;
            default:
                break;
        }
        return false;
    }
    // private string GetHintName(){
    //     return playerController.GetHintName();
    // }

    // public void JumpScenario(string scenario){
    //     Debug.Log("JumpScenario()");
    //     sampleAdvEngineController.JumpScenario(scenario);
    // }
    // public void ResumeScenario(){
    //     // From TimelineManager.cs
    //     Debug.Log("ResumeScenario() From TimelineManager");
    //     sampleAdvEngineController.ResumeScenario();
    // }
    // public void JumpScenario(string scenario, System.Action onComplete){
    //     // From TimelineManager.cs
    //     Debug.Log("JumpScenario() From TimelineManager, "+scenario);
    //     playerController.IgnoreInput();
    //     canvasManagerCP.GameToUtage();
    //     sampleAdvEngineController.JumpScenario(scenario, onComplete);
    // }

    // public void JumpHint(){
    //     Debug.Log("JumpHint()");
    //     playerController.IgnoreInput();
    //     canvasManagerCP.GameToUtage();
    //     sampleAdvEngineController.JumpScenario(playerController.GetEventObjectName(), completeHandler);
    // }

    public void OnCompleteSenario(){
        // From TimelineManager.cs
        Debug.Log("OnCompleteSenario From CheckPointManager.cs");
        canvasManagerCP.UtageToGame();
        playerController.Alive();
    }

    public void OnCompleteSenarioInTimeline(){
        Debug.Log("OnCompleteSenarioInTimeline From CheckPointManager.cs");
        CameraChaseSwitch(true);
        canvasManagerCP.UtageToGame();
        playerController.Alive();
    }

    public void GameToTimelineEvent(){
        // From TimelineManager.cs
        Debug.Log("GameToTimelineEvent()");
        // playerController.IgnoreInput();
        CameraChaseSwitch(false);
        StopBGM();
        
#if UNITY_IOS || UNITY_ANDROID
        canvasManagerCP.GameToUtage();
#endif
    }

    // public bool IsEndOrPauseScenario(){
    //     return sampleAdvEngineController.IsEndOrPauseScenario();
    // }

    private void ReleaseDiary(){
        // Debug.Log("ReleaseDiary");
        // Debug.Log(int.Parse(playerController.GetEventObjectName()));
        // Debug.Log(PlayerSceneData.isCollectedDairy);
        int diaryNum = int.Parse(playerController.GetEventObjectName());
        if(!PlayerSceneData.isCollectedDairy[diaryNum]){
            PlayerSceneData.isCollectedDairy[diaryNum]=true;
            canvasManagerCP.SetDairyText();
        }
    }

    /* Dialog */
    public void ShowDialog(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        canvasManagerCP.ShowDialog(text, leftButtonText, rightButtonText, leftButtonAction, rightButtonAction, closeButtonAction);
    }

    public void MenuToDialog(string text, string leftButtonText, string rightButtonText){
        // From MenuCanvasCP
        canvasManagerCP.MenuToDialog(text, leftButtonText, rightButtonText, ReturnTitle, null, null);
        // ShowDialog(text, leftButtonText, rightButtonText, QuitGame, null);
    }
    public void SaveLoadToDialog(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction=null){
        // From SaveLoadCanvasCP
        if(leftButtonAction == null) canvasManagerCP.SaveLoadToDialog(text, leftButtonText, rightButtonText, ReturnTitle, null, null);
        else canvasManagerCP.SaveLoadToDialog(text, leftButtonText, rightButtonText, leftButtonAction, null, null);
        // ShowDialog(text, leftButtonText, rightButtonText, QuitGame, null);
    }

    // public void DiaryToDialog(int contentNum) {
    //     canvasManagerCP.DiaryToDialog(contentNum);
    //     /* ShowDialog内でcanvasStateIdを変更 */
    //     // canvasStateId = CanvasStateId.Dialog;
    //     // previousCanvasState = CanvasStateId.Menu;
    //     /************************************/
    // }

    // Dialog CallBack
    public void ReturnTitle(){
        // #if UNITY_EDITOR
        //     UnityEditor.EditorApplication.isPlaying = false;
        // #else
        //     Application.Quit();
        // #endif
        // loadUI.SetActive(true);     //　ロード画面UIをアクティブにする
        // Time.timeScale = 1f;

        // LoadScene("TitleScene");

        Debug.Log("ReturnTitle()");
        PlayerSceneData.bgmVolume = audioManager.GetBGMSliderValue();
        PlayerSceneData.seVolume = audioManager.GetSESliderValue();
        if(PlayerSceneData.bgmVolume < 0.01f) PlayerSceneData.bgmVolume = 0;
        if(PlayerSceneData.seVolume < 0.01f) PlayerSceneData.seVolume = 0;
        // StartCoroutine(AudioChecking( ()=>{
        //     Time.timeScale = 1f;
        //     LoadScene("TitleScene");
        // } , "audioManager"));

        Time.timeScale = 1f;
        Invoke("LoadTitle", 0.5f);
    }
    private void LoadTitle(){
        LoadScene("TitleScene");
    }
    public void DestroyDialog(){
        canvasManagerCP.DestroyDialog();
    }
    // Dialog CallBack End
    /* Dialog End*/

    public void PlayerIgnoreInput(){
        playerController.IgnoreInput();
    }

    // public void ChangeEventMovingState(bool isExternalMoving){
    //     playerController.ChangeEventMovingState(isExternalMoving);
    // }

    public void CheckClearedSceneList(){
        // Debug.Log("CheckPointManager: CheckClearedSceneList()");
        /*
        ClearしたBoardの色を変更数する
        Defalut:未クリア
        */
        for (int i = 0; i < PlayerSceneData.isClearedSceneList.Count; i++)
        {
            for (int j = 0; j < PlayerSceneData.isClearedSceneList[i].Count; j++)
            {
                if(PlayerSceneData.isClearedSceneList[i][j]){
                    // clearedStageSpriteRendererList[i*3+j].sprite = clearedStageBoardBackground;
                    
                    // if(ClearHintsTran != null){
                    //     // For Temporaly
                    //     Animator clearHintAnimator = ClearHintsTran.GetChild(i*3+j).GetComponent<Animator>();
                    //     clearHintAnimator.Play("clear");
                    // }  
                    Animator clearHintAnimator = ClearHintsTran.GetChild(i*3+j).GetComponent<Animator>();
                    clearHintAnimator.Play("clear");
                }
            }
        }

        /*
        クリアした直後はisClearedSceneListに追加する。
        */
        bool isPlayBGM = false;
        if(PlayerSceneData.clearedSceneIndex == null){
            // Goal Clear以外
            if(!PlayerSceneData.isInSenario){
                PlayBGM(AudioManager.BgmStateId.Default);
            }
            return;
        }

        if(!PlayerSceneData.isClearedSceneList[PlayerSceneData.clearedSceneIndex[0]][PlayerSceneData.clearedSceneIndex[1]]){
            PlayerSceneData.isClearedSceneList[PlayerSceneData.clearedSceneIndex[0]][PlayerSceneData.clearedSceneIndex[1]] = true;

            // clearedStageSpriteRendererList[PlayerSceneData.clearedSceneIndex[0]*3+PlayerSceneData.clearedSceneIndex[1]].sprite = clearedStageBoardBackground;

            // if(ClearHintsTran != null){
            //     // For Temporaly
            //     Animator clearHintAnimator = ClearHintsTran.GetChild(PlayerSceneData.clearedSceneIndex[0]*3+PlayerSceneData.clearedSceneIndex[1]).GetComponent<Animator>();
            //     clearHintAnimator.Play("clear");
            // }
            Animator clearHintAnimator = ClearHintsTran.GetChild(PlayerSceneData.clearedSceneIndex[0]*3+PlayerSceneData.clearedSceneIndex[1]).GetComponent<Animator>();
            clearHintAnimator.Play("clear");
            StartCoroutine(PlayGoalSound());

            PlayerSceneData.clearedSceneIndex = null;
            isPlayBGM = true;
        }
        if(!isPlayBGM) {
            // 同じStatgeをGoal Clearした時
            if(!PlayerSceneData.isInSenario){
                PlayBGM(AudioManager.BgmStateId.Default);
            }
        }
    }

    // public void CheckClearedSceneList(){
        /* Using CheckClearedSceneList */
    //     // Debug.Log("CheckPointManager: CheckClearedSceneList()");
    //     /*
    //     ClearしたBoardの色を変更数する
    //     Defalut:未クリア
    //     */
    //     for (int i = 0; i < PlayerSceneData.isClearedSceneList.Count; i++)
    //     {
    //         for (int j = 0; j < PlayerSceneData.isClearedSceneList[i].Count; j++)
    //         {
    //             if(PlayerSceneData.isClearedSceneList[i][j]){
    //                 clearedStageSpriteRendererList[i*3+j].sprite = clearedStageBoardBackground;
    //             }
    //         }
    //     }

    //     /*
    //     クリアした直後はisClearedSceneListに追加する。
    //     */
    //     if(PlayerSceneData.clearedSceneIndex == null) return;
    //     if(!PlayerSceneData.isClearedSceneList[PlayerSceneData.clearedSceneIndex[0]][PlayerSceneData.clearedSceneIndex[1]]){
    //         PlayerSceneData.isClearedSceneList[PlayerSceneData.clearedSceneIndex[0]][PlayerSceneData.clearedSceneIndex[1]] = true;

    //         clearedStageSpriteRendererList[PlayerSceneData.clearedSceneIndex[0]*3+PlayerSceneData.clearedSceneIndex[1]].sprite = clearedStageBoardBackground;
    //         // PlayGoalSound();
    //         StartCoroutine(PlayGoalSound());

    //         PlayerSceneData.clearedSceneIndex = null;
    //     }
    // }
    
    /* From AdvUguiManager of Utage */
    public void UtageToMenu(){
        canvasManagerCP.UtageToMenu();
    }

    /* AdvUguiManager Start */
    // public void AdvUguiOpen(){
    //     advUguiManager.OnTapCloseInSetting();
    // }
    // public void DestroyDialogOnUtage(){
    //     advUguiManager.NotSkipScenario();
    // }
    // /* AdvUguiManager End */

    // public void SetUtageAudio(float bgmVolume, float seVolume){
    //     Debug.Log("SetUtageAudio(): "+bgmVolume+", "+seVolume);
    //     sampleAdvEngineController.BgmVolume = bgmVolume;
    //     sampleAdvEngineController.SeVolume = seVolume;
    // }

    /* From UguiButtonSe */
    public void SetSePlayMode(AudioManager.SePlayMode mode){
        sePlayMode = mode;
    }

    /* SoundManager From Utage */
    public bool CheckPlaySe(AudioManager.SePlayMode mode){
        if(sePlayMode == AudioManager.SePlayMode.PointerClick && mode == AudioManager.SePlayMode.PointerSelect){
            sePlayMode = mode;
            // Debug.Log("CheckPlaySe: "+sePlayMode + ", " + mode+", false");
            return false;
        }
        sePlayMode = mode;
        // Debug.Log("CheckPlaySe: "+sePlayMode + ", " + mode+", true");
        return true;
    }
    // public AudioManager.SePlayMode GetSePlayMode(){
    //     return sePlayMode;
    // }
    public void PlayClickSe(){
        // advUguiManager.PlaySe(audioManager.GetClickClip());
    }
    public void PlayCancelSe(){
        // advUguiManager.PlaySe(audioManager.GetCancelClip());
    }
    public void PlaySe(AudioClip clip, AudioManager.SePlayMode mode=AudioManager.SePlayMode.Default){
        /**********/
        // Call From Scripts:
        // - ButtonSeCheckPoint.cs
        //  -> Dialog: Return TItle
        /**********/
        audioManager.PlaySe(clip, mode);
    }
    /* UguiDropdownSe */
    public bool IsOnMenuStage(){
        return canvasManagerCP.IsOnMenuStage();
    }
    /* Menu -> Option -> Difficulty */
    public void OnDiffivultyState(int stateId){
        // Debug.Log("OnDiffivultyState: "+stateId);
        switch (stateId)
        {
            case 0:
            // State: Story
                difficultyStateId = DifficultyStateId.Story;
                PlayerSceneData.isChallengeMode = false;
                // if(playerController.GetIsOnEventObjects()){playerController.SetEnabledSpeechBubble(true);}
                playerController.SetHintFunction(true);
                break;
            case 1:
            // State: Normal
                difficultyStateId = DifficultyStateId.Normal;
                PlayerSceneData.isChallengeMode = false;
                playerController.SetHintFunction(false);
                break;
            case 2:
            // State: Challenge
                difficultyStateId = DifficultyStateId.Challenge;
                PlayerSceneData.isChallengeMode = true;
                playerController.SetHintFunction(false);
                break;
            default:
                break;
        }
    }
    public DifficultyStateId GetDifficultyState(){
        return difficultyStateId;
    } 

    /* Loading Method */
	// IEnumerator LoadScene() {
    //     Debug.Log("LoadScene(): 2");
    //     // binarySaveLoad.IsSimpleEncryption = false;
    //     AudioManager.ConfigData configData = new AudioManager.ConfigData(){
    //         resolutionValue = PlayerSceneData.resolutionValue,
    //         bgmVolume = PlayerSceneData.bgmVolume,
    //         seVolume = PlayerSceneData.seVolume,
    //     };
    //     binarySaveLoad.Save("configData", configData);

	// 	// シーンの読み込みをする
	// 	async = SceneManager.LoadSceneAsync(loadSceneName);

	// 	//　読み込みが終わるまで進捗状況をスライダーの値に反映させる
	// 	while(!async.isDone) {
	// 		// var progressVal = Mathf.Clamp01(async.progress / 0.9f);
	// 		// slider.value = progressVal;
	// 		yield return null;
	// 	}
	// }

    /* AudioManager */
    public void PlayBGM(AudioManager.BgmStateId bgmStateId){
        /**********/
        // Call From Scripts:
        // - TimelineManager.cs
        /**********/
        audioManager.PlayBGM(bgmStateId);
    }
    public void StopBGM(){
        /**********/
        // Call From Scripts:
        // - TimelineManager.cs   StartNomel()
        // - TimelineManager.cs   PlayBGMClipList()
        /**********/
        Debug.Log("StopBGM()");
        audioManager.StopBGM();
    }
    public void StopBGMInstantly(){
        /**********/
        // Call From Scripts:
        // - EventEnemy.cs   OnCollisionEnter2D()
        /**********/
        Debug.Log("StopBGM()");
        audioManager.StopBGMInstantly();
    }
    public void PauseBGMFadeOut(){
        /*
            From StopBGMFromTimeline() in TimelineManager.cs
        */
        audioManager.PauseBGMFadeOut(AudioManager.BGM_STATE.FADE_OUT_BGM);
    }

   public void FadeOutWithAction(float fadeOutTime, System.Action completionAction = null)
    {
        /*
            From StopBGMFromTimeline() in TimelineManager.cs
        */
        audioManager.FadeOutWithAction(fadeOutTime, completionAction);
    }

    public void PlaySe(int clipId, AudioManager.SePlayMode mode=AudioManager.SePlayMode.Default){
        /**********/
        // Call From Scripts:
        // - PlayerControllerCP OnCollisionEnter2D(DoorShutter)
        /**********/
        audioManager.PlaySe(clipId, mode);
    }
    // public void PlaySe(AudioClip clip, AudioManager.SePlayMode mode){
    //     audioManager.PlaySe(clip, mode);
    // }
    private IEnumerator  PlayGoalSound(){
        /*
        // ゴールしてステージを出て0.5秒後、「ゴール後の効果音」が鳴る。この間プレイヤーは動けない。
        From CheckClearedSceneList()
        */

        playerController.PauseInput();
        yield return new WaitForSeconds(0.5f);
        // playerController.ResumeInput();
        audioManager.PlaySe(1, AudioManager.SePlayMode.Default);
        StartCoroutine(AudioChecking( ()=>{
            playerController.ResumeInput();
            PlayBGM(AudioManager.BgmStateId.Default);
        }, "audioManager"));
    }
    public AudioSource GetAudioManagerSource(string audioSourceName, int id=0){
        /**********/
        // Call From Scripts:
        // - AdvUguiSelectionManager OnTap()
        // - CanvasManagerCP
        // - TimelineManager.cs
        /**********/
        return audioManager.GetAudioManagerSource(audioSourceName, id);
    }

    // 効果音の繰り返し再生を開始するためのメソッド
    public void StartPlaySERepeatedly(int clipId, float delaySeconds = 2f, AudioManager.SePlayMode mode=AudioManager.SePlayMode.Default)
    {
        /**********/
        // Call From Scripts:
        // - TimelineManager.cs
        /**********/
        audioManager.StartPlaySERepeatedly(clipId, delaySeconds, mode);
    }

    // 効果音の繰り返し再生を停止するためのメソッド
    public void StopPlaySERepeatedly()
    {
        /**********/
        // Call From Scripts:
        // - TimelineManager.cs
        /**********/
        audioManager.StopPlaySERepeatedly();
    }

    public void PlayBGMClipList(int clipIndex){
        /*
            From Timeline
        */
        audioManager.PlayBGMClipList(clipIndex);
    }

    public delegate void audioPoling();
    private IEnumerator AudioChecking (audioPoling callback, string audiosource) {
        while(true) {
            if (!audioManager.GetAudioManagerSource(audiosource).isPlaying){
                callback();
                break;
            }
            yield return null;
        }
    }
    /* AudioManager End */

    /* Save/Load Function */
    // public void SaveData(){
    //     PlayerSceneData.bgmVolume = bgmAudioSource.volume;
    //     PlayerSceneData.seVolume = seAudioSource.volume;
    // }



    /* Save Load Function*/
    public void Save(int saveNum, string textSaveLoadContent){
        // From SaveLoadCanvasCP.SaveContent()
        PlayerSceneData.position = playerController.GetPosition();

        SaveData savedata = new SaveData()
        {
            position = new float[3]{ PlayerSceneData.position.x, PlayerSceneData.position.y, PlayerSceneData.position.z},
            // position = new float[3]{ 0.1f, 0.2f, 0.3f},
            difficultyValue = PlayerSceneData.difficultyValue,
            isChallengeMode = PlayerSceneData.isChallengeMode,
            clearedSceneIndex = PlayerSceneData.clearedSceneIndex,
            isClearedSceneList = PlayerSceneData.isClearedSceneList,
            isCollectedDairy = PlayerSceneData.isCollectedDairy,
            levelText = PlayerSceneData.levelText,
            savePointText = PlayerSceneData.savePointText,
            isRTA = PlayerSceneData.isRTA,
            rtaTime = PlayerSceneData.rtaTime,
            isStreaming = PlayerSceneData.isStreaming,
            saveLoadContentText = textSaveLoadContent,
        };

        // binarySaveLoad.IsSimpleEncryption = true;
        binarySaveLoad.Save("savedata"+saveNum.ToString(), savedata);

        PlayerSceneData.bgmVolume = bgmAudioSource.volume;
        PlayerSceneData.seVolume = seAudioSource.volume;
        if(PlayerSceneData.bgmVolume < 0.01f) PlayerSceneData.bgmVolume = 0;
        if(PlayerSceneData.seVolume < 0.01f) PlayerSceneData.seVolume = 0;

        // binarySaveLoad.IsSimpleEncryption = false;
        AudioManager.ConfigData configData = new AudioManager.ConfigData(){
            languageValue = PlayerSceneData.languageValue,
            resolutionValue = PlayerSceneData.resolutionValue,
            bgmVolume = PlayerSceneData.bgmVolume,
            seVolume = PlayerSceneData.seVolume,
        };
        binarySaveLoad.Save("configData", configData);

        canvasManagerCP.DialogToSaveLoad_SavedYes();

        // AudioManager.ConfigData loaddata;
        // binarySaveLoad.eResult eresult = binarySaveLoad.Load("configData", out loaddata);
        // if(eresult == binarySaveLoad.eResult.Success){
        //     Debug.Log("Load Success");
        //     loaddata.resolutionValue = PlayerSceneData.resolutionValue;
        //     loaddata.bgmVolume = PlayerSceneData.bgmVolume;
        //     loaddata.seVolume = PlayerSceneData.seVolume;
        //     // loaddata.textSaveLoadContents[saveNum] = textSaveLoadContent;
        //     binarySaveLoad.Save("configData", loaddata);
        // } else {
        //     Debug.Log("Load Fault");
        // }
    }
    public void Load(string strNumber){
        // binarySaveLoad.IsSimpleEncryption = true;
        SaveData loaddata;
        binarySaveLoad.eResult eresult = binarySaveLoad.Load("savedata"+strNumber, out loaddata);

        if(eresult == binarySaveLoad.eResult.Success){
            Debug.Log("Load Success");
            PlayerSceneData.position = new Vector3(loaddata.position[0], loaddata.position[1], loaddata.position[2]);
            PlayerSceneData.difficultyValue = loaddata.difficultyValue;
            PlayerSceneData.isChallengeMode = loaddata.isChallengeMode;
            PlayerSceneData.clearedSceneIndex = loaddata.clearedSceneIndex;
            PlayerSceneData.isClearedSceneList = loaddata.isClearedSceneList;
            PlayerSceneData.isCollectedDairy = loaddata.isCollectedDairy;
            PlayerSceneData.isRTA = loaddata.isRTA;
            PlayerSceneData.rtaTime = loaddata.rtaTime;

            /* Load Scene */
            PlayerSceneData.name = "CheckPoint";
            PlayerSceneData.bgmVolume = bgmAudioSource.volume;
            PlayerSceneData.seVolume = seAudioSource.volume;

            // LoadScene("CheckPoint");
            LoadScene(ProductProperty.CheckPointScene);

            // /* Save Config Data */
            // // binarySaveLoad.IsSimpleEncryption = false;
            // AudioManager.ConfigData configData = new AudioManager.ConfigData(){
            //     resolutionValue = PlayerSceneData.resolutionValue,
            //     bgmVolume = PlayerSceneData.bgmVolume,
            //     seVolume = PlayerSceneData.seVolume,
            // };
            // binarySaveLoad.Save("configData", configData);

            // // Debug.Log(PlayerSceneData.position);
            // // Debug.Log(loaddata.position[0]);
            // /* Loading Screen */
            // loadUI.SetActive(true);     //　ロード画面UIをアクティブにする
            // async = SceneManager.LoadSceneAsync("CheckPoint");
        } else {
            Debug.Log("Load Fault");
        }
    }

    private void LoadScene(string sceneName){
        Debug.Log("LoadScene(): 1");
        PlayerSceneData.name = sceneName;

        /* Save Config Data */
        // binarySaveLoad.IsSimpleEncryption = false;
        AudioManager.ConfigData configData = new AudioManager.ConfigData(){
            languageValue = PlayerSceneData.languageValue,
            resolutionValue = PlayerSceneData.resolutionValue,
            bgmVolume = PlayerSceneData.bgmVolume,
            seVolume = PlayerSceneData.seVolume,
        };
        binarySaveLoad.Save("configData", configData);
        Debug.Log(PlayerSceneData.bgmVolume+", "+PlayerSceneData.seVolume);

        /* Loading Screen */
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする
        // audioManager.StopAllSoundFadeOut(AudioManager.BGM_STATE.FADE_OUT_WithSlider);
        audioManager.FadeOutBGM();
        StartCoroutine(AudioChecking( ()=>{
            async = SceneManager.LoadSceneAsync(sceneName);
        } , "bgm"));

    }

    private void LoadMap(RoomId nextRoomId, Animator doorShutterAnimator){
        Debug.Log("LoadMap(): currentRoomId="+currentRoomId+", nextRoomId="+nextRoomId);
        lastRoomId = currentRoomId;
        currentRoomId = nextRoomId;
        // PlayerSceneData.name = sceneName;

        /* Save Config Data */
        // AudioManager.ConfigData configData = new AudioManager.ConfigData(){
        //     resolutionValue = PlayerSceneData.resolutionValue,
        //     bgmVolume = PlayerSceneData.bgmVolume,
        //     seVolume = PlayerSceneData.seVolume,
        // };
        // binarySaveLoad.Save("configData", configData);
        // Debug.Log(PlayerSceneData.bgmVolume+", "+PlayerSceneData.seVolume);

        /* Loading Screen */
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする
        audioManager.FadeOutBGM();

        ChangeMapCover();
        StartCoroutine(AudioChecking( ()=>{
            doorShutterAnimator.Play("doorshutter_Idle");
            loadUI.SetActive(false);
            playerController.Alive();
            audioManager.FadeInBGM();
            
        } , "bgm"));

    }

    // public string LoadSaveLoadContentText(int saveNum){
    //     binarySaveLoad.IsSimpleEncryption = true;
    //     SaveData loaddata;
    //     binarySaveLoad.eResult eresult = binarySaveLoad.Load("savedata"+saveNum, out loaddata);

    //     if(eresult == binarySaveLoad.eResult.Success){
    //         Debug.Log("Load Success");
    //         return loaddata.saveLoadContentText;
    //     } else {
    //         Debug.Log("Load Fault");
    //     }
    //     return "NO DATA";
    // }

    // public void Load(string sceneName){
    //     PlayerSceneData.name = sceneName;
    //     PlayerSceneData.bgmVolume = bgmAudioSource.volume;
    //     PlayerSceneData.seVolume = seAudioSource.volume;

    //     /* Save Config Data */
    //     AudioManager.ConfigData configData = new AudioManager.ConfigData(){
    //         resolutionValue = PlayerSceneData.resolutionValue,
    //         bgmVolume = PlayerSceneData.bgmVolume,
    //         seVolume = PlayerSceneData.seVolume,
    //     };
    //     binarySaveLoad.Save("configData", configData);

    //     /* Loading Screen */
    //     loadUI.SetActive(true);     //　ロード画面UIをアクティブにする
    //     async = SceneManager.LoadSceneAsync(sceneName);
    //     // StartCoroutine("LoadScene");
    //     // SceneManager.LoadScene(sceneName);
    // }

    public GenericAnimState GetPlayerAnimState(){
        // Calling From TimelineController.cs
        return playerController.GetPlayerAnimState();
    }
    public void SetAnimation(GenericAnimState animState){
        // Calling From TimelineController.cs
        playerController.SetAnimation(animState);
    }
    /* For Camera */
    public void ShakeMainCamera(float duration, float magnitude){
        StartCoroutine(mainCameraController.Shake(duration, magnitude));
    }

    /* For Timeline */
    public void CameraChaseSwitch(bool isFlug){
        Debug.Log("CameraChaseSwitch: "+isFlug);
        mainCameraController.isChasePlayer=isFlug;
    }

    public void DoEchoChamber(){
        playerController.DoEchoChamber();
    }

    public void ConsecutiveDoEchoChamber(float startTime, float repeatTIme){
        playerController.ConsecutiveDoEchoChamber(startTime, repeatTIme);
    }

    public void CancelInvokeEchoChamber(){
        playerController.CancelInvokeEchoChamber();
    }

    public void SetPlayerPosition(Vector3 position){
        playerController.SetPlayerPosition(position);
    }
    public Vector3 GetPlayerPosition(){
        return playerController.GetPosition();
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

    /* For Map Room */
    public void MoveRoom(Vector3 pos){
        playerController.MoveRoom(pos);
    }
    public void MoveRoomFromTimeline(){
        // playerController.SetPlayerPosition(position);
        // lastRoomId = currentRoomId;
        switch (lastRoomId){
            case RoomId.Lv0:
                lastRoomId = currentRoomId;
                currentRoomId = RoomId.Lv1;
                break;
            default:
            break;
 
        }
        // currentRoomId = changedRoomId;
        ChangeMapCoverFromTimeline();
    }
    private void ChangeMapCoverFromTimeline(){
        ChangeMapCoverSpriteRendererFromTimeline(lastRoomId, true);
        ChangeMapCoverSpriteRendererFromTimeline(currentRoomId, false);
    }
    private void ChangeMapCoverSpriteRendererFromTimeline(RoomId roomId, bool isCover){
        switch (roomId)
        {
            case RoomId.Lv0:
                mapCoverSpriteRenderers[0].enabled = isCover;
                mapCoverSpriteRenderers[1].enabled = isCover;
                break;
            case RoomId.Lv1:
                mapCoverSpriteRenderers[2].enabled = isCover;
                break;
            default:
                break;
        }
    }
    private void ChangeMapCover(){
        ChangeMapCoverSpriteRenderer(lastRoomId, true);
        ChangeMapCoverSpriteRenderer(currentRoomId, false);
    }
    private void ChangeMapCoverSpriteRenderer(RoomId roomId, bool isCover){
        Debug.Log("ChangeMapCoverSpriteRenderer: "+roomId+", "+isCover);
        Debug.Log("lastRoomId: "+lastRoomId+", currentRoomId: "+currentRoomId);
        switch (roomId)
        {
            case RoomId.Lv0:
                mapCoverSpriteRenderers[0].enabled = isCover;
                mapCoverSpriteRenderers[1].enabled = isCover;
                break;
            case RoomId.Lv1:
                mapCoverSpriteRenderers[2].enabled = isCover;
                if(!isCover){
                    // Cover Off
                    switch (lastRoomId)
                    {
                        case RoomId.Lv0:
                            playerController.MoveRoom(new Vector3(-51.5f, 3.1f, 0));
                            break;
                        case RoomId.Lv1_1:
                            playerController.MoveRoom(new Vector3(-51.5f, -17.9f, 0));
                            break;
                        case RoomId.Lv1_2:
                            playerController.MoveRoom(new Vector3(-51.5f, -29.9f, 0));
                            break;
                        case RoomId.Lv1_3:
                            playerController.MoveRoom(new Vector3(-48.5f, -32.5f, 0));
                            break;
                        default:
                            break;
                    }
                }
                break;
            case RoomId.Lv1_1:
                mapCoverSpriteRenderers[3].enabled = isCover;
                // if(!isCover) playerController.MoveRoom(new Vector3(-29.5f, -50.9f, 0));
                if(!isCover) playerController.MoveRoom(new Vector3(-55.5f, -17.9f, 0));
                break;
            case RoomId.Lv1_2:
                mapCoverSpriteRenderers[4].enabled = isCover;
                // if(!isCover) playerController.MoveRoom(new Vector3(-55.5f, -17.9f, 0));
                if(!isCover) playerController.MoveRoom(new Vector3(-55.5f, -29.9f, 0));
                break;
            case RoomId.Lv1_3:
                mapCoverSpriteRenderers[5].enabled = isCover;
                // if(!isCover) playerController.MoveRoom(new Vector3(-55.5f, -29.9f, 0));
                if(!isCover) playerController.MoveRoom(new Vector3(-48.5f, -38.9f, 0));
                break;
            case RoomId.Lv2:
                mapCoverSpriteRenderers[6].enabled = isCover;
                if(!isCover){
                    // Cover Off
                    switch (lastRoomId)
                    {
                        case RoomId.Lv1:
                            playerController.MoveRoom(new Vector3(-32.5f, -25.9f, 0));
                            break;
                        case RoomId.Lv2_2:
                            playerController.MoveRoom(new Vector3(-29.5f, -44.5f, 0));
                            break;
                        default:
                            break;
                    }
                }
                break;
            case RoomId.Lv2_1:
                mapCoverSpriteRenderers[7].enabled = isCover;
                break;
            case RoomId.Lv2_2:
                mapCoverSpriteRenderers[8].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(-29.5f, -50.9f, 0));
                break;
            case RoomId.Lv3:
                mapCoverSpriteRenderers[9].enabled = isCover;
                mapCoverSpriteRenderers[9].transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = isCover;
                if(!isCover){
                    switch (lastRoomId)
                    {
                        case RoomId.Lv2:
                            playerController.MoveRoom(new Vector3(-1.5f, -42.9f, 0));
                            break;
                        case RoomId.Lv3_1:
                            playerController.MoveRoom(new Vector3(37.5f, -32.9f, 0));
                            break;
                        case RoomId.Lv3_2:
                            playerController.MoveRoom(new Vector3(34.5f, -44.5f, 0));
                            break;
                        default:
                            break;
                    }
                    }
                break;
            case RoomId.Lv3_1:
                mapCoverSpriteRenderers[10].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(41.5f, -32.9f, 0));
                break;
            case RoomId.Lv3_2:
                mapCoverSpriteRenderers[11].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(34.5f, -50.9f, 0));
                break;
            case RoomId.Lv4:
                mapCoverSpriteRenderers[12].enabled = isCover;
                mapCoverSpriteRenderers[12].transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = isCover;
                mapCoverSpriteRenderers[12].transform.GetChild(1).GetComponent<SpriteRenderer>().enabled = isCover;
                if(!isCover){
                    switch (lastRoomId)
                    {
                        case RoomId.Lv3:
                            playerController.MoveRoom(new Vector3(27.5f, -8.9f, 0));
                            break;
                        case RoomId.Lv4_1:
                            playerController.MoveRoom(new Vector3(33.5f, 23.1f, 0));
                            break;
                        case RoomId.Lv4_2:
                            playerController.MoveRoom(new Vector3(42.5f, -7.9f, 0));
                            break;
                        case RoomId.Lv4_3:
                            playerController.MoveRoom(new Vector3(15.5f, 4.1f, 0));
                            break;
                        default:
                            break;
                    }
                    }
                break;
            case RoomId.Lv4_1:
                mapCoverSpriteRenderers[13].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(29.5f, 23.1f, 0));
                break;
            case RoomId.Lv4_2:
                mapCoverSpriteRenderers[14].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(46.5f, -7.9f, 0));
                break;
            case RoomId.Lv4_3:
                mapCoverSpriteRenderers[15].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(11.5f, 4.1f, 0));
                break;
            case RoomId.Lv5:
                mapCoverSpriteRenderers[16].enabled = isCover;
                mapCoverSpriteRenderers[16].transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = isCover;
                mapCoverSpriteRenderers[16].transform.GetChild(1).GetComponent<SpriteRenderer>().enabled = isCover;
                if(!isCover){
                    switch (lastRoomId)
                    {
                        case RoomId.Lv4:
                            playerController.MoveRoom(new Vector3(46.5f, 23.1f, 0));
                            break;
                        case RoomId.Lv5_1:
                            playerController.MoveRoom(new Vector3(37.5f, -32.9f, 0));
                            break;
                        case RoomId.Lv5_2:
                            playerController.MoveRoom(new Vector3(34.5f, -44.5f, 0));
                            break;
                        case RoomId.Lv5_3:
                            playerController.MoveRoom(new Vector3(34.5f, -44.5f, 0));
                            break;
                        case RoomId.Lv5_4:
                            playerController.MoveRoom(new Vector3(73.5f, 17.1f, 0));
                            break;
                        case RoomId.Lv5_5:
                            playerController.MoveRoom(new Vector3(67.5f, 2.1f, 0));
                            break;
                        default:
                            break;
                    }
                    }
                break;
            case RoomId.Lv5_1:
                mapCoverSpriteRenderers[17].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(41.5f, -32.9f, 0));
                break;
            case RoomId.Lv5_2:
                mapCoverSpriteRenderers[18].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(34.5f, -50.9f, 0));
                break;
            case RoomId.Lv5_3:
                mapCoverSpriteRenderers[19].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(41.5f, -32.9f, 0));
                break;
            case RoomId.Lv5_4:
                mapCoverSpriteRenderers[20].enabled = isCover;
                Debug.Log("Lv5_4: "+isCover);
                if(!isCover) playerController.MoveRoom(new Vector3(77.5f, 17.1f, 0));
                break;
            case RoomId.Lv5_5:
                mapCoverSpriteRenderers[20].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(71.5f, 2.1f, 0));
                break;
            case RoomId.Lv6:
                mapCoverSpriteRenderers[21].enabled = isCover;
                mapCoverSpriteRenderers[21].transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = isCover;
                if(!isCover){
                    switch (lastRoomId)
                    {
                        case RoomId.Lv5:
                            playerController.MoveRoom(new Vector3(60.5f, 40.1f, 0));
                            break;
                        case RoomId.Lv6_1:
                            playerController.MoveRoom(new Vector3(39.5f, 46.1f, 0));
                            break;
                        case RoomId.Lv6_2:
                            playerController.MoveRoom(new Vector3(35.5f, 47.1f, 0));
                            break;
                        case RoomId.Lv6_3:
                            playerController.MoveRoom(new Vector3(36.5f, 58.1f, 0));
                            break;
                        default:
                            break;
                    }
                    }
                break;
            case RoomId.Lv6_1:
                mapCoverSpriteRenderers[22].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(39.5f, 40.1f, 0));
                break;
            case RoomId.Lv6_2:
                mapCoverSpriteRenderers[23].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(32.5f, 47.1f, 0));
                break;
            case RoomId.Lv6_3:
                mapCoverSpriteRenderers[24].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(32.5f, 58.1f, 0));
                break;
            case RoomId.Lv6_Escape:
                mapCoverSpriteRenderers[25].enabled = isCover;
                // mapCoverSpriteRenderers[25].transform.GetChild(0).GetComponent<SpriteRenderer>().enabled = isCover;
                // mapCoverSpriteRenderers[25].transform.GetChild(1).GetComponent<SpriteRenderer>().enabled = isCover;
                // mapCoverSpriteRenderers[25].transform.GetChild(2).GetComponent<SpriteRenderer>().enabled = isCover;
                if(!isCover){
                    switch (lastRoomId)
                    {
                        case RoomId.Lv6:
                            playerController.MoveRoom(new Vector3(39.5f, 67.1f, 0));
                            break;
                        default:
                            break;
                    }
                    }
                break;
            case RoomId.Lv7_A:
                mapCoverSpriteRenderers[26].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(5.5f, 34.1f, 0));
                break;
            case RoomId.Lv7_B:
                mapCoverSpriteRenderers[27].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(1.5f, 24.1f, 0));
                break;
            case RoomId.Lv7_C:
                mapCoverSpriteRenderers[28].enabled = isCover;
                if(!isCover) playerController.MoveRoom(new Vector3(-17.5f, 5.1f, 0));
                break;
            default:
                break;
        }
    }
    public enum RoomId{
        Lv0,
        Lv1,
        Lv1_1,
        Lv1_2,
        Lv1_3,
        Lv2,
        Lv2_1,
        Lv2_2,
        Lv3,
        Lv3_1,
        Lv3_2,
        Lv4,
        Lv4_1,
        Lv4_2,
        Lv4_3,
        Lv5,
        Lv5_1,
        Lv5_2,
        Lv5_3,
        Lv5_4,
        Lv5_5,
        Lv6,
        Lv6_1,
        Lv6_2,
        Lv6_3,
        Lv6_Escape,
        Lv7,
        Lv7_A,
        Lv7_B,
        Lv7_C,
    }


#if ENABLE_DEBUG_PANEL
    public void SetPlayerPosition(Vector3 position, RoomId changedRoomId){
        // From SetPlayerPosition() In MyDebugDropDown.cs
        playerController.SetPlayerPosition(position);
        currentRoomId = changedRoomId;
        ChangeMapCover();
    }
#endif
}
