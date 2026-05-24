using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System;


public class MyScrollView : MonoBehaviour
{
    [SerializeField] private GameObject content;
    // [SerializeField] private float scrollSpeed = 1;
    // private float contentHeight = 500f;
    private ScrollRect scrollRect;
    private bool isWaitingInput=true;
    // private Button button
    private float verticalMovementAmount = 0;
    private float minmaxBoarder = 0;


    private void Start() {
        scrollRect = this.gameObject.GetComponent<ScrollRect>();
        verticalMovementAmount = 1 / (scrollRect.content.childCount - 1f);
        minmaxBoarder = verticalMovementAmount  / 2 ;
    }

    void Update()
    {
        if(EventSystem.current.currentSelectedGameObject != this.gameObject) return;
        if(!isWaitingInput) return;

        float verticalInput = GetVerticalInput();
        if(verticalInput < -0.1f){
            scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition - verticalMovementAmount;
            WaitForInput();
            if(scrollRect.verticalNormalizedPosition < 0) scrollRect.verticalNormalizedPosition = 0;
        }
        else if(verticalInput > 0.1f){
            scrollRect.verticalNormalizedPosition = scrollRect.verticalNormalizedPosition + verticalMovementAmount;
            WaitForInput();
        }
        else{
            // do nohing
        }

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

    private void WaitForInput(){
        isWaitingInput=false;
        if(scrollRect.verticalNormalizedPosition < minmaxBoarder) scrollRect.verticalNormalizedPosition = 0;
        if(scrollRect.verticalNormalizedPosition > 1 - minmaxBoarder) scrollRect.verticalNormalizedPosition = 1;
        StartCoroutine(DelayCoroutine(200, () =>
        {
            // 10F後にここの処理が実行される
            isWaitingInput=true;
            
        }));
    }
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
