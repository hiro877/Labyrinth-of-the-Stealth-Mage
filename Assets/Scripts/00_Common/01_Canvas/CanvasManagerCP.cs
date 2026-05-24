using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
// using NatSuite.Sharing;
using UnityEngine.EventSystems;
using System;
using System.Collections.Generic;
using System.IO;
using Hiro877.Utils;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.InputSystem;
using System.Threading.Tasks;

public class CanvasManagerCP : MonoBehaviour
{
    private enum CanvasStateId
    {
        Game,
        Menu,
        SaveLoad,
        Utage,
        MenuOnUtage,
        Dialog,
        DialogOnUtage,
        DialogOnMenuOnUtage,
        DialogOnSaveLoad,
        DiaryDialog,
    }
    [SerializeField] private GameObject gameCanvas;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private GameObject saveloadCanvas;
    [SerializeField] private GameObject dialogCanvas;
    [SerializeField] private AudioManager audioManager;
    // [SerializeField] private GameCanvasCP gameCanvasScript;
    [SerializeField] private MenuCanvasCP menuCanvasScript;
    [SerializeField] private SaveLoadCanvasCP saveLoadCanvasCP;
    [SerializeField] private Player player;
    [SerializeField] private AudioSource echoAudio;
    // [SerializeField] private Button firstSellectButton;
    private GameObject lastSelected;


    private CanvasStateId canvasStateId;

    // [SerializeField] private GameCanvas gameCanvas;
    // static public CanvasManagerCP instance;
    // private GameObject[] gameCanvasObjects;
    // private GameObject[] settingCanvasObjects;


    /* Dialog */
    [SerializeField] DialogBox dialogBoxPrefab;
    private bool IsDisplayingDialog;
    private CanvasStateId previousCanvasState = CanvasStateId.Game; //For Destroy Dialog

    /* For MenuOnUtage */
    [SerializeField] TMP_Dropdown gameDifficultyDropDown;
    // private bool isOnUtage = false;
    private bool isActiveBGMBeforePose=false;

    /* MultiPlattform Support*/
    [SerializeField] private GameObject shareButton;
    [SerializeField] private TMP_Dropdown resolutionDropDown;

    /* ShareButton */
    [SerializeField] private AudioClip cameraShutter;
    private bool isShareButton = false;

    /* GameCanvas */
#if UNITY_STANDALONE || UNITY_WEBGL
    private GameObject echoChamber;
    private GameObject joystick;
    private GameObject settingButton;
#endif
    [SerializeField] private EchoChamberController echoChamberController;

    /* MenuCanvas */
    // Options
    [SerializeField] private RectTransform rectTransformDifficulty;
    // Diary
    [SerializeField] DialogBox diaryDialogBoxPrefab;
    private int diaryContentNum=4;

#if UNITY_IOS || UNITY_ANDROID
    /* In SmartPohne Function */
    [SerializeField] private TMP_Dropdown difficultyDropdown;
#endif

#if UNITY_STANDALONE || UNITY_WEBGL
    private void Awake() {
        //スタンドアロンプラットフォーム（Mac OS X, Windows, Linux）
        /* Disable EchoChamber and Joystick */
        echoChamber = gameCanvas.transform.GetChild(0).gameObject;
        // echoChamberController = echoChamber.GetComponent<EchoChamberController>();
        joystick = gameCanvas.transform.GetChild(1).gameObject;
        settingButton = gameCanvas.transform.GetChild(2).gameObject;

        Destroy(echoChamber);
        joystick.SetActive(false);

        /* Disable SettingButton */
        Destroy(settingButton);
    }
#endif

