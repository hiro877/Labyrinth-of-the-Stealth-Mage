using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.InputSystem;

public class MyScrollViewContent : MonoBehaviour
{
    [SerializeField] private float viewSize=1;
    // [SerializeField] private int firstSelectNum=5;
    private int firstSelectNum=0;
    private ScrollRect scrollRect;
    private float verticalMovementAmount = 0;
    private GameObject previousSelectedObject=null;
    private float scrollViewBoaderUp=0;
    // private float firstVerticalNormalizedPosition;
    // [SerializeField] private GameObject firstSelect;
    // private List<GameObject> contents = new List<GameObject>{null, null, null, null, null, null, null, null, null, null};
    // public int currentContentNumDiff{get; private set;} = 0;
    private int scrollNum=0;


    public void Init(int contentNum){
        Debug.Log("INITT()");
        // Init() -> Start()
        // firstVerticalNormalizedPosition = contentNum;
        // firstselect
        // EventSystem.current.SetSelectedGameObject(this.transform.GetChild(0).GetChild(0).GetChild(contentNum).GetComponent<GameObject>());
        this.transform.GetChild(0).GetChild(0).GetChild(contentNum).GetComponent<Button>().Select();

        // currentContentNumDiff=contentNum;
        // firstSelectNum=contentNum;
    }

    // private void OnEnable() {
    //     Debug.Log("OnEnable 66666666666");
    //     // scrollNum = PlayerSceneData.scrolledPos;
    //     // SetScrollPos();
    //     // PlayerSceneData.scrolledPos = 0;
    // }

    private void OnDisable() {
        // Debug.Log("onDisable 66666666666");
        // Debug.Log(scrollRect.verticalNormalizedPosition);
        PlayerSceneData.scrolledPos = scrollNum;
#if UNITY_IOS || UNITY_ANDROID
        CheckPonterScrolledNum();
#endif
    }

    private void Start() {
        // Debug.Log("Start()");
        scrollRect = this.gameObject.GetComponent<ScrollRect>();
        verticalMovementAmount = 1 / (6 - viewSize); //【 １ ÷（ 要素の行数 - 表示可能な要素の数）】→【 １÷見えない範囲にある要素の数 】
        scrollViewBoaderUp = (Screen.height * 900) / 1080;
        // Debug.Log(verticalMovementAmount);
        // Debug.Log("Start()");
        // firstVerticalNormalizedPosition = scrollRect.verticalNormalizedPosition - firstSelectNum*verticalMovementAmount;
        // SetFirstSelectContent();

        // Debug.Log(verticalMovementAmount);

        // SetScrollPos
        scrollNum = PlayerSceneData.scrolledPos;
        SetScrollPos();
        PlayerSceneData.scrolledPos = 0;
    }

    void Update()
    {
        // if(EventSystem.current.currentSelectedGameObject != this.gameObject) return;
        if(!this.gameObject.activeSelf) return;
        // if(EventSystem.current.currentSelectedGameObject.name != "SLC") return;
        // Debug.Log(scrollRect.verticalNormalizedPosition);

        if(EventSystem.current.currentSelectedGameObject != null)
        {
            if(EventSystem.current.currentSelectedGameObject == previousSelectedObject) return;
            previousSelectedObject = EventSystem.current.currentSelectedGameObject;
            float verticalInput = GetVerticalInput();
            // Debug.Log(EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>().position.y);
            if( EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>().position.y <= -3 )
            {
                if(verticalInput < -0.1f){
                    if(scrollNum == viewSize) return;
                    scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition - verticalMovementAmount;
                    scrollNum++;
                    // currentContentNumDiff--;
                }
                else{
                    // do nohing
                }
            }
            else if( EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>().position.y >= 5 ) // scrollViewBoaderUp=900
            {
                if(verticalInput > 0.1f){
                    scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition + verticalMovementAmount;
                    scrollNum--;
                    // currentContentNumDiff++;
                }
                else{
                    // do nohing
                }
            }
            else{
                // do nothing
            }
        }
        // Debug.Log(scrollNum);

    }

    private float GetVerticalInput()
    {
        float verticalInput = 0f;

        if(Keyboard.current != null)
        {
            if(Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed) verticalInput += 1f;
            if(Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed) verticalInput -= 1f;
        }

        if(Gamepad.current != null)
        {
            float dpadY = Gamepad.current.dpad.ReadValue().y;
            float stickY = Gamepad.current.leftStick.ReadValue().y;
            verticalInput += Mathf.Abs(dpadY) >= Mathf.Abs(stickY) ? dpadY : stickY;
        }

        return Mathf.Clamp(verticalInput, -1f, 1f);
    }

    public int GetScrollNum(){
        return scrollNum;
    }

    public void SetScrollPos(){
        // scrollNum = PlayerSceneData.scrolledPos;
        
        if(scrollNum > 0){
            scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition - scrollNum * verticalMovementAmount;
        }
        // else if(scrollNum < 0){
        //     scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition + scrollNum * verticalMovementAmount;
        // }
        else{
            //  do nothing
        }
        // PlayerSceneData.scrolledPos = 0;
    }

    // private void OnEnable() {
    //     if(scrollRect==null) return;
    //     // Debug.Log("OnEnable()");
    //     // EventSystem.current.SetSelectedGameObject(firstSelect);
    //     SetFirstSelectContent();
    // }

    // private void SetFirstSelectContent(){
    //     // if(firstSelectNum < viewSize){

    //     // }
    //     // else{
    //     //     float quotient = firstSelectNum / viewSize;
    //     //     float remainder = firstSelectNum % viewSize;
    //     // }

    //     // scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition + 3*verticalMovementAmount;
    //     scrollRect.verticalNormalizedPosition = firstVerticalNormalizedPosition;
    //     // Debug.Log(EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>().position.y);
    // }

    private void CheckPonterScrolledNum(){
        if(scrollRect.verticalNormalizedPosition >= 1){
            PlayerSceneData.scrolledPos = 0;
        }
        else if(scrollRect.verticalNormalizedPosition >= (1-verticalMovementAmount)){
            PlayerSceneData.scrolledPos = 1;
        }
        else if(scrollRect.verticalNormalizedPosition >= (1-2*verticalMovementAmount)){
            PlayerSceneData.scrolledPos = 2;
        }
        else if(scrollRect.verticalNormalizedPosition >= (1-3*verticalMovementAmount)){
            PlayerSceneData.scrolledPos = 3;
        }
        else{
            PlayerSceneData.scrolledPos = 3;
        }
    }
}
