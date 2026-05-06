using UnityEngine;
using UnityEngine.EventSystems;
// using NatSuite.Sharing;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using Hiro877.Utils;
using System; //DateTimeを使用する為追加。
using System.Text;
using Hiro877.SaveLoad;


public class SaveLoadCanvasCP : MonoBehaviour
{    private enum StateEventId
    {
        Save,
        Load,
        None

    }
    [SerializeField] private Button firstSelectButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject[] saveLoadCanvasObjects;

    /* Gameobjects For Each Menu Buttons */
    [SerializeField] private GameObject saveObject;
    // [SerializeField] private GameObject loadObject;
    /* firstselect For Each Menu Buttons */
    [SerializeField] private GameObject saveLoadFirstSelect;
    // [SerializeField] private GameObject loadFirstSelect;

    private StateEventId stateEventId = StateEventId.None;
    // private Button firstSelectButton;
    /* Buttons In Left side */
    [SerializeField] private List<Button> leftSideButtons;
    [SerializeField] private Transform transSaveLoadContent;
    private List<Text> textSaveLoadContents = new List<Text>{null, null, null, null, null, null, null, null, null, null};
    private int saveNum_;

    private void Start() {
        // Debug.Log("MenuCanvasCP: Start()");
        // firstSelectButton = firstSelect.GetComponent<Button>();
        // saveLoadCanvasObjects = new GameObject[transform.childCount];

        // for (int i = 0; i < transform.childCount; i++)
        // {
        //     saveLoadCanvasObjects[i] = transform.GetChild(i).gameObject;
        // }

        // AudioManager.ConfigData loaddata;
        // binarySaveLoad.eResult eresult = binarySaveLoad.Load("configData", out loaddata);

        // Debug.Log(textSaveLoadContents.Count);
        for (int i = 0; i < textSaveLoadContents.Count; ++i)
        {
            // Debug.Log(transSaveLoadContent.GetChild(i));
            // Debug.Log(transSaveLoadContent.GetChild(i).GetChild(0));
            // Debug.Log(transSaveLoadContent.GetChild(i).GetChild(0).GetComponent<Text>());
            // Debug.Log(transSaveLoadContent.GetChild(i).GetChild(0).GetComponent<Text>().text);
            textSaveLoadContents[i] = transSaveLoadContent.GetChild(i).GetChild(0).GetComponent<Text>();
            // if(eresult == binarySaveLoad.eResult.Success) textSaveLoadContents[i].text = loaddata.textSaveLoadContents[i];
            // Debug.Log(transSaveLoadContent.GetChild(i));
            textSaveLoadContents[i].text = GameUtils.LoadSaveLoadContentText(i);
        }
        
        // EventSystem.current.SetSelectedGameObject(firstSelect);
        firstSelectButton.Select();
        // OnClickSave();
    }

    public void SetFirstSelectButton(){
        if(firstSelectButton == null) return;
        // EventSystem.current.SetSelectedGameObject(null);
        firstSelectButton.Select();
        stateEventId = StateEventId.Save;
        // OnClickOption();
    }
    public void SetSelectLoadContent(){
        // Debug.Log("11111111111111111111");
        if(saveLoadFirstSelect == null) return;
        // Debug.Log("2222222222222222222");

        EventSystem.current.SetSelectedGameObject(saveLoadFirstSelect);
        stateEventId = StateEventId.Load;
        // OnClickOption();
    }
    /*
        Menu Button Functions
        - Quit Game
        - Save
        - Load
    */

    public void OnClickQuitGame(){
        string text = "タイトルへ戻りますか？";
        string leftButtonText = "タイトルへ";
        string rightButtonText = "オプションへ";
        CheckPointManager.instance.SaveLoadToDialog(text, leftButtonText, rightButtonText);
        // CheckPointManager.instance.ShowDialog(text, leftButtonText, rightButtonText, CheckPointManager.instance.QuitGame, null);
        // CheckPointManager.instance.SettingToDialog();

    }

    public void OnClickSave(){
        // CloseCurrentSelectedObject();
        // saveObject.SetActive(true);
        stateEventId = StateEventId.Save;
        EventSystem.current.SetSelectedGameObject(saveLoadFirstSelect);
        // SetCloseButtonNavigation(Generic4DirectState.Front, saveFirstSelect.GetComponent<Button>()); //Front = OnDown
    }

    private void OnClickSaveClose(){
        // CloseCurrentSelectedObject();
        stateEventId = StateEventId.None;
    }