    private void Start() {
        gameCanvas.SetActive(true);
        menuCanvas.SetActive(false);
        saveloadCanvas.SetActive(false);
        canvasStateId = CanvasStateId.Game;
        SetRTA();
        SetLocalization();
        

// #if UNITY_STANDALONE
        // スタンドアロンプラットフォーム（Mac OS X, Windows, Linux）
        // /* Disable EchoChamber and Joystick */
        // Destroy(echoChamber);
        // joystick.SetActive(false);

        // /* Disable SettingButton */
        // Destroy(settingButton);
// #endif

    /* Set Option Value */
    resolutionDropDown.value = PlayerSceneData.resolutionValue;
    // gameDifficultyDropDown.GetComponent<DropDownCustom>().SetText();

#if UNITY_IOS || UNITY_ANDROID
        // IOS || Android
        shareButton.GetComponent<Button>().interactable=true;
        Image sharerButtonImg = shareButton.transform.GetChild(0).gameObject.GetComponent<Image>();
        Color c = sharerButtonImg.color;
        sharerButtonImg.color = new Color(c.r, c.g, c.b, 1f);
#endif

    /* Set Dairy Text */
    List<List<string>> dairyTextData = new List<List<string>>();
    // TextAsset csvFile = Resources.Load("Memo/DairyTextData") as TextAsset;//指定したファイルをTextAssetとして読み込み(ファイル名の.csvは不要なことに注意)　最初の行（タイトル部分）も読み込まれるのでそこは使用しない
    // StringReader reader = new StringReader(csvFile.text);//
    // while (reader.Peek() != -1)//最後まで読み込むと-1になる関数
    // {
    //     string line = reader.ReadLine();//一行ずつ読み込み
    //     Debug.Log(line);
    //     dairyTextData.Add(line.Split(','));//,区切りでリストに追加していく
    // }
    dairyTextData = FileUtils.LoadFromResources("Memo/DairyTextData");
    // Debug.Log("33333333333333333");
    // Debug.Log(dairyTextData[4][0]);
    menuCanvasScript.SetDairyText(dairyTextData);

    }

    private void Update() {
        switch (canvasStateId)
        {
            case CanvasStateId.Game:
                // if(IsMouseButtonPressedThisFrame()){
                //     // Debug.Log(Input.GetMouseButtonDown(0));
                //     // firstSellectButton.Select();
                //     return;
                // }
#if UNITY_STANDALONE || UNITY_WEBGL
                // if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown("joystick button 0")){
                //     echoChamberController.OnClickCP();
                // }
                if (IsEchoActionPressedThisFrame()){
                    echoChamberController.OnClickCP();
                }
#endif
                // if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown("joystick button 3")){
                //     CheckPointManager.instance.PlayClickSe();
                //     GameToSetting();
                // }
                if(IsOpenMenuPressedThisFrame()){
                    CheckPointManager.instance.PlayClickSe();
                    GameToSetting();
                }
                break;
            case CanvasStateId.Menu:
                // if(IsMouseButtonPressedThisFrame()){
                //     // Debug.Log(Input.GetMouseButtonDown(0));
                //     // menuCanvasScript.SelectButton();
                //     return;
                // }
                if(IsCancelPressedThisFrame()){
                    if(menuCanvasScript.OnClickClose()){
                        // do nothing
                    }
                    else {
                        CheckPointManager.instance.PlayCancelSe();
                        SettingToGame();
                    }
                }
                break;
            case CanvasStateId.SaveLoad:
                if(IsCancelPressedThisFrame()){
                    CheckPointManager.instance.PlayCancelSe();
                    SaveLoadToGame();
                }
                break;
            case CanvasStateId.Utage:
                break;
            case CanvasStateId.MenuOnUtage:
                // if(IsMouseButtonPressedThisFrame()){
                //     // menuCanvasScript.SelectButton(); //Focus hiro
                //     return;
                // }
                if(IsCancelPressedThisFrame()){
                    if(menuCanvasScript.OnClickClose()){
                        // do nothing
                    }
                    else {
                        CheckPointManager.instance.PlayCancelSe();
                        MenuTogUtage();
                    }
                }
                break;
            case CanvasStateId.DialogOnMenuOnUtage:
                if(IsCancelPressedThisFrame()){
                    CheckPointManager.instance.PlayCancelSe();
                    DestroyDialog();
                }
                break;
            case CanvasStateId.DialogOnUtage:
                if(IsCancelPressedThisFrame()){
                    CheckPointManager.instance.PlayCancelSe();
                    // CheckPointManager.instance.DestroyDialogOnUtage();
                    previousCanvasState = canvasStateId;
                    canvasStateId = CanvasStateId.Utage;
                }
                break;
            case CanvasStateId.Dialog:
                if(IsCancelPressedThisFrame()){
                    CheckPointManager.instance.PlayCancelSe();
                    DestroyDialog();
                }
                break;
            case CanvasStateId.DiaryDialog:
                if(IsCancelPressedThisFrame()){
                    CheckPointManager.instance.PlayCancelSe();
                    DestroyDialog();
                }
                break;
            default:
                break;
        }

        /* Return Focus from off-screen */
        if(IsMouseButtonPressedThisFrame()){
            if(lastSelected!=null) EventSystem.current.SetSelectedGameObject(lastSelected);
            return;
        }

        // Debug.Log(EventSystem.current.currentSelectedGameObject);
        if(EventSystem.current.currentSelectedGameObject == null){
            if(lastSelected!=null){
                if (lastSelected.gameObject.activeSelf && lastSelected.GetComponent<Button>() != null && lastSelected.GetComponent<Button>().interactable)
                {
                    EventSystem.current.SetSelectedGameObject(lastSelected);
                }
            }
        } else {
            lastSelected = EventSystem.current.currentSelectedGameObject;
        }
    }

