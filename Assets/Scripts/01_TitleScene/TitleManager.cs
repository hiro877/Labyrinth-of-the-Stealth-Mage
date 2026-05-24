using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Hiro877.SaveLoad;
using Hiro877.Utils;
// using UnityEngine.Localization;
// using UnityEngine.Localization.Tables;
// using UnityEngine.Localization.Settings;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class TitleManager : MonoBehaviour
{
    private enum TitleStateId
    {
        WaitingAnyKey,
        TitleScreen,
        Start,
        Continue,
        Option,
        Credit,
        Dialog,
        SelectStageDialog,
        DirectSelectStage,
    }
    private enum OptionStateId
    {
        KeyHelp,
        Memo,
        MemoOpend,
        Setting,
        None
    }
    static public TitleManager instance;
    [SerializeField] private GameObject txtPressAnyBtn;
    [SerializeField] private GameObject QuitGame;
    [SerializeField] private GameObject btnGroup;
    [SerializeField] private GameObject creditPanel;
	[SerializeField] private GameObject loadUI;  //　シーンロード中に表示するUI画面
    [SerializeField] private TextMeshProUGUI creditTextUGUI;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private GameObject titleCanvas;
    [SerializeField] private GameObject dialogCanvas;
    [SerializeField] private GameObject saveloadCanvas;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private MenuCanvasTitle menuCanvasScript;
    /* Dialog */
    [SerializeField] DialogBox dialogBoxPrefab;
    [SerializeField] DialogBox imageDialogBoxPrefab;
    [SerializeField] DialogBox imageTextDialogBoxPrefab;
    [SerializeField] DialogBox selectStageDialogBoxPrefab;
    [SerializeField] DialogBox streamDialogBoxPrefab;
    [SerializeField] List<Sprite> dailogSprites;
    [SerializeField] private DialogData dialogData; // データを格納
    
    private bool IsDisplayingDialog;
    private TitleStateId lastCanvasState = TitleStateId.WaitingAnyKey; //For Destroy Dialog
    private TitleStateId titleStateId=TitleStateId.WaitingAnyKey;
    private OptionStateId optionStateId=OptionStateId.None;
    // private CanvasStateId canvasStateId;
    private GameObject lastSelected;
    private GameObject lastSelectedOnTitle;
    private string lastPlaySeName="";

	/* Loading Screen */
	private AsyncOperation async;   //　非同期動作で使用するAsyncOperation

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            EnsureEventSystem();
            // EnsureLocalizationSettings();
            // LoadConfigData();
            // LocalizeUtils.ChangeLocalization(1);    //  called after LoadConfigData()
            // Debug.Log("PlayerSceneData.isSelectStage: "+PlayerSceneData.isSelectStage);
            if(PlayerSceneData.isSelectStage){
                titleStateId = TitleStateId.DirectSelectStage;
                DirectlyOpenSelectStage();
            }
            // DontDestroyOnLoad(gameObject);
        }
        else
        {

            Destroy(gameObject);
            return;
        }

        /* Save Load */
        // dataPath.SetText(Path.Combine(Application.persistentDataPath, filename));
        // binarySaveLoad.IsZipArchive = true;
        // binarySaveLoad.IsSimpleEncryption = true;
        // binarySaveLoad.UserEncrypt = (data) => { for (int i = 0; i < data.Length; i++) data[i] += 1; };
        // binarySaveLoad.UserDecrypt = (data) => { for (int i = 0; i < data.Length; i++) data[i] -= 1; };
#if PRODUCT_VERSION
        // 1: Continue
        // btnGroup.transform.GetChild(1).gameObject.SetActive(false);
        // 4: Select Stage
        // btnGroup.transform.GetChild(4).gameObject.SetActive(false);
#endif
#if TRIAL_VERSION
        /* For Tmp btnGroup */
        // // 1: Continue
        // btnGroup.transform.GetChild(1).gameObject.SetActive(false);
        // // 4: Select Stage
        // btnGroup.transform.GetChild(4).gameObject.SetActive(false);
        // 1: Continue
        SetButtonGroupChildActive(2, false);
        // 4: Select Stage
        SetButtonGroupChildActive(5, false);
#endif
#if DISTRIBUTION_VERSION
        /* For Tmp btnGroup */
        // // 1: Continue
        // btnGroup.transform.GetChild(1).gameObject.SetActive(false);
        // // 4: Select Stage
        // btnGroup.transform.GetChild(4).gameObject.SetActive(false);
        // 1: Continue
        SetButtonGroupChildActive(2, false);
        // 4: Select Stage
        SetButtonGroupChildActive(5, false);
