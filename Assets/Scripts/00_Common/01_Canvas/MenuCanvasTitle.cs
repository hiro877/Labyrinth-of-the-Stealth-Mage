using UnityEngine;
using UnityEngine.EventSystems;
// using NatSuite.Sharing;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using Hiro877.Utils;
using UnityEditor;
using UnityEngine.Localization.Settings;

public class MenuCanvasTitle : MonoBehaviour
{    private enum StateEventId
    {
        KeyHelp,
        Memo,
        MemoOpend,
        Option,
        None

    }
    [SerializeField] private GameObject firstSelect;
    [SerializeField] private Button closeButton;
    // [SerializeField] private AudioSource audioSource;
    // [SerializeField] private AudioClip cameraShutter;

    /* Gameobjects For Each Menu Buttons */
    [SerializeField] private GameObject keyHelpObject;
    [SerializeField] private GameObject memoObject;
    [SerializeField] private GameObject optionObject;
    /* firstselect For Each Menu Buttons */
    [SerializeField] private GameObject keyHelpFirstSelect;
    [SerializeField] private GameObject memoFirstSelect;
    [SerializeField] private GameObject optionFirstSelect;
    [SerializeField] private TMP_Dropdown dropdownLanguage;
    [SerializeField] private TMP_Dropdown dropdownResolution;
    [SerializeField] private TMP_Dropdown dropdownDifficulty;
    // [SerializeField] private GameObject fullSizePanelfirstSelect;
    private StateEventId stateEventId = StateEventId.None;

    // Resolution
    // private int resolutionIndex = 0;
    // private Button firstSelectButton;

    /* Buttons In Left side */
    [SerializeField] private List<Button> leftSideButtons;

    /* IOS/Android */
    [SerializeField] private GameObject shareButton;

    private void Start() {
#if UNITY_IOS || UNITY_ANDROID
        dropdownResolution.value = 2;
        dropdownResolution.interactable = false;
        dropdownResolution.captionText.alpha = 0.4f;

        /* Enable ShareButton */
        shareButton.GetComponent<Button>().interactable=true;
        Image sharerButtonImg = shareButton.transform.GetChild(0).gameObject.GetComponent<Image>();
        Color c = sharerButtonImg.color;
        sharerButtonImg.color = new Color(c.r, c.g, c.b, 1f);

        // Navigation buttonNavi = retrayButton.navigation;
        // buttonNavi.selectOnUp = shareButton.GetComponent<Button>();
        // retrayButton.navigation = buttonNavi;
#endif



// #if UNITY_STANDALONE
//         if(Screen.fullScreen){
//             dropdownResolution.value = 2;
//         }
//         else if(Screen.width == 1280){
//             dropdownResolution.value = 0;
//         }
//         else if(Screen.width == 1920){
//             dropdownResolution.value = 1;
//         }
//         else{
//             // do nothing
//         }
// #endif
        // Debug.Log("MenuCanvasTitle: Start() Start");
        // Debug.Log("MenuCanvasTitle: Screen.fullScreen = " + Screen.fullScreen);
        // Debug.Log("MenuCanvasTitle: Screen.width = " + Screen.height +", Screen.width = "+ Screen.height );
        // Debug.Log("MenuCanvasTitle: creen.currentResolution.width = "+Screen.currentResolution.width+", creen.currentResolution.height = "+ Screen.currentResolution.height);
        // Debug.Log("MenuCanvasTitle: Start() End");
        // dropdownDifficulty.GetComponent<DropDownCustom>().SetText();
        EventSystem.current.SetSelectedGameObject(firstSelect);
        OnClickOption();
    }


    public void SetFirstSelectButton(){
        // if(firstSelect != null) return;
        // firstSelectButton.Select();
#if UNITY_STANDALONE || UNITY_WEBGL
//         Debug.Log("MenuCanvasTitle: Screen.fullScreen = " + Screen.fullScreen);
//         Debug.Log("MenuCanvasTitle: Screen.width = " + Screen.height +", Screen.width = "+ Screen.height );
//         Debug.Log("MenuCanvasTitle: creen.currentResolution.width = "+Screen.currentResolution.width+", creen.currentResolution.height = "+ Screen.currentResolution.height);
        if(Screen.fullScreen){
            dropdownResolution.value = 2;
        }
        else if(Screen.width == 1280){
            dropdownResolution.value = 0;
        }
        else if(Screen.width == 1920){
            dropdownResolution.value = 1;
        }
        else{
            // do nothing
        }
#endif
        EventSystem.current.SetSelectedGameObject(firstSelect);
        OnClickOption();
    }
 
    /*
        Menu Button Functions
        - Quit Game
        - Help Key
        - Memo
        - Save
        - Load
        - Option
    */