    public void OnClickLoad(){
        // CloseCurrentSelectedObject();
        // loadObject.SetActive(true);
        stateEventId = StateEventId.Load;
        // KeepSelectButton(1);
        EventSystem.current.SetSelectedGameObject(saveLoadFirstSelect);
        // SetCloseButtonNavigation(Generic4DirectState.Front, loadFirstSelect.GetComponent<Button>()); //Front = OnDown
    }

    private void OnClickLoadClose(){

    }


    /* Option Button */

    public void OnClickSelectedBox(GameObject selected){
        EventSystem.current.SetSelectedGameObject(selected);
    }


    // CloseButton
    public bool OnClickClose(){
        switch (stateEventId)
        {
            case StateEventId.Save:
                // OnClickHelpClose();
                // return true;
                break;
            case StateEventId.Load:
                break;
            default:
                break;
        }
        return false;
    }

    //
    // private void CloseCurrentSelectedObject(){
    //     switch (stateEventId)
    //     {
    //         case StateEventId.Save:
    //             // saveObject.SetActive(false);
    //             break;
    //         case StateEventId.Load:
    //             // loadObject.SetActive(false);
    //             break;
    //         default:
    //             break;
    //     }
    // }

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

    public void OnClickSaveLoadContent(int contentNum){
        // stateEventId = StateEventId.Save;
        // EventSystem.current.SetSelectedGameObject(saveFirstSelect);
        switch (stateEventId)
        {
            case StateEventId.Save:
                OnClickSaveContent(contentNum);
                break;
            case StateEventId.Load:
                OnClickLoadContent(contentNum);
                break;
            default:
                break;
        }
    }

    private void OnClickSaveContent(int saveNum){

        if(textSaveLoadContents[saveNum] == null) return;
        string text = "このデータに上書きをセーブしますか";
        string leftButtonText = "セーブする";
        string rightButtonText = "セーブしない";
        saveNum_ = saveNum;
        CheckPointManager.instance.SaveLoadToDialog(text, leftButtonText, rightButtonText, SaveContent);


        // DateTime TodayNow = DateTime.Now;
        // StringBuilder sb = new StringBuilder();
        // sb.AppendLine(PlayerSceneData.levelText+" 　"+PlayerSceneData.savePointText);
        // sb.AppendLine(TodayNow.Year.ToString() + "/" + TodayNow.Month.ToString() + "/" + TodayNow.Day.ToString() + "/");

        // textSaveLoadContents[saveNum].text = sb.ToString();
        // CheckPointManager.instance.Save(saveNum, sb.ToString());
    }
    private void SaveContent(){
        // From OnClickSaveContent
        Debug.Log("SaveContent");

        if(textSaveLoadContents[saveNum_] == null) return;
        Debug.Log("SaveContentSaveContentSaveContent");
        DateTime TodayNow = DateTime.Now;
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(PlayerSceneData.levelText+" 　"+PlayerSceneData.savePointText);
        sb.AppendLine(TodayNow.Year.ToString() + "/" + TodayNow.Month.ToString() + "/" + TodayNow.Day.ToString() + "/");

        textSaveLoadContents[saveNum_].text = sb.ToString();
        CheckPointManager.instance.Save(saveNum_, sb.ToString());
    }
    private void OnClickLoadContent(int saveNum){
        if(textSaveLoadContents[saveNum] == null) return;

        CheckPointManager.instance.Load(saveNum.ToString());
    }

