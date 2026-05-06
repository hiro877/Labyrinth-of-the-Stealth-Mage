using UnityEngine.UI;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using UnityEngine.Localization.Settings;
using System.Threading.Tasks;
// using Unity.Entities.UniversalDelegates;


public class DropDownCustom : MonoBehaviour
{
    //This is the Dropdown
    private TMP_Dropdown m_Dropdown;
    [SerializeField] private TextMeshProUGUI captionText_1;
    [SerializeField] private TextMeshProUGUI captionText_2;
    // string m_MyString;
    int m_Index;
    // private bool isInit=false;

    //Use these for adding options to the Dropdown List
    TMP_Dropdown.OptionData m_NewData, m_NewData2;
    //The list of messages for the Dropdown
    private List<string> m_Texts = new List<string> { 
        // "ストーリー\n物語を楽しみたい方\nヒント有り",
        // "ノーマル\nパズルに慣れている方\nヒント無し",
        // "チャレンジ\n理不尽を味わいたい方\nデバフ有り"
        "ストーリー",
        "ノーマル",
        "チャレンジ"
        };
    private List<string> m_Texts_child = new List<string> { 
        "物語を楽しみたい方\nヒント有り",
        "パズルに慣れている方\nヒント無し",
        "理不尽を味わいたい方\nデバフ有り"
        };
    private List<string> contents_Texts = new List<string> { 
        "ストーリー\n物語を楽しみたい方\nヒント有り",
        "ノーマル\nパズルに慣れている方\nヒント無し",
        "チャレンジ\n理不尽を味わいたい方\nデバフ有り"
        };
    // [SerializeField] private List<TMP_Dropdown.OptionData> m_Messages;
    List<TMP_Dropdown.OptionData> m_Messages = new List<TMP_Dropdown.OptionData>();

    private void Start() {
        // Debug.Log("Start()");
        m_Dropdown = GetComponent<TMP_Dropdown>();
        m_Dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        SetText();
        // m_Dropdown.interactable  = false;
    }

    private void OnEnable() {
        /*
            Start()->SetText()内でInitSet()を行った後、DropDownのUIの処理が走るため
            m_Dropdown.captionTextに２重のTextが入れられてしまう。
            どうやらOnEnable()はDropDownの後の処理みたいなのでここで初期化をもう一度行う。
            ※続き
            OnEnable()の後にStart()が呼ばれているため、何で上手くいっているか分からない。
            今後不具合が起きた場合はUpdate()の中で１度処理する方が良いかもしれない。
        */
        // Debug.Log("OnEnable");
        InitSet(PlayerSceneData.difficultyValue);
        // isInit=true;
    }

    private void OnDropdownValueChanged(int index)
    {
        // Debug.Log("OnDropdownValueChanged()");
        // LabelにTextを追加する
        // TextMeshProUGUI textMeshProUGUI = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        // if (textMeshProUGUI != null) textMeshProUGUI.text = m_Texts[index];
        if (captionText_1 != null) captionText_1.text = m_Texts[index];

        // Labelの子オブジェクトであるLabelにTextを追加する
        // textMeshProUGUI = transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
        // if (textMeshProUGUI != null) textMeshProUGUI.text = m_Texts_child[index];
        if (captionText_2 != null) captionText_2.text = m_Texts_child[index];

    }

    private void InitSet(int index){

        // LabelにTextを追加する
        // TextMeshProUGUI textMeshProUGUI = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        // if (textMeshProUGUI != null) textMeshProUGUI.text = m_Texts[index];
        if (captionText_1 != null) captionText_1.text = m_Texts[index];

        // Labelの子オブジェクトであるLabelにTextを追加する
        // textMeshProUGUI = transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
        // if (textMeshProUGUI != null) textMeshProUGUI.text = m_Texts_child[index];
        if (captionText_2 != null) captionText_2.text = m_Texts_child[index];

    }

    // void Start()
    // {
    //     //Fetch the Dropdown GameObject the script is attached to
    //     m_Dropdown = GetComponent<TMP_Dropdown>();
    //     //Clear the old options of the Dropdown menu
    //     // m_Dropdown.ClearOptions();

    //     // //Create a new option for the Dropdown menu which reads "Option 1" and add to messages List
    //     // m_NewData = new TMP_Dropdown.OptionData();
    //     // m_NewData.text = "Option 1\naiuto\n245";
    //     // m_Messages.Add(m_NewData);

    //     // //Create a new option for the Dropdown menu which reads "Option 2" and add to messages List
    //     // m_NewData2 = new TMP_Dropdown.OptionData();
    //     // m_NewData2.text = "Option 2\naiuto\n245";
    //     // m_Messages.Add(m_NewData2);

    //     foreach (string text in m_Texts)
    //     {
    //         m_NewData = new TMP_Dropdown.OptionData();
    //         m_NewData.text = text;
    //         m_Messages.Add(m_NewData);      
    //     }

