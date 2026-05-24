using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System;
using UnityEngine.EventSystems;
public class DropDownController : MonoBehaviour
{
	private ScrollRect scrollRect;
    [SerializeField] private TMP_Dropdown dropdown;

    private float verticalMovementAmount = 0;
    private float minmaxBoarder = 0;
    // private bool isWaitingInput=true;

	public void Awake()
	{
		scrollRect = this.gameObject.GetComponent<ScrollRect>();
        // dropdown = this.gameObject.GetComponent<TMP_Dropdown>();
	}

	public void Start()
	{

        verticalMovementAmount = 1 / (scrollRect.content.childCount - 2f);
        minmaxBoarder = verticalMovementAmount  / 2 ;
        // Debug.Log(dropdown.value);
        // Debug.Log(dropdown.value * verticalMovementAmount);
        scrollRect.verticalNormalizedPosition = 1f - dropdown.value*verticalMovementAmount;
        // WaitForInput();
        // // Debug.Log(dropdown);
        // // Debug.Log(scrollRect.content.childCount);
		// if (dropdown != null)
		// {
		// 	// RectTransform viewport = this.transform.Find("Viewport").GetComponent<RectTransform>();
		// 	// RectTransform contentArea = this.transform.Find("Viewport/Content").GetComponent<RectTransform>();
		// 	// RectTransform contentItem = this.transform.Find("Viewport/Content/Item").GetComponent<RectTransform>();

		// 	// Viewportに対するContentのスクロール位置を求める
		// 	areaHeight = contentArea.rect.height - viewport.rect.height;
		// 	cellHeight = contentItem.rect.height;
		// 	scrollRatio = (cellHeight * dropdown.value) / areaHeight;
		// 	scrollRect.verticalNormalizedPosition = 1.0f - Mathf.Clamp(scrollRatio, 0.0f, 1.0f);
        //     // Debug.Log(areaHeight);
        //     // Debug.Log(cellHeight);
        //     // Debug.Log(scrollRatio);
        //     // Debug.Log(scrollRect.verticalNormalizedPosition);
        //     // Debug.Log("111111111111111111");
        //     verticalMovementAmount = 1 / (scrollRect.content.childCount - 2);
	}

    public void OnSelect(){
        float verticalInput = GetVerticalInput();
        if(verticalInput < -0.1f){
            scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition - verticalMovementAmount;
            // WaitForInput();
        }
        else if(verticalInput > 0.1f){
            scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition + verticalMovementAmount;
            // WaitForInput();
        }
        else{
            // do nohing
        }
        if(scrollRect.verticalNormalizedPosition < minmaxBoarder) scrollRect.verticalNormalizedPosition = 0;
        if(scrollRect.verticalNormalizedPosition > 1 - minmaxBoarder) scrollRect.verticalNormalizedPosition = 1;
        return;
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

    // private void WaitForInput(){
    //     isWaitingInput=false;
    //     if(scrollRect.verticalNormalizedPosition < minmaxBoarder) scrollRect.verticalNormalizedPosition = 0;
    //     if(scrollRect.verticalNormalizedPosition > 1 - minmaxBoarder) scrollRect.verticalNormalizedPosition = 1;
    //     StartCoroutine(DelayCoroutine(200, () =>
    //     {
    //         // 10F後にここの処理が実行される
    //         isWaitingInput=true;
            
    //     }));
    // }

    // 一定フレーム後に処理を呼び出すコルーチン
    private IEnumerator DelayCoroutine(int delayFrameCount, Action action)
    {
        // for (var i = 0; i < delayFrameCount; i++)
        // {
        //     yield return null;
        // }
        yield return new WaitForSecondsRealtime(0.35f);

        action?.Invoke();
    }
}
