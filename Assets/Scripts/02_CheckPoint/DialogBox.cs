using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogBox : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private Transform dialogPanelTransform;
    // For DialogBox2
    public void SetUp(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        // メインのテキストにtextを入れる
        dialogPanelTransform.GetChild(0).GetComponent<TextMeshProUGUI>().text = text;
 
        // 左ボタンのテキストにleftButtonTextを入れる
        dialogPanelTransform.GetChild(1).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = leftButtonText;
 
        // 右ボタンのテキストにrightButtonTextを入れる
        dialogPanelTransform.GetChild(1).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = rightButtonText;
 
        // 左ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(1).GetChild(0).GetComponent<Button>().onClick.AddListener(leftButtonAction);
 
        // 右ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(1).GetChild(1).GetComponent<Button>().onClick.AddListener(rightButtonAction);
        dialogPanelTransform.GetChild(1).GetChild(1).GetComponent<Button>().Select();

        // CloseボタンのOnClickにメソッドを入れる
        closeButton.onClick.AddListener(closeButtonAction);
    }
    // For DialogBox1
    public void SetUp(string text, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction)
    {
        // メインのテキストにtextを入れる
        transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = text;
 
        // 左ボタンのテキストにleftButtonTextを入れる
        transform.GetChild(1).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = leftButtonText;
 
        // 右ボタンのテキストにrightButtonTextを入れる
        transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = rightButtonText;
 
        // 左ボタンのOnClickにメソッドを入れる
        transform.GetChild(1).GetChild(0).GetComponent<Button>().onClick.AddListener(leftButtonAction);
 
        // 右ボタンのOnClickにメソッドを入れる
        transform.GetChild(1).GetChild(1).GetComponent<Button>().onClick.AddListener(rightButtonAction);
        transform.GetChild(1).GetChild(1).GetComponent<Button>().Select();
    }
    // For ImageDialogBox
    public void SetUp(string leftButtonText, string rightButtonText, Sprite sprite, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        // メインのImageにspriteを入れる
        this.transform.GetChild(0).GetComponent<Image>().sprite = sprite;
 
        // 左ボタンのテキストにleftButtonTextを入れる
        dialogPanelTransform.GetChild(0).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = leftButtonText;
 
        // 右ボタンのテキストにrightButtonTextを入れる
        dialogPanelTransform.GetChild(0).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = rightButtonText;
 
        // 左ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(0).GetChild(0).GetComponent<Button>().onClick.AddListener(leftButtonAction);
 
        // 右ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(0).GetChild(1).GetComponent<Button>().onClick.AddListener(rightButtonAction);
        dialogPanelTransform.GetChild(0).GetChild(1).GetComponent<Button>().Select();

        // CloseボタンのOnClickにメソッドを入れる
        closeButton.onClick.AddListener(closeButtonAction);
        Canvas.ForceUpdateCanvases();
    }
    // For ImageTextDialogBox
    public void SetUp(string title, string text, string leftButtonText, string rightButtonText, Sprite sprite, Vector2 imageAnchoredPos, 
        Vector2 textSizeDelta, Vector2 textAnchoredPos, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        // メインのテキストにtextを入れる
        dialogPanelTransform.GetChild(0).GetComponent<TextMeshProUGUI>().text = title;
        // メインのImageにspriteを入れる
        if(sprite != null)
        {
            Image image = dialogPanelTransform.GetChild(1).GetComponent<Image>();
            image.sprite = sprite;
            image.rectTransform.anchoredPosition = imageAnchoredPos;    // x and y cordinate
            // dialogPanelTransform.GetChild(1).GetComponent<Image>().sprite = sprite;
        }
        // Image image = dialogPanelTransform.GetChild(1).GetComponent<Image>();
        // image.sprite = sprite;
        // image.rectTransform.anchoredPosition = imageAnchoredPos;    // x and y cordinate
        // dialogPanelTransform.GetChild(1).GetComponent<Image>().sprite = sprite;

        // メインのテキストにtextを入れる
        TextMeshProUGUI mainText = dialogPanelTransform.GetChild(2).GetComponent<TextMeshProUGUI>();
        mainText.text = text;
        mainText.rectTransform.sizeDelta = textSizeDelta;           // width and height
        mainText.rectTransform.anchoredPosition = textAnchoredPos;  // x and y cordinate


 
        // 左ボタンのテキストにleftButtonTextを入れる
        dialogPanelTransform.GetChild(3).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = leftButtonText;
 
        // 右ボタンのテキストにrightButtonTextを入れる
        dialogPanelTransform.GetChild(3).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = rightButtonText;
 
        // 左ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(3).GetChild(0).GetComponent<Button>().onClick.AddListener(leftButtonAction);
 
        // 右ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(3).GetChild(1).GetComponent<Button>().onClick.AddListener(rightButtonAction);
        dialogPanelTransform.GetChild(3).GetChild(1).GetComponent<Button>().Select();

        // CloseボタンのOnClickにメソッドを入れる
        closeButton.onClick.AddListener(closeButtonAction);
        Canvas.ForceUpdateCanvases();
    }

    // For Diary
    public void SetUp(int contentNum, UnityEngine.Events.UnityAction closeButtonAction)
    {
        // // メインのテキストにtextを入れる
        // dialogPanelTransform.GetChild(0).GetComponent<TextMeshProUGUI>().text = title;
        // // メインのImageにspriteを入れる
        // dialogPanelTransform.GetChild(1).GetComponent<Image>().sprite = sprite;
        //  if(moveImageY!=0f) dialogPanelTransform.GetChild(1).GetComponent<Image>().transform.position += new Vector3(0f, moveImageY, 0f);

        // // メインのテキストにtextを入れる
        // dialogPanelTransform.GetChild(2).GetComponent<TextMeshProUGUI>().text = text;
 
        // // 左ボタンのテキストにleftButtonTextを入れる
        // dialogPanelTransform.GetChild(3).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = leftButtonText;
 
        // // 右ボタンのテキストにrightButtonTextを入れる
        // dialogPanelTransform.GetChild(3).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = rightButtonText;
 
        // // 左ボタンのOnClickにメソッドを入れる
        // dialogPanelTransform.GetChild(3).GetChild(0).GetComponent<Button>().onClick.AddListener(leftButtonAction);
 
        // // 右ボタンのOnClickにメソッドを入れる
        // dialogPanelTransform.GetChild(3).GetChild(1).GetComponent<Button>().onClick.AddListener(rightButtonAction);
        // dialogPanelTransform.GetChild(3).GetChild(1).GetComponent<Button>().Select();

        // メインのテキストにtextを入れる
        // dialogPanelTransform.GetChild(0).GetComponent<MyScrollViewDiaryContent>().Init(contentNum);

        // CloseボタンのOnClickにメソッドを入れる
        closeButton.onClick.AddListener(closeButtonAction);
        Canvas.ForceUpdateCanvases();
        // dialogPanelTransform.GetChild(0).GetComponent<MyScrollViewDiaryContent>().Init(contentNum);
    }
    // For SelectStageDialog
    public void SetUp(UnityEngine.Events.UnityAction closeButtonAction)
    {
 

 
        // Content内の左上（Stage1-A）を選択する
        // Debug.Log(dialogPanelTransform.GetChild(0).GetChild(0).GetChild(0).GetChild(0).GetChild(0));
        int stageId=StageNameToNumber(PlayerSceneData.selectStageName);
        dialogPanelTransform.GetChild(0).GetChild(0).GetChild(0).GetChild(0).GetChild(stageId).GetComponent<Button>().Select();

        // CloseボタンのOnClickにメソッドを入れる
        closeButton.onClick.AddListener(closeButtonAction);
        Canvas.ForceUpdateCanvases();
    }
    // For StreamDialog
    public void SetUp(string text1, string text2, string leftButtonText, string rightButtonText, UnityEngine.Events.UnityAction leftButtonAction, UnityEngine.Events.UnityAction rightButtonAction, UnityEngine.Events.UnityAction closeButtonAction)
    {
        // メインのテキストにtextを入れる
        dialogPanelTransform.GetChild(0).GetComponent<TextMeshProUGUI>().text = text1;
        dialogPanelTransform.GetChild(1).GetComponent<TextMeshProUGUI>().text = text2;
 
        // 左ボタンのテキストにleftButtonTextを入れる
        dialogPanelTransform.GetChild(2).GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = leftButtonText;
 
        // 右ボタンのテキストにrightButtonTextを入れる
        dialogPanelTransform.GetChild(2).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = rightButtonText;
 
        // 左ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(2).GetChild(0).GetComponent<Button>().onClick.AddListener(leftButtonAction);
 
        // 右ボタンのOnClickにメソッドを入れる
        dialogPanelTransform.GetChild(2).GetChild(1).GetComponent<Button>().onClick.AddListener(rightButtonAction);
        dialogPanelTransform.GetChild(2).GetChild(1).GetComponent<Button>().Select();

        // CloseボタンのOnClickにメソッドを入れる
        closeButton.onClick.AddListener(closeButtonAction);
    }

    private int StageNameToNumber(string satageName){
        int stageId=0;
        switch (satageName)
        {
            case "STAGE1-A":
                stageId = 0;
                break;
            case "STAGE1-B":
                stageId = 1;
                break;
            case "STAGE1-C":
                stageId = 2;
                break;
            case "STAGE2-A":
                stageId = 3;
                break;
            case "STAGE2-B":
                stageId = 4;
                break;
            case "STAGE2-C":
                stageId = 5;
                break;
            case "STAGE3-A":
                stageId = 6;
                break;
            case "STAGE3-B":
                stageId = 7;
                break;
            case "STAGE3-C":
                stageId = 8;
                break;
            case "STAGE4-A":
                stageId = 9;
                break;
            case "STAGE4-B":
                stageId = 10;
                break;
            case "STAGE4-C":
                stageId = 11;
                break;
            case "STAGE5-A":
                stageId = 12;
                break;
            case "STAGE5-B":
                stageId = 13;
                break;
            case "STAGE5-C":
                stageId = 14;
                break;
            case "STAGE6-A":
                stageId = 15;
                break;
            case "STAGE6-B":
                stageId = 16;
                break;
            case "STAGE6-C":
                stageId = 17;
                break;
            case "STAGE7-A":
                stageId = 18;
                break;
            case "STAGE7-B":
                stageId = 19;
                break;
            case "STAGE7-C":
                stageId = 20;
                break;
            case "STAGES-A":
                stageId = 21;
                break;
            case "STAGES-B":
                stageId = 22;
                break;
            case "STAGES-C":
                stageId = 23;
                break;
            default:
                break;
        }
        return stageId;
    }
}