#endif
    }

    // private void Start() {
    //     LocalizeUtils.ChangeLocalization(PlayerSceneData.languageValue);    //  called after LoadConfigData()

    // }

    private void Update() {
        if (UnityEngine.Rendering.SplashScreen.isFinished) {
            switch (titleStateId)
            {
                case TitleStateId.WaitingAnyKey:
                    if(IsAnyKeyOrButtonPressed()) {
                        PressAnyBtn();
                    }
                    break;
                case TitleStateId.Option:
                    if(IsCancelPressed()){
                        if(OnClickCloseInner()){
                            // do nothing
                        }
                        else {
                            audioManager.PlayCancelSe();
                        }
                    }
                    break;
                case TitleStateId.Credit:
                    if(IsCancelPressed()){
                        if(OnClickCloseInner()){
                            // do nothing
                        }
                        else {
                            audioManager.PlayCancelSe();
                        }
                    }
                    break;
                case TitleStateId.Dialog:
                    if(IsCancelPressed()){
                        audioManager.PlayCancelSe();
                        DestroyDialog();
                    }
                    break;
                case TitleStateId.SelectStageDialog:
                    if(IsCancelPressed()){
                        audioManager.PlayCancelSe();
                        DestroyDialog();
                    }
                    break;
                case TitleStateId.Continue:
                    if(IsCancelPressed()){
                        if(OnClickCloseInner()){
                            // do nothing
                        }
                        else {
                            audioManager.PlayCancelSe();
                        }
                    }
                    break;
                default:
                    break;
            }
        }
        // if (Input.GetKey(KeyCode.Escape)){
        //     if(Screen.fullScreen) Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, false);
        // }

        /* Return Focus from off-screen */
        ManageSelectedBtn();
    }

    private bool IsAnyKeyOrButtonPressed()
    {
        bool keyboardPressed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;

        bool mousePressed = IsAnyMouseButtonPressed();

        bool gamepadPressed =
            Gamepad.current != null &&
            (
                Gamepad.current.buttonSouth.wasPressedThisFrame ||
                Gamepad.current.buttonEast.wasPressedThisFrame ||
                Gamepad.current.buttonWest.wasPressedThisFrame ||
                Gamepad.current.buttonNorth.wasPressedThisFrame ||
                Gamepad.current.startButton.wasPressedThisFrame ||
                Gamepad.current.selectButton.wasPressedThisFrame ||
                Gamepad.current.leftShoulder.wasPressedThisFrame ||
                Gamepad.current.rightShoulder.wasPressedThisFrame ||
                Gamepad.current.leftTrigger.wasPressedThisFrame ||
                Gamepad.current.rightTrigger.wasPressedThisFrame ||
                Gamepad.current.leftStickButton.wasPressedThisFrame ||
                Gamepad.current.rightStickButton.wasPressedThisFrame ||
                Gamepad.current.dpad.up.wasPressedThisFrame ||
                Gamepad.current.dpad.down.wasPressedThisFrame ||
                Gamepad.current.dpad.left.wasPressedThisFrame ||
                Gamepad.current.dpad.right.wasPressedThisFrame
            );

        return keyboardPressed || mousePressed || gamepadPressed;
    }

    private bool IsCancelPressed()
    {
        return
            (Keyboard.current != null && Keyboard.current.xKey.wasPressedThisFrame)
            ||
            ControllerProperty.CancelPressedThisFrame();
    }

    private bool IsAnyMouseButtonPressed()
    {
        return Mouse.current != null &&
               (
                   Mouse.current.leftButton.wasPressedThisFrame ||
                   Mouse.current.rightButton.wasPressedThisFrame ||
                   Mouse.current.middleButton.wasPressedThisFrame
               );
    }

    private void StartGame(){
        btnGroup.SetActive(false);
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする

        LoadScene(ProductProperty.CheckPointScene);
    }

    /* OnClick Button */
    private void PressAnyBtn(){
        audioManager.PlayClickSe();
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.TitleScreen;

        // audioManager.isConplete = false;
        // audioManager.Init();
        // StartCoroutine(AudioManagerComplete( ()=>{
        //     audioManager.isConplete = false;
        //     txtPressAnyBtn.SetActive(false);
        //     btnGroup.SetActive(true);
        // }));
        txtPressAnyBtn.SetActive(false);
        QuitGame.SetActive(true);
        btnGroup.SetActive(true);

        lastSelectedOnTitle = btnGroup.transform.GetChild(0).gameObject;
        SetSelectedGameObject(lastSelectedOnTitle);
    }

    private void ManageSelectedBtn()
    {
        EventSystem eventSystem = EventSystem.current;
        if(eventSystem == null) return;

        /* Return Focus from off-screen */
        if(IsAnyMouseButtonPressed()){
            if(lastSelected!=null) SetSelectedGameObject(lastSelected);
            return;
        }

        // Debug.Log(eventSystem.currentSelectedGameObject);
        if(eventSystem.currentSelectedGameObject == null){
            if(lastSelected!=null){
                if (lastSelected.gameObject.activeSelf && lastSelected.GetComponent<Button>() != null && lastSelected.GetComponent<Button>().interactable)
                {
                    eventSystem.SetSelectedGameObject(lastSelected);
                }
            }
        } else {
            lastSelected = eventSystem.currentSelectedGameObject;
        }
    }

    private void EnsureEventSystem()
    {
        if(EventSystem.current != null) return;

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<InputSystemUIInputModule>();
    }

    private void SetSelectedGameObject(GameObject selected)
    {
        if(selected == null) return;

        EnsureEventSystem();
        if(EventSystem.current == null) return;

        Selectable selectable = selected.GetComponent<Selectable>();
        if(selectable != null && (!selectable.IsActive() || !selectable.IsInteractable())) return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selected);
        lastSelected = selected;
    }

    private IEnumerator SetSelectedGameObjectNextFrame(GameObject selected)
    {
        yield return null;
        SetSelectedGameObject(selected);
    }

    private GameObject GetCurrentSelectedOrButtonGroupChild(int fallbackChildIndex)
    {
        EventSystem eventSystem = EventSystem.current;
        if(eventSystem != null && eventSystem.currentSelectedGameObject != null)
        {
            GameObject currentSelected = eventSystem.currentSelectedGameObject;
            if(btnGroup != null && currentSelected.transform.IsChildOf(btnGroup.transform))
            {
                return currentSelected;
            }
        }

        if(btnGroup != null && fallbackChildIndex >= 0 && fallbackChildIndex < btnGroup.transform.childCount)
        {
            return btnGroup.transform.GetChild(fallbackChildIndex).gameObject;
        }

        return null;
    }

    private void SetButtonGroupChildActive(int childIndex, bool active)
    {
        if(btnGroup == null || childIndex < 0 || childIndex >= btnGroup.transform.childCount) return;

        btnGroup.transform.GetChild(childIndex).gameObject.SetActive(active);
    }

    // private void EnsureLocalizationSettings()
    // {
    //     if(LocalizationSettings.HasSettings) return;

    //     LocalizationSettings settings = LocalizationSettings.Instance;
    //     Locale jaLocale = Locale.CreateLocale("ja");
    //     Locale enLocale = Locale.CreateLocale("en");

    //     settings.GetAvailableLocales().AddLocale(jaLocale);
    //     settings.GetAvailableLocales().AddLocale(enLocale);
    //     LocalizationSettings.SelectedLocale = PlayerSceneData.languageValue == 1 ? enLocale : jaLocale;
    // }
    public void PressBtnStart(){
        /* Loading Screen */
        PlayerSceneData.isInSenario = true;
        PlayerSceneData.timelineIndex = 0;
#if PRODUCT_VERSION
        ShowRTADialog();
#endif
#if TRIAL_VERSION || DISTRIBUTION_VERSION
        btnGroup.SetActive(false);
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする

        // LoadScene(ProductProperty.CheckPointScene);
        LoadScene("Map");
#endif
    }

    public void PressBtnStageTmp(){
        /* Loading Screen */
// #if PRODUCT_VERSION
//         ShowRTADialog();
// #endif
// #if TRIAL_VERSION || DISTRIBUTION_VERSION
        PlayerSceneData.isInSenario = false;
        PlayerSceneData.timelineIndex = 0;
        btnGroup.SetActive(false);
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする

        LoadScene(ProductProperty.CheckPointScene);
// #endif
    }

    public void PressBtnContinue(){
        // Time.timeScale = 0f;
        lastSelectedOnTitle = GetCurrentSelectedOrButtonGroupChild(1);
        btnGroup.SetActive(false);
        saveloadCanvas.SetActive(true);
        SaveLoadCanvasCP saveLoadCanvasCP = saveloadCanvas.GetComponent<SaveLoadCanvasCP>();
        // Debug.Log(saveLoadCanvasCP);
        if(saveLoadCanvasCP!=null) saveLoadCanvasCP.SetSelectLoadContent();


        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Continue;
    }

    public void OnClickReturnTitleInSaveLoad(){
        // From SaveLoad
        string text = "タイトルへ戻りますか？";
        string leftButtonText = "タイトルへ";
        string rightButtonText = "戻る";
        // TitleManager.instance.OptionToDialog(text, leftButtonText, rightButtonText);

        saveloadCanvas.SetActive(false);
        ShowDialog(text, leftButtonText, rightButtonText, ReturnTitle, null, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }

    public void LoadSceneFromContinue(){
        /* Loading Screen */
        // SceneManager.LoadScene("CheckPoint");
        Debug.Log("LoadSceneFromContinue()");
        saveloadCanvas.SetActive(false);
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする

        // LoadScene("CheckPoint");
        LoadScene(ProductProperty.CheckPointScene);

        // PlayerSceneData.bgmVolume = audioManager.GetAudioManagerSource("bgm").volume;
        // PlayerSceneData.seVolume = audioManager.GetAudioManagerSource("audioManager").volume;
        
        // // binarySaveLoad.IsSimpleEncryption = false;
        // AudioManager.ConfigData configData = new AudioManager.ConfigData(){
        //     resolutionValue = PlayerSceneData.resolutionValue,
        //     bgmVolume = PlayerSceneData.bgmVolume,
        //     seVolume = PlayerSceneData.seVolume,
        // };
        // binarySaveLoad.Save("configData", configData);
        // async = SceneManager.LoadSceneAsync("CheckPoint");
    }

    public void PressCloseContinue(){
        saveloadCanvas.SetActive(false);
        btnGroup.SetActive(true);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.TitleScreen;
        SetSelectedGameObject(lastSelectedOnTitle);
        // Time.timeScale = 1f;
    }

    public void PressBtnCredit(){
        lastSelectedOnTitle = GetCurrentSelectedOrButtonGroupChild(2);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Credit;

        /* Load Credit Contents */
        TextAsset creditText = Resources.Load<TextAsset>("Credit/credit");
        // TextMeshProUGUI tmp_text = creditPanel.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI tmp_text = creditTextUGUI;
        if(tmp_text!=null) tmp_text.text = creditText.text;

        creditPanel.SetActive(true);
        // Focus CloseButton
        SetSelectedGameObject(creditPanel.transform.GetChild(2).gameObject);
    }
    public void PressCloseCredit(){
        creditPanel.SetActive(false);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.TitleScreen;
        SetSelectedGameObject(lastSelectedOnTitle);
    }

    /* CanvasManager */
    public void PressBtnOption() {
        // audioManager.StopAllSoundFadeOut(AudioManager.BGM_STATE.FADE_OUT_WithSlider);
        // rotateWalls.isPause = true;
        GameObject selectedOnTitle = GetCurrentSelectedOrButtonGroupChild(1);
        StartCoroutine(AudioChecking( ()=>{
            Time.timeScale = 0f;
            lastSelectedOnTitle = selectedOnTitle;
            titleCanvas.SetActive(false);
            menuCanvas.SetActive(true);
            menuCanvasScript.SetFirstSelectButton();
            lastCanvasState=titleStateId;
            titleStateId = TitleStateId.Option;
            optionStateId = OptionStateId.Setting;
        } , "audioManager"));
    }
    public void OnClickClose(){
        OnClickCloseInner();
    }

    private bool OnClickCloseInner(){
        switch (titleStateId)
        {
            case TitleStateId.Credit:
                PressCloseCredit();
                return false;
            case TitleStateId.Continue:
                PressCloseCredit();
                return false;
            default:
                break;
        }
        switch (optionStateId)
        {
            case OptionStateId.KeyHelp:
                // OnClickHelpClose();
                // return true;
                break;
            case OptionStateId.Memo:
                break;
            case OptionStateId.MemoOpend:
                // OnClickMemoClose();
                return true;
            case OptionStateId.Setting:
                OptionToTitle();
                break;
            default:
                break;
        }
        return false;
    }
    

    private void OptionToTitle(){
        menuCanvas.SetActive(false);
        titleCanvas.SetActive(true);
        // menuCanvasScript.SetFirstSelectButton();
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.TitleScreen;
        Time.timeScale = 1f;
        StartCoroutine(SetSelectedGameObjectNextFrame(lastSelectedOnTitle));
    }
    public void OptionToDialog(string text, string leftButtonText, string rightButtonText) {
        menuCanvas.SetActive(false);
        ShowDialog(text, leftButtonText, rightButtonText, ReturnTitle, null, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }
    // Dialog CallBack
    private void ReturnTitle(){
        // #if UNITY_EDITOR
        //     UnityEditor.EditorApplication.isPlaying = false;
        // #else
        //     Application.Quit();
        // #endif
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする
        Time.timeScale = 1f;

        LoadScene("TitleScene");

        // binarySaveLoad.IsSimpleEncryption = false;
        // AudioManager.ConfigData configData = new AudioManager.ConfigData(){
        //     resolutionValue = PlayerSceneData.resolutionValue,
        //     bgmVolume = PlayerSceneData.bgmVolume,
        //     seVolume = PlayerSceneData.seVolume,
        // };
        // binarySaveLoad.Save("configData", configData);
        // async = SceneManager.LoadSceneAsync("TitleScene");
    }
    /* CanvasManager End */

    /* Dialog */
    private void ShowDialog(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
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
    
        }
    }
    private void ShowImageDialog(string leftButtonText, string rightButtonText, Sprite sprite, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        dialogCanvas.SetActive(true); // add Hiro877

        if(leftButtonAction  == null) leftButtonAction  = DestroyDialog;
        if(rightButtonAction == null) rightButtonAction = DestroyDialog;
        if(closeButtonAction == null) closeButtonAction = DestroyDialog;
        // ダイアログ表示中でないとき
        if (!IsDisplayingDialog)
        {
            IsDisplayingDialog = true; // 表示中にする
    
            // ダイアログボックスを作成
            GameObject g = Instantiate(imageDialogBoxPrefab.gameObject, dialogCanvas.transform);
    
            // テキストとメソッドを設置絵
            g.GetComponent<DialogBox>().SetUp(leftButtonText, rightButtonText, sprite, leftButtonAction, rightButtonAction, closeButtonAction);
    
            // DisplayMenuOperation.GetInstance().LockPlayer(); // プレイヤー操作をロック
    
        }
    }

    private void ShowImageTextDialog(string title, string text, string leftButtonText, string rightButtonText, Sprite sprite, Vector2 imageAnchoredPos,
        Vector2 textSizeDelta, Vector2 textAnchoredPos, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        dialogCanvas.SetActive(true); // add Hiro877

        if(leftButtonAction  == null) leftButtonAction  = DestroyDialog;
        if(rightButtonAction == null) rightButtonAction = DestroyDialog;
        if(closeButtonAction == null) closeButtonAction = DestroyDialog;
        // ダイアログ表示中でないとき
        if (!IsDisplayingDialog)
        {
            IsDisplayingDialog = true; // 表示中にする
    
            // ダイアログボックスを作成
            GameObject g = Instantiate(imageTextDialogBoxPrefab.gameObject, dialogCanvas.transform);
    
            // テキストとメソッドを設置絵
            if(title == "-") title = "";
            g.GetComponent<DialogBox>().SetUp(title, text, leftButtonText, rightButtonText, sprite, imageAnchoredPos, textSizeDelta, textAnchoredPos, leftButtonAction, rightButtonAction, closeButtonAction);
    
            // DisplayMenuOperation.GetInstance().LockPlayer(); // プレイヤー操作をロック
    
        }
    }

    private void ShowSelectStageDialog()
    {
        titleCanvas.SetActive(false);
        dialogCanvas.SetActive(true); // add Hiro877

        // if(rightButtonAction == null) rightButtonAction = DestroyDialog;
        // if(closeButtonAction == null) closeButtonAction = DestroyDialog;
        // ダイアログ表示中でないとき
        if (!IsDisplayingDialog)
        {
            IsDisplayingDialog = true; // 表示中にする
    
            // ダイアログボックスを作成
            GameObject g = Instantiate(selectStageDialogBoxPrefab.gameObject, dialogCanvas.transform);
    
            // テキストとメソッドを設置絵
            g.GetComponent<DialogBox>().SetUp(DestroyDialog);
    
            // DisplayMenuOperation.GetInstance().LockPlayer(); // プレイヤー操作をロック
    
        }
    }

    private void ShowStreamDialog(string text1, string text2, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        dialogCanvas.SetActive(true); // add Hiro877

        if(rightButtonAction == null) rightButtonAction = DestroyDialog;
        if(closeButtonAction == null) closeButtonAction = DestroyDialog;
        // ダイアログ表示中でないとき
        if (!IsDisplayingDialog)
        {
            IsDisplayingDialog = true; // 表示中にする
    
            // ダイアログボックスを作成
            GameObject g = Instantiate(streamDialogBoxPrefab.gameObject, dialogCanvas.transform);
    
            // テキストとメソッドを設置絵
            g.GetComponent<DialogBox>().SetUp(text1, text2, leftButtonText, rightButtonText, leftButtonAction, rightButtonAction, closeButtonAction);
    
            // DisplayMenuOperation.GetInstance().LockPlayer(); // プレイヤー操作をロック
    
        }
    }
    // private void ShowImageTextDialog(string title, string text, string leftButtonText, string rightButtonText, Sprite sprite, float moveImageY, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    // {
    //     dialogCanvas.SetActive(true); // add Hiro877

    //     if(leftButtonAction  == null) leftButtonAction  = DestroyDialog;
    //     if(rightButtonAction == null) rightButtonAction = DestroyDialog;
    //     if(closeButtonAction == null) closeButtonAction = DestroyDialog;
    //     // ダイアログ表示中でないとき
    //     if (!IsDisplayingDialog)
    //     {
    //         IsDisplayingDialog = true; // 表示中にする
    
    //         // ダイアログボックスを作成
    //         GameObject g = Instantiate(imageDialogBoxPrefab.gameObject, dialogCanvas.transform);
    
    //         // テキストとメソッドを設置絵
    //         g.GetComponent<DialogBox>().SetUp(title, text, leftButtonText, rightButtonText, sprite, moveImageY, leftButtonAction, rightButtonAction, closeButtonAction);
    
    //         // DisplayMenuOperation.GetInstance().LockPlayer(); // プレイヤー操作をロック
    
    //     }
    // }
    
    private void DestroyDialog()
    {
        // ダイアログボックスを検索
        GameObject[] dialogs = GameObject.FindGameObjectsWithTag("Dialog");
        if(dialogs.Length == 0) return;
    
        // すべて削除
        foreach(GameObject dialog in dialogs)
        {
            Destroy(dialog);
        }
    
        // 表示中でなくする
        IsDisplayingDialog = false;
    
        // プレイヤー操作を解放
        // DisplayMenuOperation.GetInstance().ReleasePlayer();

        switch (lastCanvasState)
        {
            case TitleStateId.Option:
                DialogToOption();
                break;
           case TitleStateId.Continue:
                DialogToSaveLoad();
                break;
           case TitleStateId.TitleScreen:
                DialogToTitle();
                break;
            default:
                titleStateId = lastCanvasState;
                SetSelectedGameObject(lastSelectedOnTitle);
                break;
        }
        dialogCanvas.SetActive(false);
    }
    private void DialogToOption() {
        menuCanvas.SetActive(true);
        menuCanvasScript.SetFirstSelectButton();
        titleStateId = TitleStateId.Option;
    }

    private void DialogToSaveLoad() {
        saveloadCanvas.SetActive(true);
        SaveLoadCanvasCP saveLoadCanvasCP = saveloadCanvas.GetComponent<SaveLoadCanvasCP>();
        // Debug.Log(saveLoadCanvasCP);
        if(saveLoadCanvasCP!=null) saveLoadCanvasCP.SetSelectLoadContent();
        titleStateId = TitleStateId.Continue;
    }

    private void DialogToTitle() {
        if(titleStateId == TitleStateId.SelectStageDialog){
            titleCanvas.SetActive(true);
        }
        // else: 
        titleStateId = TitleStateId.TitleScreen;
        SetSelectedGameObject(lastSelectedOnTitle);
    }

    /* TrialInstruction Start */
    public void PressBtnTrialInstruction(){
        lastSelectedOnTitle = GetCurrentSelectedOrButtonGroupChild(3);
        // ページ戻りのために最初にDestroyDialog()を行う
        DestroyDialog();
        // ShowImageDialog(dialogData.TrialInstruction[0].leftButtonText, dialogData.TrialInstruction[0].rightButtonText,
        //                 dailogSprites[0], null, ShowSummaryTrialDialog, null);
        ShowImageTextDialog(dialogData.TrialInstruction[0].title, dialogData.TrialInstruction[0].contents, dialogData.TrialInstruction[0].leftButtonText, dialogData.TrialInstruction[0].rightButtonText,
                        dailogSprites[0], new Vector2(455, 0), new Vector2(916, 271), new Vector2(-303, 0), null, ShowTutrialDialog1, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }

    // private void ShowSummaryTrialDialog(){
    //     DestroyDialog();
    //     // ShowImageDialog(dialogData.TrialInstruction[1].leftButtonText, dialogData.TrialInstruction[1].rightButtonText,
    //     //                 dailogSprites[1], PressBtnTrialInstruction, ShowTutrialDialog1, null);
    //     ShowImageTextDialog(dialogData.TrialInstruction[1].title, dialogData.TrialInstruction[1].contents, dialogData.TrialInstruction[1].leftButtonText, dialogData.TrialInstruction[1].rightButtonText,
    //                     dailogSprites[1], new Vector2(-392, 154), new Vector2(922, 375), new Vector2(290, 0), PressBtnTrialInstruction, ShowTutrialDialog1, null);
    //     lastCanvasState=titleStateId;
    //     titleStateId = TitleStateId.Dialog;
    // }
    private void ShowTutrialDialog1(){
        DestroyDialog();
        ShowImageTextDialog(dialogData.TrialInstruction[1].title, dialogData.TrialInstruction[1].contents, dialogData.TrialInstruction[1].leftButtonText, dialogData.TrialInstruction[1].rightButtonText,
                        dailogSprites[1], new Vector2(455, 0), new Vector2(916, 271), new Vector2(-303, 0), PressBtnTrialInstruction, ShowTutrialDialog2, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }

    private void ShowTutrialDialog2(){
        DestroyDialog();
        // ShowImageDialog(dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
        //                 dailogSprites[3], ShowTutrialDialog1, null, null);
        ShowImageTextDialog(dialogData.TrialInstruction[2].title, dialogData.TrialInstruction[2].contents, dialogData.TrialInstruction[2].leftButtonText, dialogData.TrialInstruction[2].rightButtonText,
                        dailogSprites[2], new Vector2(455, 0), new Vector2(916, 271), new Vector2(-303, 0), ShowTutrialDialog1, ShowTutrialDialog3, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }
    private void ShowTutrialDialog3(){
        DestroyDialog();
        // ShowImageDialog(dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
        //                 dailogSprites[3], ShowTutrialDialog1, null, null);
        ShowImageTextDialog(dialogData.TrialInstruction[3].title, dialogData.TrialInstruction[3].contents, dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
                        dailogSprites[3], new Vector2(0, -50), Vector2.zero, Vector2.zero, ShowTutrialDialog2, ShowTutrialDialog4, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }
    private void ShowTutrialDialog4(){
        DestroyDialog();
        // ShowImageDialog(dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
        //                 dailogSprites[3], ShowTutrialDialog1, null, null);
        ShowImageTextDialog(dialogData.TrialInstruction[3].title, dialogData.TrialInstruction[3].contents, dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
                        dailogSprites[4], new Vector2(0, -50), Vector2.zero, Vector2.zero, ShowTutrialDialog3, null, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }
    private void ShowOperationDialog()
    {
        DestroyDialog();
        ShowImageDialog(dialogData.TrialInstruction[4].leftButtonText, dialogData.TrialInstruction[4].rightButtonText,
                        dailogSprites[4], ShowTutrialDialog3, ShowInstructionDialog, null);
        // ShowImageTextDialog(dialogData.TrialInstruction[3].title, dialogData.TrialInstruction[3].contents, dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
        //                 dailogSprites[3], new Vector2(-332, 0), new Vector2(620, 402), new Vector2(436, 0), ShowTutrialDialog3, ShowInstructionDialog, null);
        lastCanvasState = titleStateId;
        titleStateId = TitleStateId.Dialog;
    }

    private void ShowInstructionDialog(){
        DestroyDialog();
        // ShowImageDialog(dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
        //                 dailogSprites[3], ShowTutrialDialog1, null, null);
        ShowImageTextDialog(dialogData.TrialInstruction[5].title, dialogData.TrialInstruction[5].contents, dialogData.TrialInstruction[5].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
                            null, new Vector2(0, 0), new Vector2(1485, 402), new Vector2(0, 0), ShowOperationDialog, null, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }

    // public void PressBtnTrialInstruction(){
    //     DestroyDialog();
    //     ShowImageDialog(dialogData.TrialInstruction[0].title, dialogData.TrialInstruction[0].contents,
    //                     dialogData.TrialInstruction[0].leftButtonText, dialogData.TrialInstruction[0].rightButtonText,
    //                     dailogSprites[0], 0f, null, ShowSummaryTrialDialog, null);
    //     lastCanvasState=titleStateId;
    //     titleStateId = TitleStateId.Dialog;

    //     // Focus CloseButton
    //     lastSelectedOnTitle = btnGroup.transform.GetChild(5).gameObject;
    // }

    // private void ShowSummaryTrialDialog(){
    //     DestroyDialog();
    //     ShowImageDialog(dialogData.TrialInstruction[1].title, dialogData.TrialInstruction[1].contents,
    //                     dialogData.TrialInstruction[1].leftButtonText, dialogData.TrialInstruction[1].rightButtonText,
    //                     dailogSprites[1], 1.389f, PressBtnTrialInstruction, ShowTutrialDialog, null);
    //     lastCanvasState=titleStateId;
    //     titleStateId = TitleStateId.Dialog;
    // }

    // private void ShowTutrialDialog(){
    //     DestroyDialog();
    //     ShowImageDialog(dialogData.TrialInstruction[2].title, dialogData.TrialInstruction[2].contents,
    //                     dialogData.TrialInstruction[2].leftButtonText, dialogData.TrialInstruction[2].rightButtonText,
    //                     dailogSprites[2], 0f, ShowSummaryTrialDialog, null, null);
    //     lastCanvasState=titleStateId;
    //     titleStateId = TitleStateId.Dialog;
    // }
    /* TrialInstruction End */
    private void ShowRTADialog(){
        string text = "プレイ時間を計測する \nリアルタイムアタック（RTA）をしますか？";
        string leftButtonText = "RTAする";
        string rightButtonText = "RTAしない";
        // TitleManager.instance.OptionToDialog(text, leftButtonText, rightButtonText);

        saveloadCanvas.SetActive(false);
        ShowDialog(text, leftButtonText, rightButtonText, RTADialogLeftButton, RTADialogRightButton, null);
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.Dialog;
    }
    private void RTADialogLeftButton(){
        PlayerSceneData.isRTA = true;
        // ShowStreamDialog();
    }
    private void RTADialogRightButton(){
        PlayerSceneData.isRTA = false;
        // ShowStreamDialog();
    }
    // private void ShowStreamDialog(){
    //     DestroyDialog();
    //     // string text1 = "インターネット上に（実況）プレイ動画を配信しますか？";
    //     // string text2 = "ガイドライン\n・収益化可能、配信許可不要\n・３つのエンディングの内１ルートのみ配信可能\n・ボーナスコンテンツは配信不可\n・配信Webサイト上のタイトルに「結晶姫のラビリンス」を、\n概要欄に公式サイトのリンクを記載してください。";
    //     // string leftButtonText = "配信する";
    //     // string rightButtonText = "配信しない";

    //     string tableName = "TitleStringTable";// 作成したテーブル名を設定
    //     var key = "StreamDIalogText1";// 取得したい文字のキー

    //     // StringTable stringTable = new LocalizedStringTable {TableReference = tableName}.GetTable();
    //     // string text1 = stringTable.GetEntry(key).GetLocalizedString();
    //     string text2 = "ガイドライン\n・収益化可能、配信許可不要\n・３つのエンディングの内１ルートのみ配信可能\n・ボーナスコンテンツは配信不可\n・配信Webサイト上のタイトルに「結晶姫のラビリンス」を、\n概要欄に公式サイトのリンクを記載してください。";
    //     string leftButtonText = "配信する";
    //     string rightButtonText = "配信しない";

    //     ShowStreamDialog(text1, text2, leftButtonText, rightButtonText, StreamDialogLeftButton, StreamDialogRightButton, null);
    //     // ShowImageTextDialog(dialogData.TrialInstruction[3].title, dialogData.TrialInstruction[3].contents, dialogData.TrialInstruction[3].leftButtonText, dialogData.TrialInstruction[3].rightButtonText,
    //     //                 dailogSprites[3], new Vector2(-332, 0), new Vector2(620, 402), new Vector2(436, 0), ShowTutrialDialog1, null, null);
    //     lastCanvasState=titleStateId;
    //     titleStateId = TitleStateId.Dialog;
    // }
    private void StreamDialogLeftButton(){
        PlayerSceneData.isStreaming = true;
        StartGame();
    }
    private void StreamDialogRightButton(){
        PlayerSceneData.isStreaming = false;
        StartGame();
    }

    
    public void PressBtnSelectStage(){
        lastSelectedOnTitle = GetCurrentSelectedOrButtonGroupChild(0);
        DestroyDialog();
        ShowSelectStageDialog();
        lastCanvasState=titleStateId;
        titleStateId = TitleStateId.SelectStageDialog;
    }
    /******************** Dialog End ********************/


    /* Audio */
    private delegate void audioPoling();
    private IEnumerator AudioChecking (audioPoling callback, string audioSourceName) {
        while(true) {
            if (!audioManager.GetAudioManagerSource(audioSourceName).isPlaying) {
                callback();
                break;
            }
            yield return null;
        }
    }
    // private IEnumerator AudioManagerComplete (audioPoling callback) {
    //     while(true) {
    //         if (audioManager.isComplete) {
    //             callback();
    //             break;
    //         }
    //         yield return null;
    //     }
    // }

    public void PlaySe(AudioClip clip, AudioManager.SePlayMode mode){
        audioManager.PlaySe(clip, mode);
    }
    public void PlayUiSe(AudioClip clip, AudioManager.SePlayMode mode){
        audioManager.PlayUiSe(clip, mode);
    }
    public void PlaySeOnSliderChanged(AudioClip clip, AudioManager.SePlayMode mode){
        if(titleStateId != TitleStateId.Option) return;

        if (clip == null)
        {
            audioManager.PlayUiSe(null, mode);
            lastPlaySeName = "";
            return;
        }

        if(lastPlaySeName != clip.name){
            audioManager.PlaySe(clip, mode);
        } else {
            if(!audioManager.GetAudioManagerSource("audioManager").isPlaying){
                audioManager.PlaySe(clip, mode);
            }
        }
        lastPlaySeName = clip.name;
    }

    /* Set Loaded Config Data */
    public void LoadConfigData(){

        // binarySaveLoad.IsSimpleEncryption = false;
        AudioManager.ConfigData loaddata;
        binarySaveLoad.eResult eresult = binarySaveLoad.Load("configData", out loaddata);
        // float bgmVolume;
        // float seVolume;
        if(eresult == binarySaveLoad.eResult.Success){
            Debug.Log("Load Success");
            PlayerSceneData.bgmVolume = loaddata.bgmVolume;
            PlayerSceneData.seVolume = loaddata.seVolume;
            PlayerSceneData.languageValue = loaddata.languageValue;
            PlayerSceneData.resolutionValue = loaddata.resolutionValue;
            SetResolution(loaddata.resolutionValue);
        } else {
            Debug.Log("Load Fault");
            PlayerSceneData.bgmVolume = 0.5f;
            PlayerSceneData.seVolume = 0.5f;
            PlayerSceneData.languageValue = 0;
            PlayerSceneData.resolutionValue = 2;
        }
    }
    private void SetResolution(int value){
        switch (value)
        {
            case 0:
                Screen.SetResolution(1280 , 720, false);
                break;
            case 1:
                Screen.SetResolution(1920 , 1080, false);
                break;
            case 2:
                Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, true);
                break;
            default:
                break;
        }
    }

    public void SelectStage(string stageName){
        /* SelectStage画面からのみ使用する */

        /* Loading Screen */
        // SceneManager.LoadScene("CheckPoint");
        DestroyDialog();
        btnGroup.SetActive(false);
        loadUI.SetActive(true);     //　ロード画面UIをアクティブにする

        PlayerSceneData.isSelectStage = true;
        PlayerSceneData.selectStageName = stageName;
        LoadScene(stageName);


        // PlayerSceneData.bgmVolume = audioManager.GetAudioManagerSource("bgm").volume;
        // PlayerSceneData.seVolume = audioManager.GetAudioManagerSource("audioManager").volume;
        
        // // binarySaveLoad.IsSimpleEncryption = false;
        // AudioManager.ConfigData configData = new AudioManager.ConfigData(){
        //     resolutionValue = PlayerSceneData.resolutionValue,
        //     bgmVolume = PlayerSceneData.bgmVolume,
        //     seVolume = PlayerSceneData.seVolume,
        // };
        // binarySaveLoad.Save("configData", configData);

        // PlayerSceneData.isSelectStage = true;

        // async = SceneManager.LoadSceneAsync(stageName);
    }

    private void DirectlyOpenSelectStage(){
    // private void PressAnyBtn(){
        // audioManager.PlayClickSe();
        // lastCanvasState=titleStateId;
        // titleStateId = TitleStateId.TitleScreen;

        txtPressAnyBtn.SetActive(false);
        QuitGame.SetActive(true);
        btnGroup.SetActive(true);
        lastSelectedOnTitle = btnGroup.transform.GetChild(0).gameObject;
        SetSelectedGameObject(lastSelectedOnTitle);
    // }

    // public void PressBtnSelectStage(){
        // DestroyDialog();
        ShowSelectStageDialog();
        lastCanvasState=TitleStateId.TitleScreen;
        titleStateId = TitleStateId.SelectStageDialog;
    // }

        // 値をFalseに戻す
        PlayerSceneData.isSelectStage = false;

        // MyScrollViewContent myScrollViewContent = selectStageDialogBoxPrefab.transform.GetChild(1).GetChild(0).GetChild(0).GetComponent<MyScrollViewContent>();
        // if(myScrollViewContent != null) myScrollViewContent.SetScrollPos();
    }

    private void LoadScene(string sceneName){
        PlayerSceneData.bgmVolume = audioManager.GetAudioManagerSource("bgm").volume;
        PlayerSceneData.seVolume = audioManager.GetAudioManagerSource("audioManager").volume;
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

        audioManager.FadeOutBGM();
        // rotateWalls.isPause = true;
        StartCoroutine(AudioChecking( ()=>{
            async = SceneManager.LoadSceneAsync(sceneName);
        } , "bgm"));

        // async = SceneManager.LoadSceneAsync(sceneName);
    }
}