    private bool IsEchoActionPressedThisFrame()
    {
        bool keyboardPressed = Keyboard.current != null &&
                               Keyboard.current.enterKey.wasPressedThisFrame;

        return keyboardPressed || ControllerProperty.ActionPressedThisFrame();
    }

    private bool IsOpenMenuPressedThisFrame()
    {
        bool keyboardPressed = Keyboard.current != null &&
                               Keyboard.current.spaceKey.wasPressedThisFrame;

        return keyboardPressed || ControllerProperty.OptionPressedThisFrame();
    }

    private bool IsCancelPressedThisFrame()
    {
        bool keyboardPressed = Keyboard.current != null &&
                               Keyboard.current.xKey.wasPressedThisFrame;

        return keyboardPressed || ControllerProperty.CancelPressedThisFrame();
    }

    private bool IsMouseButtonPressedThisFrame()
    {
        if (Mouse.current == null) return false;

        return Mouse.current.leftButton.wasPressedThisFrame ||
               Mouse.current.rightButton.wasPressedThisFrame ||
               Mouse.current.middleButton.wasPressedThisFrame;
    }

    private void OnTapCloseButton(){
        switch (canvasStateId)
        {
            case CanvasStateId.Menu:
                SettingToGame();
                break;
            case CanvasStateId.MenuOnUtage:
                MenuTogUtage();
                break;
            case CanvasStateId.SaveLoad:
                SaveLoadToGame();
                break;
            default:
                break;
        }
    }

    private void GameToSetting() {
        // audioManager.StopAllSoundFadeOut(AudioManager.BGM_STATE.FADE_OUT_WithSlider);
        audioManager.PauseBGMFadeOut(AudioManager.BGM_STATE.FADE_OUT_BGM);
        echoAudio.Stop();


        StartCoroutine(AudioChecking( ()=>{
            Time.timeScale = 0f;
            gameCanvas.SetActive(false);
            menuCanvas.SetActive(true);
            menuCanvasScript.SetFirstSelectButton();

            previousCanvasState = canvasStateId;
            canvasStateId = CanvasStateId.Menu;
        } , "bgm"));
            // Time.timeScale = 0f;
            // gameCanvas.SetActive(false);
            // menuCanvas.SetActive(true);
            // menuCanvasScript.SetFirstSelectButton();

            // previousCanvasState = canvasStateId;
            // canvasStateId = CanvasStateId.Menu;
    }
    private void SettingToGame() {
        // audioManager.UnPauseAllFadeIn(AudioManager.BGM_STATE.FADE_IN_WithSlider);
        audioManager.UnPauseBGMFadeIn(AudioManager.BGM_STATE.FADE_IN_BGM);

        menuCanvasScript.OnClickOption();
        gameCanvas.SetActive(true);
        menuCanvas.SetActive(false);
        Time.timeScale = 1f;
        CheckPointManager.instance.InitPlayer();
        StartCoroutine(DelayCoroutine(0.35f, () =>
        {
            /* Bug Fix */ 
            // Content: コントローラーどCloseボタンをクリックした時にGame画面に移動後エコーが発動する。
            // Reason: アクションボタンでCloseを押下と同時にGame画面のアクションが発動してしまう。
            // Fixed: 遅延の追加
            previousCanvasState = canvasStateId;
            canvasStateId = CanvasStateId.Game; }));
    }