    public void OnClickLoadContentInTitle(string strNumber){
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

            TitleManager.instance.LoadSceneFromContinue();
        } else {
            Debug.Log("Load Fault");
        }
    }

    // Original Variables
    // public enum eTest
    // {
    //     No0,
    //     No1,
    //     No2,
    // }
    /* Save / Load */
    // [System.Serializable]
    // public class SaveData
    // {
    //     /********************/
    //     // Original Variables
    //     // public int      ID;
    //     // public string   Message;
    //     // public bool     Flag;
    //     // public eTest    Test;
    //     // public int[]    Stage;
    //     // public Dictionary<string, int> Dic;
    //     /********************/
    //     /********************/
    //     // Class PlayerSceneData
    //     public string name = "";
    //     // public Vector3 position = Vector3.zero;
    //     public float[] position = new float[3];
    //     /* Menu Option Data */
    //     // public int resolutionValue = 2;
    //     public int difficultyValue = 0;
    //     public bool isChallengeMode = false;
    //     // public float bgmVolume = 0.5f;
    //     // public float seVolume = 0.5f;
    //     /* Menu Option Data End */

    //     /* Clear Scene Data */
    //     public List<int> clearedSceneIndex;
    //     public List<List<bool>> isClearedSceneList;
    //     /* Menu Option Data End */

    //     /********************/
    // }
    // /* Save Load Function*/
    // private void Save(string strNumber){

    //     SaveData savedata = new SaveData()
    //     {
    //         /***** Original Variables *****/
    //         // ID = 10,
    //         // Message = "SaveData",
    //         // Flag = true,
    //         // Test = eTest.No1,
    //         // Stage = new int[] { 1,2,3,4,5 },
    //         // Dic = new Dictionary<string, int>() { {"abc", 1}, {"def", 2}, {"ghi", 3}, },
    //         /******************************/
    //         // position = PlayerSceneData.position,
    //         position = new float[3] { PlayerSceneData.position.x, PlayerSceneData.position.y, PlayerSceneData.position.z},
    //         // resolutionValue = PlayerSceneData.resolutionValue,
    //         difficultyValue = PlayerSceneData.difficultyValue,
    //         isChallengeMode = PlayerSceneData.isChallengeMode,
    //         // bgmVolume = PlayerSceneData.bgmVolume,
    //         // seVolume = PlayerSceneData.seVolume,
    //         clearedSceneIndex = PlayerSceneData.clearedSceneIndex,
    //         isClearedSceneList = PlayerSceneData.isClearedSceneList,
    //     };

    //     /* Save Load */
    //     // dataPath.SetText(Path.Combine(Application.persistentDataPath, "savedata"));
    //     // binarySaveLoad.IsZipArchive = true;
    //     // binarySaveLoad.IsSimpleEncryption = true;
    //     // binarySaveLoad.UserEncrypt = (data) => { for (int i = 0; i < data.Length; i++) data[i] += 1; };
    //     // binarySaveLoad.UserDecrypt = (data) => { for (int i = 0; i < data.Length; i++) data[i] -= 1; };

    //     binarySaveLoad.IsSimpleEncryption = true;
    //     binarySaveLoad.Save("savedata"+strNumber, savedata);

    //     CheckPointManager.instance.SaveData();
    //     AudioManager.ConfigData configData = new AudioManager.ConfigData(){
    //         resolutionValue = PlayerSceneData.resolutionValue,
    //         bgmVolume = PlayerSceneData.bgmVolume,
    //         seVolume = PlayerSceneData.seVolume,
    //     };
    // }
    // private void Load(string strNumber){
    //     binarySaveLoad.IsSimpleEncryption = true;
    //     SaveData loaddata;
    //     binarySaveLoad.eResult eresult = binarySaveLoad.Load("savedata"+strNumber, out loaddata);
    //     // float bgmVolume;
    //     // float seVolume;
    //     if(eresult == binarySaveLoad.eResult.Success){
    //         Debug.Log("Load Success");
    //         // PlayerSceneData.position = loaddata.position;
    //         PlayerSceneData.position = new Vector3(loaddata.position[0], loaddata.position[1], loaddata.position[2]);
    //         PlayerSceneData.difficultyValue = loaddata.difficultyValue;
    //         PlayerSceneData.isChallengeMode = loaddata.isChallengeMode;
    //         PlayerSceneData.clearedSceneIndex = loaddata.clearedSceneIndex;
    //         PlayerSceneData.isClearedSceneList = loaddata.isClearedSceneList;
    //         CheckPointManager.instance.Load("CheckPoint");
    //     } else {
    //         Debug.Log("Load Fault");
    //     }
    // }
}

// public static class PlayerSceneData
// {
//     /* Param: direction */
//     //     public enum AnimState
//     // {
//     //     Front,
//     //     Back,
//     //     Left,
//     //     Right,
//     //     Wait
//     // }
//     /********************/
//     public static string name = "";
//     public static Vector3 position = Vector3.zero;
//     // public static Player.AnimState direction = 0;
//     /* Option Data */
//     public static int resolutionValue = 2;
//     public static int difficultyValue = 0;
//     public static bool isChallengeMode = false;
//     public static float bgmVolume = 0.5f;
//     public static float seVolume = 0.5f;
//     /* Option Data End */
//     public static List<int> clearedSceneIndex = null;
//     public static List<List<bool>> isClearedSceneList = new List<List<bool>>(){
//         new List<bool>(){false, false, false},
//         new List<bool>(){false, false, false},
//         new List<bool>(){false, false, false},
//         new List<bool>(){false, false, false},
//         new List<bool>(){false, false, false},
//         };

// }
