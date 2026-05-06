using UnityEngine;
using UnityEngine.EventSystems;
// using NatSuite.Sharing;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using Hiro877.Utils;
public class MenuCanvasCP : MonoBehaviour
{    private enum StateEventId
    {
        KeyHelp,
        Diary,
        DiaryOpend,
        Option,
        None

    }
    [SerializeField] private GameObject firstSelect;
    [SerializeField] private Button closeButton;
    // [SerializeField] private AudioSource audioSource;
    // [SerializeField] private AudioClip cameraShutter;
    [SerializeField] private GameObject[] menuCanvasObjects;

    /* Gameobjects For Each Menu Buttons */
    [SerializeField] private GameObject keyHelpObject;
    [SerializeField] private GameObject diaryObject;
    [SerializeField] private GameObject optionObject;
    /* firstselect For Each Menu Buttons */
    [SerializeField] private GameObject keyHelpFirstSelect;
    [SerializeField] private GameObject diaryFirstSelect;
    [SerializeField] private GameObject optionFirstSelect;
#if UNITY_IOS || UNITY_ANDROID
    [SerializeField] private GameObject optionFirstSelectPhone;
#endif
    [SerializeField] private TMP_Dropdown dropdownLanguage;
    [SerializeField] private TMP_Dropdown dropdownResolution;
    [SerializeField] private TMP_Dropdown dropdownDifficulty;
    // [SerializeField] private GameObject fullSizePanelfirstSelect;
    private StateEventId stateEventId = StateEventId.None;

    // Resolution
    // [SerializeField] private TextMeshProUGUI resolutionText;
    // private List<string> resolutions = new List<string>{"640x360", "1280x720", "1920x1080"};
    // private int resolutionIndex = 0;
    // private bool isShareButton = false;
    private Button firstSelectButton;
    // private GameObject previousSelectedObject = null; //Focus hiro
    /* Buttons In Left side */
    // [SerializeField] private List<Button> leftSideButtons;

    private void Start() {
        // Debug.Log("MenuCanvasCP: Start()");
        firstSelectButton = firstSelect.GetComponent<Button>();
        menuCanvasObjects = new GameObject[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            menuCanvasObjects[i] = transform.GetChild(i).gameObject;
        }
        // TakePhoto();
        EventSystem.current.SetSelectedGameObject(firstSelect);
        OnClickOption();
    }

    /* Focus hiro */
    // public void SelectButton(){
    //     if(previousSelectedObject != null){
    //         EventSystem.current.SetSelectedGameObject(previousSelectedObject);
    //     }
    //     else{
    //         // Debug.Log("False: "+EventSystem.current.currentSelectedGameObject);
    //         if(firstSelectButton != null) firstSelectButton.Select();
    //     }
    //     return;
    // }

    public void SetFirstSelectButton(){
        if(firstSelectButton == null) return;
        firstSelectButton.Select();
        OnClickOption();
    }

    public void SetFirstSelectDiary(){
        stateEventId = StateEventId.Diary;
        // diaryObject.transform.GetChild(0).GetComponent<MyScrollViewDiary>().SetDiaryContentNumAgterDestroyDIalog();
    }
    public void SetFirstSelectDiary(int contentNum){
        stateEventId = StateEventId.Diary;
        // diaryObject.transform.GetChild(0).GetComponent<MyScrollViewDiary>().SetDiaryContentNumAgterDestroyDIalog(contentNum);
    }
    // Focus hiro
    // private void OnApplicationFocus(bool focusStatus) {
    //     // if(!focusStatus) previousSelectedObject = EventSystem.current.currentSelectedGameObject; // Focus hiro
    // }

    // private void Update() {
    //     // Debug.Log(isShareButton);
    //     if(Input.GetKeyDown("x")){
    //         Debug.Log("SettingCanvas: Input.GetKeyUp(x)");
    //         if(stateEventId == StateEventId.KeyHelp){
    //             OnClickHelpClose();
    //         }
    //         else {
    //             CanvasManagerCP.instance.SettingToGame();
    //         }
    //     }
    //     // In MenuCanvas, Time off
    //     // if(isShareButton){
    //     //     Debug.Log("isShareButton");
    //     //     isShareButton = false;
    //     //     StartCoroutine(TakePhoto());
    //     // }
    // }