    public void GameToTimelineEvent() {
        // audioManager.PauseBGMFadeOut(AudioManager.BGM_STATE.FADE_OUT_BGM);

        gameCanvas.SetActive(false);

        // previousCanvasState = canvasStateId;
        // canvasStateId = CanvasStateId.Utage;
    }

    public void GameToUtage() {
        // audioManager.StopAllSoundFadeOut(AudioManager.BGM_STATE.FADE_OUT_WithSlider);
        audioManager.PauseBGMFadeOut(AudioManager.BGM_STATE.FADE_OUT_BGM);

        gameCanvas.SetActive(false);

        previousCanvasState = canvasStateId;
        canvasStateId = CanvasStateId.Utage;
    }
    public void UtageToGame() {
        // audioManager.UnPauseAllFadeIn(AudioManager.BGM_STATE.FADE_IN_WithSlider);
        audioManager.UnPauseBGMFadeIn(AudioManager.BGM_STATE.FADE_IN_BGM);

        
        gameCanvas.SetActive(true);
        CheckPointManager.instance.InitPlayer();

        previousCanvasState = canvasStateId;
        canvasStateId = CanvasStateId.Game;
    }
 
    public void MenuToDialog(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction) {
        menuCanvas.SetActive(false);
        ShowDialog(text, leftButtonText, rightButtonText, leftButtonAction, rightButtonAction, closeButtonAction);

        /* ShowDialog内でcanvasStateIdを変更 */
        // canvasStateId = CanvasStateId.Dialog;
        // previousCanvasState = CanvasStateId.Menu;
        /************************************/
    }
    private void DialogToMenu() {
        dialogCanvas.SetActive(false);
        menuCanvas.SetActive(true);
        StartCoroutine(CloseDialogAndSelectNextFrame());
        // menuCanvasScript.SetFirstSelectButton();
        
        // previousCanvasState = canvasStateId;
        // canvasStateId = CanvasStateId.Menu;
    }

    public void DialogToMenuOnUtage() {
        dialogCanvas.SetActive(false);
        menuCanvas.SetActive(true);
        StartCoroutine(CloseDialogAndSelectNextFrame());
        // menuCanvasScript.SetFirstSelectButton();

        // previousCanvasState = canvasStateId;
        // canvasStateId = CanvasStateId.MenuOnUtage;
    }

    public void SaveLoadToDialog(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction) {
        saveloadCanvas.SetActive(false);
        ShowDialog(text, leftButtonText, rightButtonText, leftButtonAction, rightButtonAction, closeButtonAction);

        /* ShowDialog内でcanvasStateIdを変更 */
        // canvasStateId = CanvasStateId.Dialog;
        // previousCanvasState = CanvasStateId.Menu;
        /************************************/
    }
    private void DialogToSaveLoad() {
        dialogCanvas.SetActive(false);
        saveloadCanvas.SetActive(true);
        StartCoroutine(CloseDialogAndSelectNextFrame());
        // saveLoadCanvasCP.SetFirstSelectButton();
        
        // previousCanvasState = canvasStateId;
        // canvasStateId = CanvasStateId.SaveLoad;
    }