    public void OnClickQuitGame(){
        // string text = "ゲームを終了しますか？";
        // string leftButtonText = "終了する";
        // string rightButtonText = "終了しない";
        // TitleManager.instance.OptionToDialog(text, leftButtonText, rightButtonText);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;//ゲームプレイ終了
#else
        Application.Quit();//ゲームプレイ終了
#endif
    }

    public void OnClickReturnTitle(){
        string text = "タイトルへ戻りますか？";
        string leftButtonText = "タイトルへ";
        string rightButtonText = "オプションへ";
        TitleManager.instance.OptionToDialog(text, leftButtonText, rightButtonText);
    }

    public void OnClickHelp(){
        CloseCurrentSelectedObject();
        keyHelpObject.SetActive(true);
        stateEventId = StateEventId.KeyHelp;
        // KeepSelectButton(0);
        EventSystem.current.SetSelectedGameObject(keyHelpFirstSelect);
        SetCloseButtonNavigation(Generic4DirectState.Front, keyHelpFirstSelect.GetComponent<Button>()); //Front = OnDown
        // previousSelectedObject = keyHelpFirstSelect; // Focus hiro
    }

    private void OnClickHelpClose(){
        CloseCurrentSelectedObject();
        stateEventId = StateEventId.None;
    }


    public void OnClickMemo(){
        CloseCurrentSelectedObject();
        memoObject.SetActive(true);
        stateEventId = StateEventId.Memo;
        // KeepSelectButton(1);
        EventSystem.current.SetSelectedGameObject(memoFirstSelect);
        SetCloseButtonNavigation(Generic4DirectState.Front, memoFirstSelect.GetComponent<Button>()); //Front = OnDown
    }

    private void OnClickMemoClose(){
    }


    /* Option Button */
    public void OnClickOption(){
        CloseCurrentSelectedObject();
        optionObject.SetActive(true);
        stateEventId = StateEventId.Option;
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
        
        PlayerSceneData.languageValue = dropdownLanguage.value;

        // switch (dropdownLanguage.value)
        // {
        //     case 0:
        //         LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[0];
        //         break;
        //     case 1:
        //         LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[1];
        //         break;
        //     case 2:
        //         LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[2];
        //         break;
        // }

        LocalizeUtils.ChangeLocalization(dropdownLanguage.value);

        DropDownCustom dropDownCustom = dropdownDifficulty.GetComponent<DropDownCustom>();
        if(dropDownCustom!=null) dropDownCustom.ChangeLocalization();
        Debug.Log("OnDropDownLanguage() = " + dropdownLanguage.value);
        // SetLanguage(dropdownLanguage.value);
        // previousSelectedObject = dropdownLanguage.GetComponent<GameObject>(); // Focus hiro
    }

    private void SetLanguage(int value){
        switch (value)
        {
            case 0: //日本語
                // PlayerSceneData.languageValue = 0;
                break;
            case 1: //英語
                // PlayerSceneData.languageValue = 1;
                break;
            case 2: //韓国語
                // PlayerSceneData.languageValue = 2;
                break;
            default:
                break;
        }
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
        PlayerSceneData.resolutionValue = dropdownResolution.value;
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
    public void OnDropDownDifficulty(){
        /********************/
        // dropdown.value
        // 0: Story
        // 1: Normal
        // 2: Challenge
        /********************/
        PlayerSceneData.difficultyValue = dropdownDifficulty.value;
        switch (dropdownDifficulty.value)
        {
            case 0:
            // State: Story
                PlayerSceneData.isChallengeMode = false;
                break;
            case 1:
            // State: Normal
                PlayerSceneData.isChallengeMode = false;
                break;
            case 2:
            // State: Challenge
                PlayerSceneData.isChallengeMode = true;
                break;
            default:
                break;
        }
    }
    /* Option Button End */

    // CloseButton
    public bool OnClickClose(){
        switch (stateEventId)
        {
            case StateEventId.KeyHelp:
                // OnClickHelpClose();
                // return true;
                break;
            case StateEventId.Memo:
                break;
            case StateEventId.MemoOpend:
                OnClickMemoClose();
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
            case StateEventId.Memo:
                memoObject.SetActive(false);
                break;
            // case StateEventId.MemoOpend:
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
    private void KeepSelectButton(int index){
        for (int i = 0; i < leftSideButtons.Count; i++)
        {
            ColorBlock colorblock = leftSideButtons[i].colors;
            Color color = colorblock.normalColor;
            if(i==index){
                color.a = 255f;
            }else{
                color.a = 0f;
            }
            colorblock.normalColor = color;
            leftSideButtons[i].colors = colorblock;
        }
    }
}
