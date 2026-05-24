using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DropDownControllerLiner : MonoBehaviour
{
	private ScrollRect scrollRect;
    [SerializeField] private float scrollSpeed=5;

	public void Awake()
	{
		scrollRect = this.gameObject.GetComponent<ScrollRect>();
	}


    private void Update() {
        if(scrollRect == null) return;

        float verticalInput = GetVerticalInput();
        if(verticalInput < -0.1f){
            scrollRect.verticalNormalizedPosition -= 0.001f*scrollSpeed;
        }
        else if(verticalInput > 0.1f){
            scrollRect.verticalNormalizedPosition += 0.001f*scrollSpeed;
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
}