    public void DialogToSaveLoad_SavedYes() {
        dialogCanvas.SetActive(false);
        saveloadCanvas.SetActive(true);
        StartCoroutine(CloseDialogAndSelectNextFrame());
    //     saveLoadCanvasCP.SetFirstSelectButton();
        
    //     previousCanvasState = canvasStateId;
    //     canvasStateId = CanvasStateId.SaveLoad;
    }

    public void DiaryToDialog(int contentNum) {
        // Use From Button OnClick //
        menuCanvas.SetActive(false);
        ShowDiaryDialog(contentNum, null);
        previousCanvasState = canvasStateId;
        canvasStateId = CanvasStateId.DiaryDialog;
        diaryContentNum = contentNum;
        /* ShowDialog内でcanvasStateIdを変更 */
        // canvasStateId = CanvasStateId.Dialog;
        // previousCanvasState = CanvasStateId.Menu;
        /************************************/
    }
    private void DialogToDiary() {

        // int contentNumDiff = dialogCanvas.transform.GetChild(0).GetChild(0).GetChild(1).GetChild(0).GetComponent<MyScrollViewDiaryContent>().currentContentNumDiff;
        // menuCanvasScript.SetFirstSelectDiary();

        dialogCanvas.SetActive(false);
        menuCanvas.SetActive(true);
        StartCoroutine(CloseDialogAndSelectNextFrame());
        // menuCanvasScript.SetFirstSelectDiary(diaryContentNum);
        
        // previousCanvasState = canvasStateId;
        // canvasStateId = CanvasStateId.Menu;
    }

    // ダイアログの削除と次のUI選択を次のフレームまで遅延させるコルーチン
    private IEnumerator CloseDialogAndSelectNextFrame()
    {

        // 1フレーム待機
        yield return null;

        // 次のUI要素を選択
        switch (previousCanvasState)
        {
            case CanvasStateId.Menu:
                menuCanvasScript.SetFirstSelectButton();
                previousCanvasState = canvasStateId;
                canvasStateId = CanvasStateId.Menu;
                break;
            case CanvasStateId.MenuOnUtage:
                menuCanvasScript.SetFirstSelectButton();
                previousCanvasState = canvasStateId;
                canvasStateId = CanvasStateId.MenuOnUtage;
                break;
            case CanvasStateId.SaveLoad:
                saveLoadCanvasCP.SetFirstSelectButton();
                previousCanvasState = canvasStateId;
                canvasStateId = CanvasStateId.SaveLoad;
                break;
            case CanvasStateId.DiaryDialog:
                menuCanvasScript.SetFirstSelectDiary(diaryContentNum);
                previousCanvasState = canvasStateId;
                canvasStateId = CanvasStateId.Menu;
                break;
            // case CanvasStateId.Utage:
            //     previousCanvasState = canvasStateId;
            //     canvasStateId = CanvasStateId.Utage;
            //     CheckPointManager.instance.
            //     garaphicManager.SetActive(true);
            //     Open();
            //     break;
            default:
                break;
        }
    }

    public void UtageToMenu(){
        // UI in Scenario
        // AudioSource audioSource_ = CheckPointManager.instance.GetAudioManagerSource("bgm");
        // if(audioSource_.isPlaying){
        //     audioManager.PauseBGMFadeOut(AudioManager.BGM_STATE.FADE_OUT_BGM);
        //     isActiveBGMBeforePose = true;
        // }

        /* Description */
        /* - 難易度を変更できないようにする */      
        menuCanvas.SetActive(true);
        // gameDifficultyDropDown.interactable = false;
        // gameDifficultyDropDown.captionText.alpha = 0.4f;
        menuCanvasScript.SetFirstSelectButton();

        previousCanvasState = canvasStateId;
        canvasStateId = CanvasStateId.MenuOnUtage;
    }