    //     //Take each entry in the message List
    //     foreach (TMP_Dropdown.OptionData message in m_Messages)
    //     {
    //         //Add each entry to the Dropdown
    //         m_Dropdown.options.Add(message);
    //         //Make the index equal to the total number of entries
    //         m_Index = m_Messages.Count - 1;
    //     }
    //     // m_Dropdown.value = 0;
    //     m_Dropdown.captionText.SetText(m_Dropdown.options[m_Dropdown.value].text);
    //     m_Dropdown.value = PlayerSceneData.difficultyValue;
    // }

    private void SetText(){
        // StringTable _stringTable = new LocalizedStringTable {TableReference = "MenuStringTable"}.GetTable();
        // // slateMessage.text = _stringTable.GetEntry(Key).GetLocalizedString();
        // m_Texts[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA1").GetLocalizedString();
        // m_Texts_child[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA2").GetLocalizedString();
        // contents_Texts[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA3").GetLocalizedString();
        // ChangeLocalization();
        foreach (string text in contents_Texts)
        {
            m_NewData = new TMP_Dropdown.OptionData();
            m_NewData.text = text;
            m_Messages.Add(m_NewData);
            // Debug.Log(text);
        }
        //Take each entry in the message List
        foreach (TMP_Dropdown.OptionData message in m_Messages)
        {
            //Add each entry to the Dropdown
            m_Dropdown.options.Add(message);
            //Make the index equal to the total number of entries
            m_Index = m_Messages.Count - 1;
        }
        // m_Dropdown.value = 0;
        m_Dropdown.captionText.SetText(m_Dropdown.options[m_Dropdown.value].text);
        InitSet(PlayerSceneData.difficultyValue);   //Stageの時OnEnableが呼ばれないためここで初期化
        m_Dropdown.value = PlayerSceneData.difficultyValue;
    }

    public void ChangeLocalization(){
        Debug.Log("ChangeLocalization");
        // LocalizationSettings.StringDatabase.ReleaseTable("MenuStringTable");
        StringTable _stringTable = new LocalizedStringTable {TableReference = "MenuStringTable"}.GetTable();
        // var _stringTable = await LocalizationSettings.StringDatabase.GetTableAsync(targetTableName).Task;

        // slateMessage.text = _stringTable.GetEntry(Key).GetLocalizedString();
        m_Texts[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA1").GetLocalizedString();
        m_Texts_child[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA2").GetLocalizedString();
        contents_Texts[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA3").GetLocalizedString();
        m_Texts[1]=_stringTable.GetEntry("OptionaDifficultyTextValueB1").GetLocalizedString();
        m_Texts_child[1]=_stringTable.GetEntry("OptionaDifficultyTextValueB2").GetLocalizedString();
        contents_Texts[1]=_stringTable.GetEntry("OptionaDifficultyTextValueB3").GetLocalizedString();
        m_Texts[2]=_stringTable.GetEntry("OptionaDifficultyTextValueC1").GetLocalizedString();
        m_Texts_child[2]=_stringTable.GetEntry("OptionaDifficultyTextValueC2").GetLocalizedString();
        contents_Texts[2]=_stringTable.GetEntry("OptionaDifficultyTextValueC3").GetLocalizedString();

        // Debug.Log(m_Texts[0] + m_Texts[1] + m_Texts[2]);
        // Debug.Log(m_Texts_child[0] + m_Texts_child[1] + m_Texts_child[2]);
        // Debug.Log(contents_Texts[0] + contents_Texts[1] + contents_Texts[2]);
        InitSet(PlayerSceneData.difficultyValue);
        // SetText();
        int i = 0;
        foreach (var option in m_Dropdown.options)
        {
            option.text = contents_Texts[i];
            i++;
        }
        
    }

    public void SetLanguage(){
        StringTable _stringTable = new LocalizedStringTable {TableReference = "MenuStringTable"}.GetTable();
        // var _stringTable = await LocalizationSettings.StringDatabase.GetTableAsync(targetTableName).Task;

        // slateMessage.text = _stringTable.GetEntry(Key).GetLocalizedString();
        m_Texts[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA1").GetLocalizedString();
        m_Texts_child[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA2").GetLocalizedString();
        contents_Texts[0]=_stringTable.GetEntry("OptionaDifficultyTextValueA3").GetLocalizedString();
        m_Texts[1]=_stringTable.GetEntry("OptionaDifficultyTextValueB1").GetLocalizedString();
        m_Texts_child[1]=_stringTable.GetEntry("OptionaDifficultyTextValueB2").GetLocalizedString();
        contents_Texts[1]=_stringTable.GetEntry("OptionaDifficultyTextValueB3").GetLocalizedString();
        m_Texts[2]=_stringTable.GetEntry("OptionaDifficultyTextValueC1").GetLocalizedString();
        m_Texts_child[2]=_stringTable.GetEntry("OptionaDifficultyTextValueC2").GetLocalizedString();
        contents_Texts[2]=_stringTable.GetEntry("OptionaDifficultyTextValueC3").GetLocalizedString();
    }
}