    // private void FixedUpdate() {
    //     Debug.Log(isShareButton);
    //     if(isShareButton){
    //         Debug.Log("isShareButton");
    //         TakePhoto();
    //     }
    // }

    // public void SetFirstSelectedGameObject(){
    //     Debug.Log("SetFirstSelectedGameObject");
    //     EventSystem.current.SetSelectedGameObject(firstSelect);
    // }

    // public void ClickShareButton(){
    //     isShareButton = true;
    //     Debug.Log("isShareButton: true");
    // }

    /* comment out in 2022/10/17 -> this function moved to CanvasManagerCP.cs */
    // public void TakePhoto()
    // {
    //     if(!isShareButton){
    //         isShareButton = true;
    //         // SetActive(false) Objects
    //         foreach (var menuObject in menuCanvasObjects)
    //         {
    //             menuObject.SetActive(false);
    //         }

    //         // Capture a screenshot
    //         audioSource.PlayOneShot(cameraShutter);
    //         StartCoroutine(AudioChecking( ()=>{
    //             var screenshot = ScreenCapture.CaptureScreenshotAsTexture();

    //             // Create a share payload
    //             var payload = new SharePayload();
    //             // Add the image
    //             payload.AddImage(screenshot);
    //             // Add text
    //             payload.AddText("NatShare機能お試し中!! #Unity #インディーゲーム制作 https://www.hiro877.com/");
    //             // Share!
    //             payload.Commit();

    //             // SetActive(true) Objects
    //             foreach (var menuObject in menuCanvasObjects)
    //             {
    //                 menuObject.SetActive(true);
    //             }
    //             isShareButton = false;
    //         } ));
    //     }
    //     // var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
    //     // CanvasManager.instance.SetActiveMenuCanvas(true);

    //     // // Create a share payload
    //     // var payload = new SharePayload();
    //     // // Add the image
    //     // payload.AddImage(screenshot);
    //     // // Add text
    //     // payload.AddText("インディーゲーム制作　NatShareお試し中　#トマシープ　https://www.hiro877.com/");
    //     // // Share!
    //     // payload.Commit();
    // }

    // public delegate void audioPoling();
    // private IEnumerator AudioChecking (audioPoling callback) {
    //     while(true) {
    //         // Debug.Log("11111");
    //         // yield return new WaitForSeconds(0.1f);
    //         // Debug.Log("22222");
    //         if (!audioSource.isPlaying) {
    //             callback();
    //             break;
    //         }
    //         yield return null;
    //     }
    // }



    /*
        Menu Button Functions
        - Quit Game
        - Help Key
        - Diary
        - Save
        - Load
        - Option
    */

    public void OnClickQuitGame(){
        string text = "タイトルへ戻りますか？";
        string leftButtonText = "タイトルへ";
        string rightButtonText = "オプションへ";
        CheckPointManager.instance.MenuToDialog(text, leftButtonText, rightButtonText);
        // CheckPointManager.instance.ShowDialog(text, leftButtonText, rightButtonText, CheckPointManager.instance.QuitGame, null);
        // CheckPointManager.instance.SettingToDialog();

    }

    public void OnClickHelp(){
        // foreach (var menuObject in menuCanvasObjects)
        // {
        //     menuObject.SetActive(false);
        // }
        // // fullSizePanel.SetActive(true);
        // stateEventId = StateEventId.KeyHelp;
        // EventSystem.current.SetSelectedGameObject(fullSizePanelfirstSelect);
        CloseCurrentSelectedObject();
        keyHelpObject.SetActive(true);
        stateEventId = StateEventId.KeyHelp;
        // KeepSelectButton(0);
        EventSystem.current.SetSelectedGameObject(keyHelpFirstSelect);
        SetCloseButtonNavigation(Generic4DirectState.Front, keyHelpFirstSelect.GetComponent<Button>()); //Front = OnDown
        // previousSelectedObject = keyHelpFirstSelect; // Focus hiro
    }