    private void MenuTogUtage() {
        // UI in Scenario
        // if(isActiveBGMBeforePose){
        //     audioManager.UnPauseBGMFadeIn(AudioManager.BGM_STATE.FADE_IN_BGM);
        //     isActiveBGMBeforePose = false;
        // }
        // audioManager.UnPauseAllSound();
        menuCanvas.SetActive(false);
        // CheckPointManager.instance.AdvUguiOpen();


        previousCanvasState = canvasStateId;
        canvasStateId = CanvasStateId.Utage;
    }

    public void GameToSaveLoad() {
        // audioManager.StopAllSoundFadeOut(AudioManager.BGM_STATE.FADE_OUT_WithSlider);
        audioManager.PauseBGMFadeOut(AudioManager.BGM_STATE.FADE_OUT_BGM);
        echoAudio.Stop();

        StartCoroutine(AudioChecking( ()=>{
            Time.timeScale = 0f;
            gameCanvas.SetActive(false);
            saveloadCanvas.SetActive(true);
            saveLoadCanvasCP.SetFirstSelectButton();

            previousCanvasState = canvasStateId;
            canvasStateId = CanvasStateId.SaveLoad;
        } , "bgm"));
    }
    private void SaveLoadToGame() {
        // audioManager.UnPauseAllFadeIn(AudioManager.BGM_STATE.FADE_IN_WithSlider);
        audioManager.UnPauseBGMFadeIn(AudioManager.BGM_STATE.FADE_IN_BGM);
        
        gameCanvas.SetActive(true);
        saveloadCanvas.SetActive(false);
        Time.timeScale = 1f;
        CheckPointManager.instance.InitPlayer();
        StartCoroutine(DelayCoroutine(0.35f, () =>
        {
            /* Bug Fix */ 
            // Content: コントローラーどCloseボタンをクリックした時にGame画面に移動後エコーが発動する。
            // Reason: アクションボタンでCloseを押下と同時にGame画面のアクションが発動してしまう。
            // Fixed: 遅延の追加
            previousCanvasState = canvasStateId;
            canvasStateId = CanvasStateId.Game; }));
    }


    /* Dialog */
    public void ShowDialog(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        dialogCanvas.SetActive(true); // add Hiro877

        if(rightButtonAction == null) rightButtonAction = DestroyDialog;
        if(closeButtonAction == null) closeButtonAction = DestroyDialog;
        // ダイアログ表示中でないとき
        if (!IsDisplayingDialog)
        {
            IsDisplayingDialog = true; // 表示中にする
    
            // ダイアログボックスを作成
            GameObject g = Instantiate(dialogBoxPrefab.gameObject, dialogCanvas.transform);
    
            // テキストとメソッドを設置絵
            g.GetComponent<DialogBox>().SetUp(text, leftButtonText, rightButtonText, leftButtonAction, rightButtonAction, closeButtonAction);
    
            // DisplayMenuOperation.GetInstance().LockPlayer(); // プレイヤー操作をロック
            previousCanvasState = canvasStateId;
            switch (previousCanvasState)
            {
                case CanvasStateId.MenuOnUtage:
                    canvasStateId = CanvasStateId.DialogOnMenuOnUtage;
                    break;
                case CanvasStateId.Utage:
                    canvasStateId = CanvasStateId.DialogOnUtage;
                    break;
                // case CanvasStateId.SaveLoad:
                //     canvasStateId = CanvasStateId.DialogOnSaveLoad;
                //     break;
                default:
                    canvasStateId = CanvasStateId.Dialog;
                    break;
            }
            // Debug.Log(previousCanvasState+", "+ canvasStateId);
            // if(previousCanvasState == CanvasStateId.MenuOnUtage){
            //     canvasStateId = CanvasStateId.DialogOnMenuOnUtage;
            // }
            // else{
            //     // do nothing
            //     canvasStateId = CanvasStateId.Dialog;
            // }
        }
    }


