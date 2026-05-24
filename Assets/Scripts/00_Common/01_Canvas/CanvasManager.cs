using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
// using NatSuite.Sharing;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Hiro877.Utils;

public class CanvasManager : MonoBehaviour
{
    [SerializeField] private GameObject gameCanvas;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private GameCanvas gameCanvasScript;
    [SerializeField] private MenuCanvas menuCanvasScript;
    [SerializeField] private Player player;
    [SerializeField] private GameObject shareButton;
    [SerializeField] private Button retrayButton;

    // [SerializeField] private GameCanvas gameCanvas;
    static public CanvasManager instance;
    private GameObject[] gameCanvasObjects;
    private GameObject[] settingCanvasObjects;

    /* ShareButton */
    [SerializeField] private AudioClip cameraShutter;
    private bool isShareButton = false;
    private GameObject lastSelected;

    void Awake()
    {
        if (instance == null)
        {

            instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {

            Destroy(gameObject);
        }
    }

    private void Start() {
        ResolveCanvasScripts();

        gameCanvasObjects = new GameObject[gameCanvas.transform.childCount];

        for (int i = 0; i < gameCanvas.transform.childCount; i++)
        {
            gameCanvasObjects[i] = gameCanvas.transform.GetChild(i).gameObject;
        }

        settingCanvasObjects = new GameObject[menuCanvas.transform.childCount];

        for (int i = 0; i < menuCanvas.transform.childCount; i++)
        {
            settingCanvasObjects[i] = menuCanvas.transform.GetChild(i).gameObject;
        }
        // gameCanvasScript.SetFirstSelectedGameObject();
#if UNITY_IOS || UNITY_ANDROID
        // IOS || Android
        shareButton.GetComponent<Button>().interactable=true;
        Image sharerButtonImg = shareButton.transform.GetChild(0).gameObject.GetComponent<Image>();
        Color c = sharerButtonImg.color;
        sharerButtonImg.color = new Color(c.r, c.g, c.b, 1f);

        Navigation buttonNavi = retrayButton.navigation;
        buttonNavi.selectOnUp = shareButton.GetComponent<Button>();
        // buttonNavi.selectOnLeft = bgmSliderOutsideButton;
        retrayButton.navigation = buttonNavi;
#endif
    }

    private void ResolveCanvasScripts()
    {
        if (gameCanvasScript == null && gameCanvas != null)
        {
            gameCanvasScript = gameCanvas.GetComponent<GameCanvas>();
        }

        if (menuCanvasScript == null && menuCanvas != null)
        {
            menuCanvasScript = menuCanvas.GetComponent<MenuCanvas>();
        }
    }

    private void Update() {
        /* Return from off-screen */
        if(Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)){
            if(lastSelected!=null) EventSystem.current.SetSelectedGameObject(lastSelected);
            return;
        }

        /*  */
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

    public void GameToSetting() {
        ResolveCanvasScripts();
        MainGameScene.instance.PausePlayer();
        // audioManager.PauseAllSound();
        audioManager.PauseAllAudioAndFadeOutBGM_Stage(AudioManager.BGM_STATE.FADE_OUT);
        // rotateWalls.isPause = true;

        // Time.timeScale = 0f;
        // gameCanvas.SetActive(false);
        // menuCanvas.SetActive(true);
        // menuCanvasScript.SetFirstSelectedGameObject();
        

        StartCoroutine(AudioChecking( ()=>{
            Time.timeScale = 0f;
            gameCanvas.SetActive(false);
            menuCanvas.SetActive(true);
            if (menuCanvasScript != null)
            {
                menuCanvasScript.SetFirstSelectedGameObject();
            }
        } , "bgm"));
    }
 
    public void SettingToGame() {
        // Debug.Log("SettingToGame");
        audioManager.UnPauseAllAudioAndFadeInBGM_Stage(AudioManager.BGM_STATE.FADE_IN);
        gameCanvas.SetActive(true);
        menuCanvas.SetActive(false);
        Time.timeScale = 1f;
        // gameCanvasScript.SetFirstSelectedGameObject();
        // MainGameScene.instance.InitPlayer();
        MainGameScene.instance.UnPausePlayer();

    }

    public void ToCheckPoint() {
        /*
        1つ前のSceneが
        CheckPoint: CheckPointへ戻る
        TitleScene(Select Stage): Select Stage画面へ戻る
        */
        Time.timeScale = 1f;
        PlayerSceneData.name = "CheckPoint";
        Debug.Log("ToCheckPoint(): PlayerSceneData.isSelectStage: "+PlayerSceneData.isSelectStage);
        if(PlayerSceneData.isSelectStage){
            SceneManager.LoadScene("TitleScene");
        }
        else{
            // SceneManager.LoadScene("CheckPoint");
            SceneManager.LoadScene(ProductProperty.CheckPointScene);
        }

        // SceneManager.LoadScene("CheckPoint");
    }

    public void SetActiveMenuCanvas(bool isActive) {
        menuCanvas.SetActive(isActive);
    }

    // public void TakeScreenShot(){
    //     AudioManager.instance.TakeScreenShot();
    // }

    // public void TakePhoto()
    // {
    //     if(!isShareButton){
    //         isShareButton = true;
    //         // SetActive(false) Objects
    //         menuCanvas.SetActive(false);

    //         // Capture a screenshot
    //         // audioSource.PlayOneShot(cameraShutter);
    //         MainGameScene.instance.PlaySe(cameraShutter, AudioManager.SePlayMode.Default);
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
    //         }, "audioManager"));
    //     }
    // }

    // public void TakePhotoInStage7()
    // {
    //     if(!isShareButton){
    //         isShareButton = true;
    //         // SetActive(false) Objects
    //         menuCanvas.SetActive(false);
    //         MainGameScene.instance.SwitchBossSprite(false);

    //         // Capture a screenshot
    //         // audioSource.PlayOneShot(cameraShutter);
    //         MainGameScene.instance.PlaySe(cameraShutter, AudioManager.SePlayMode.Default);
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
    //             MainGameScene.instance.SwitchBossSprite(true);
    //             isShareButton = false;
    //         }, "audioManager"));
    //     }
    // }

    public void RemoveUIEchonum(){
        // Debug.Log(gameCanvas);
        // Debug.Log(gameCanvas.transform.childCount);
        // GameObject gameObject=gameCanvas.transform.GetChild(3).gameObject;
        // Debug.Log(gameObject);
        for (int i = 0; i < gameCanvas.transform.childCount; i++)
        {
            // gameCanvasObjects[i] = gameCanvas.transform.GetChild(i).gameObject;
            GameObject gameObj=gameCanvas.transform.GetChild(i).gameObject;
            if(gameObj.name=="EchoNum"){
                Destroy(gameObj);
            }
        }
    }

    public delegate void audioPoling();
    private IEnumerator AudioChecking (audioPoling callback, string audiosource) {
        while(true) {
            // Debug.Log("11111");
            // yield return new WaitForSeconds(0.1f);
            // Debug.Log("22222");
            // if (!MainGameScene.instance.GetAudioManagerSource(audiosource).isPlaying) {
            if (!audioManager.GetAudioManagerSource(audiosource).isPlaying){
                callback();
                break;
            }
            yield return null;
        }
    }

    //* AudioManager*//
    //************ SE ************//

    //* GameCanvasScript *//
    public float GetEchoRadius(){
        // From From Enemy4Light.cs
        return gameCanvasScript.GetEchoRadius();
    }
    public void SendFinishedRestoredEcho(){
        // From EchoSlider.cs
        gameCanvasScript.SendFinishedRestoredEcho();
    }
    //* GameCanvasScript End *//

}