    private void OnClickHelpClose(){
        // foreach (var menuObject in menuCanvasObjects)
        // {
        //     if(menuObject == contentPanel){
        //         // do nothing
        //     }
        //     else if(menuObject == fullSizePanel){
        //         menuObject.SetActive(false);
        //     } else {
        //         menuObject.SetActive(true);
        //     }
        // }
        // fullSizePanel.SetActive(false);
        CloseCurrentSelectedObject();
        // keyHelpObject.SetActive(false);
        stateEventId = StateEventId.None;
    }


    public void OnClickDiary(){
        // foreach (var menuObject in menuCanvasObjects)
        // {
        //     if(menuObject != fullSizePanel){
        //         menuObject.SetActive(true);
        //     }
        // }
        // contentPanel.SetActive(true);
        CloseCurrentSelectedObject();
        diaryObject.SetActive(true);
        stateEventId = StateEventId.Diary;
        // KeepSelectButton(1);
        EventSystem.current.SetSelectedGameObject(diaryFirstSelect);
        
        SetCloseButtonNavigation(Generic4DirectState.Front, diaryFirstSelect.GetComponent<Button>()); //Front = OnDown
        // previousSelectedObject = diaryObject; // Focus hiro
    }

    private void OnClickDiaryClose(){
        // foreach (var menuObject in menuCanvasObjects)
        // {
        //     if(menuObject == contentPanel){
        //         // do nothing
        //     }
        //     else if(menuObject == fullSizePanel){
        //         menuObject.SetActive(false);
        //     } else {
        //         menuObject.SetActive(true);
        //     }
        // }
        // // fullSizePanel.SetActive(false);
        // stateEventId = StateEventId.None;
    }

    public void OnClickDiaryContent(){
        CloseCurrentSelectedObject();
        diaryObject.SetActive(true);
        stateEventId = StateEventId.Diary;
        // KeepSelectButton(1);
        EventSystem.current.SetSelectedGameObject(diaryFirstSelect);
        SetCloseButtonNavigation(Generic4DirectState.Front, diaryFirstSelect.GetComponent<Button>()); //Front = OnDown
        // previousSelectedObject = diaryObject; // Focus hiro
    }

    /* Option Button */
    public void OnClickOption(){
        CloseCurrentSelectedObject();
        optionObject.SetActive(true);
        stateEventId = StateEventId.Option;
        // previousSelectedObject = optionObject; // Focus hiro
        // KeepSelectButton(2);
        EventSystem.current.SetSelectedGameObject(optionFirstSelect);
// #if UNITY_STANDALONE
//         Debug.Log("UNITY_STANDALONE");
//         EventSystem.current.SetSelectedGameObject(optionFirstSelect);
//         SetCloseButtonNavigation(Generic4DirectState.Front, optionFirstSelect.GetComponent<TMP_Dropdown>()); //Front = OnDown
// #endif
// #if UNITY_IOS || UNITY_ANDROID
//         Debug.Log("UNITY_ANDROID");
//         EventSystem.current.SetSelectedGameObject(optionFirstSelectPhone);
//         SetCloseButtonNavigation(Generic4DirectState.Front, optionFirstSelectPhone.GetComponent<TMP_Dropdown>()); //Front = OnDown
// #endif
    }
    public void OnClickSelectedBox(GameObject selected){
        EventSystem.current.SetSelectedGameObject(selected);
    }

    public void OnDropDownLanguage(){
        /********************/
        // dropdown.value
        // 0: Japanese
        // 1: English
        // 2: Korean
        /********************/
        if(dropdownLanguage.value == 0){
            // do nothing
        }
        // previousSelectedObject = dropdownLanguage.GetComponent<GameObject>(); // Focus hiro
    }