    private void ShowDiaryDialog(int contentNum, UnityEngine.Events.UnityAction closeButtonAction)
    {
        dialogCanvas.SetActive(true); // add Hiro877

        if(closeButtonAction == null) closeButtonAction = DestroyDialog;
        // ダイアログ表示中でないとき
        if (!IsDisplayingDialog)
        {
            IsDisplayingDialog = true; // 表示中にする
    
            // ダイアログボックスを作成
            GameObject g = Instantiate(diaryDialogBoxPrefab.gameObject, dialogCanvas.transform);
    
            // テキストとメソッドを設置絵
            g.GetComponent<DialogBox>().SetUp(contentNum, closeButtonAction);
    
            // DisplayMenuOperation.GetInstance().LockPlayer(); // プレイヤー操作をロック
            previousCanvasState = canvasStateId;
            canvasStateId = CanvasStateId.DiaryDialog;
            // switch (previousCanvasState)
            // {
            //     case CanvasStateId.Menu:
            //         canvasStateId = CanvasStateId.DiaryDialog;
            //         break;
            //     default:
            //         canvasStateId = CanvasStateId.Dialog;
            //         break;
            // }
            // Debug.Log(previousCanvasState+", "+ canvasStateId);
            // if(previousCanvasState == CanvasStateId.MenuOnUtage){
            //     canvasStateId = CanvasStateId.DialogOnMenuOnUtage;
            // }
            // else{
            //     // do nothing
            //     canvasStateId = CanvasStateId.Dialog;
            // }
        }
    }

    public void DestroyDialog()
    {
        // StartCoroutine(CloseAndSelectNextFrame());
        // ダイアログボックスを検索
        GameObject[] dialogs = GameObject.FindGameObjectsWithTag("Dialog");
    
        // すべて削除
        foreach(GameObject dialog in dialogs)
        {
            Destroy(dialog);
        }
    
        // 表示中でなくする
        IsDisplayingDialog = false;
    
        // プレイヤー操作を解放
        // DisplayMenuOperation.GetInstance().ReleasePlayer();
        Debug.Log("DestroyDialog(): "+previousCanvasState);
        switch (previousCanvasState)
        {
            case CanvasStateId.Menu:
                DialogToMenu();
                break;
            case CanvasStateId.MenuOnUtage:
                DialogToMenuOnUtage();
                break;
            case CanvasStateId.SaveLoad:
                DialogToSaveLoad();
                break;
            case CanvasStateId.DiaryDialog:
                DialogToDiary();
                break;
            // case CanvasStateId.Utage:
            //     previousCanvasState = canvasStateId;
            //     canvasStateId = CanvasStateId.Utage;
            //     CheckPointManager.instance.
            //     garaphicManager.SetActive(true);
            //     Open();
            //     break;
            default:
                break;
        }
    }

    // ダイアログの削除と次のUI選択を次のフレームまで遅延させるコルーチン
    // private IEnumerator CloseAndSelectNextFrame()
    // {
    //     // ダイアログボックスを検索
    //     GameObject[] dialogs = GameObject.FindGameObjectsWithTag("Dialog");
    
    //     // すべて削除
    //     foreach(GameObject dialog in dialogs)
    //     {
    //         Destroy(dialog);
    //     }
    
    //     // 表示中でなくする
    //     IsDisplayingDialog = false;

    //     // 1フレーム待機
    //     yield return null;

    //     Debug.Log("DestroyDialog(): "+previousCanvasState);
    //     switch (previousCanvasState)
    //     {
    //         case CanvasStateId.Menu:
    //             DialogToMenu();
    //             break;
    //         case CanvasStateId.MenuOnUtage:
    //             DialogToMenuOnUtage();
    //             break;
    //         case CanvasStateId.SaveLoad:
    //             DialogToSaveLoad();
    //             break;
    //         case CanvasStateId.DiaryDialog:
    //             DialogToDiary();
    //             break;
    //         // case CanvasStateId.Utage:
    //         //     previousCanvasState = canvasStateId;
    //         //     canvasStateId = CanvasStateId.Utage;
    //         //     CheckPointManager.instance.
    //         //     garaphicManager.SetActive(true);
    //         //     Open();
    //         //     break;
    //         default:
    //             break;
    //     }
    // }


    /* Dialog End*/