    public void OnDropDownResolution(){
        /********************/
        // dropdown.value
        // 0: 1280x720
        // 1: 1920x1080
        // 2: Full
        /********************/
        // if(dropdownLanguage.value == 0){
        //     // do nothing
        // }
        SetResolution(dropdownResolution.value);
        // previousSelectedObject = dropdownResolution.GetComponent<GameObject>(); // Focus hiro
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

    /* Using Button ~2022/09/18 */

    // public void OnClickResolutionLeft(){
    //     if(resolutionIndex > 0){
    //         switch (resolutionIndex)
    //         {
    //             case 1:
    //                 resolutionIndex -= 1;
    //                 SetResolution();
    //                 break;
    //             case 2:
    //                 resolutionIndex -= 1;
    //                 SetResolution();
    //                 break;
    //             default:
    //                 break;
    //         }
    //     }
    // // }
    // public void OnClickResolutionRight(){
    //     Debug.Log("OnClickResolutionRight");
    //     if(resolutionIndex < 2){
    //         switch (resolutionIndex)
    //         {
    //             case 0:
    //                 resolutionIndex += 1;
    //                 SetResolution();
    //                 break;
    //             case 1:
    //                 resolutionIndex += 1;
    //                 SetResolution();
    //                 break;
    //             default:
    //                 break;
    //         }
    //     }
    // }

    // private void SetResolution(){
    //     Debug.Log(resolutionIndex);
    //     switch (resolutionIndex)
    //     {
    //         case 0:
    //             Screen.SetResolution(640 , 360, false, 60);
    //             resolutionText.text = resolutions[0];
    //             break;
    //         case 1:
    //             Screen.SetResolution(1280 , 720, false, 60);
    //             resolutionText.text = resolutions[1];
    //             break;
    //         case 2:
    //             Screen.SetResolution(1920 , 1080, false, 60);
    //             resolutionText.text = resolutions[2];
    //             break;
    //         default:
    //             break;
    //     }
    // }
    /* Using Button ~2022/09/18 End*/
    /* Option Button End */

    // CloseButton
    public bool OnClickClose(){
        switch (stateEventId)
        {
            case StateEventId.KeyHelp:
                // OnClickHelpClose();
                // return true;
                break;
            case StateEventId.Diary:
                break;
            case StateEventId.DiaryOpend:
                OnClickDiaryClose();
                return true;
            case StateEventId.Option:
                break;
            default:
                break;
        }
        return false;
    }

    //
    private void CloseCurrentSelectedObject(){
        switch (stateEventId)
        {
            case StateEventId.KeyHelp:
                keyHelpObject.SetActive(false);
                break;
            case StateEventId.Diary:
                diaryObject.SetActive(false);
                break;
            // case StateEventId.DiaryOpend:
            //     break;
            case StateEventId.Option:
                optionObject.SetActive(false);
                break;
            default:
                break;
        }
    }

    /* Close Button Navigation */
    private void SetCloseButtonNavigation(Generic4DirectState direction, Selectable selectable){
        Navigation buttonDown = closeButton.navigation;
        switch (direction)
        {
            case Generic4DirectState.Back:
                buttonDown.selectOnUp = selectable;
                break;
            case Generic4DirectState.Front:
                buttonDown.selectOnDown = selectable;
                break;
            case Generic4DirectState.Left:
                buttonDown.selectOnLeft = selectable;
                break;
            case Generic4DirectState.Right:
                buttonDown.selectOnRight = selectable;
                break;
            default:
                break;
        }
        closeButton.navigation = buttonDown;
    }

    /* KeepSelectedImage On Left Side Buttons */
    // private void KeepSelectButton(int index){
    //     for (int i = 0; i < leftSideButtons.Count; i++)
    //     {
    //         ColorBlock colorblock = leftSideButtons[i].colors;
    //         Color color = colorblock.normalColor;
    //         if(i==index){
    //             color.a = 255f;
    //         }else{
    //             color.a = 0f;
    //         }
    //         colorblock.normalColor = color;
    //         leftSideButtons[i].colors = colorblock;
    //     }
    // }

    /* Diary */
    public void SetDairyText(List<List<string>> dairyTextData){
        // diaryFirstSelect.transform.GetChild(1).GetChild(0).GetChild(diaryContentNum).GetComponent<Button>().Select();
        Transform contents = diaryFirstSelect.transform.GetChild(1).GetChild(0);
        // foreach (bool item in PlayerSceneData.isCollectedDairy)
        // {
        //     if(item){
        //         contents
        //     }
        // }
        for (int i = 0; i < PlayerSceneData.isCollectedDairy.Count; i++)
        {
            if(PlayerSceneData.isCollectedDairy[i]){
                contents.GetChild(i).GetChild(0).GetComponent<Text>().text = dairyTextData[i][0];
                // Debug.Log(dairyTextData[i][0]);
            }
        }
    }
}