    public void SetDairyText(){
        /* Set Dairy Text */
        List<List<string>> dairyTextData = new List<List<string>>();
        dairyTextData = FileUtils.LoadFromResources("Memo/DairyTextData");
        menuCanvasScript.SetDairyText(dairyTextData);
    }

    /* UguiDropdownSe */
    public bool IsOnMenuStage(){
        if(canvasStateId == CanvasStateId.Menu || canvasStateId == CanvasStateId.MenuOnUtage) return true;
        return false;
    }

    /* RTA */
    private void SetRTA(){
        if (!PlayerSceneData.isRTA) return;
        Transform childRealTimeAtackTran = gameCanvas.transform.Find("RealTimeAtack");
        if (childRealTimeAtackTran != null) {
            childRealTimeAtackTran.gameObject.SetActive(true);
        }
        // RealTimeTimer realTimeTimer = gameCanvas.transform.GetChild(7).GetComponent<RealTimeTimer>();
        // realTimeTimer.transform.gameObject.SetActive(true);
    }

    /* Localization */
    private void SetLocalization(){
        LocalizeUtils.ChangeLocalization(PlayerSceneData.languageValue);
        // 難易度
        DropDownCustom dropDownCustom = gameDifficultyDropDown.GetComponent<DropDownCustom>();
        if(dropDownCustom != null) dropDownCustom.SetLanguage();
    }
    // private void ChangeLocalization(){
    //     string key = "ja";
    //     switch (PlayerSceneData.languageValue)
    //     {
    //         case 0:
    //             break;
    //         case 1:
    //             key = "en";
    //             break;
    //         case 2:
    //             // key = "zh-Hans";
    //             break;
    //         default:
    //             break;
    //     }
    //     var _ = ChangeSelectedLocale(key);
    // }
    // private async Task ChangeSelectedLocale(string locale)
    // {
    //     LocalizationSettings.SelectedLocale = Locale.CreateLocale(locale);
    //     await LocalizationSettings.InitializationOperation.Task;
    // }


    // public void TakePhoto()
    // {
    //     if(!isShareButton){
    //         isShareButton = true;
    //         // SetActive(false) Objects
    //         menuCanvas.SetActive(false);

    //         // Capture a screenshot
    //         // audioSource.PlayOneShot(cameraShutter);
    //         // CheckPointManager.instance.PlaySe(cameraShutter, AudioManager.SePlayMode.Default);
    //         audioManager.PlaySe(cameraShutter, AudioManager.SePlayMode.Default);
    //         StartCoroutine(AudioChecking( ()=>{
    //             var screenshot = ScreenCapture.CaptureScreenshotAsTexture();

    //             // Create a share payload
    //             var payload = new SharePayload();
    //             // Add the image
    //             payload.AddImage(screenshot);
    //             // Add text
    //             // payload.AddText("NatShare機能お試し中!! #Unity #インディーゲーム制作 https://www.hiro877.com/");
    //             // Share!
    //             payload.Commit();

    //             // SetActive(true) Objects
    //             // foreach (var menuObject in menuCanvasObjects)
    //             // {
    //             //     menuObject.SetActive(true);
    //             // }
    //             menuCanvas.SetActive(true);
    //             isShareButton = false;
    //         } , "audioManager"));
    //     }
    // }

    public delegate void audioPoling();
    private IEnumerator AudioChecking (audioPoling callback, string audioSource) {
        while(true) {
            // Debug.Log("11111");
            // yield return new WaitForSeconds(0.1f);
            // Debug.Log("22222");
            // if (!CheckPointManager.instance.GetAudioManagerSource(audioSource).isPlaying) {
            if (!CheckPointManager.instance.GetAudioManagerSource(audioSource).isPlaying){
                callback();
                break;
            }
            yield return null;
        }
    }

    // 一定フレーム後に処理を呼び出すコルーチン
    private IEnumerator DelayCoroutine(float delaySeconds, Action action)
    {
        yield return new WaitForSecondsRealtime(delaySeconds);
        action?.Invoke();
    }
}
