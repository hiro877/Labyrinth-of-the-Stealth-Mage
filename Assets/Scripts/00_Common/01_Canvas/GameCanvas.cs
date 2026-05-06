using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Hiro877.Utils;
public class GameCanvas : MonoBehaviour
{
    [SerializeField] private GameObject echoChamber;
    [SerializeField] private GameObject joystick;
    [SerializeField] private GameObject settingButton;
    [SerializeField] private EchoChamberController echoChamberController;
#if UNITY_STANDALONE
    // [SerializeField] private Button firstSellectButton;
    private void Awake()
    {
        Destroy(echoChamber);
        Destroy(settingButton);
        joystick.SetActive(false);
    }
#endif
    private void Update() {
        // if(Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)){
        //     // Debug.Log("GameCanvas: GetMouseButtonDown(0)");
        //     firstSellectButton.Select();
        //     return;
        // }
#if UNITY_STANDALONE
        if (IsEchoChamberPressed())
        {
            echoChamberController.OnClick();
        }
#endif

        if (IsOpenMenuPressed())
        {
            // Open Menu Screen
            if (MainGameScene.instance.GetIsPlaying())
            {
                MainGameScene.instance.PlayClickSe(); // clipId:2 => click
                CanvasManager.instance.GameToSetting();
            }
        }
    }

    private bool IsEchoChamberPressed()
    {
        return (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
               || ControllerProperty.ActionPressedThisFrame();
    }

    private bool IsOpenMenuPressed()
    {
        return (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
               || ControllerProperty.OptionPressedThisFrame();
    }

    //* EchoChamberController *//
    public float GetEchoRadius(){
        // From CanvasManager
        // From From Enemy4Light.cs
        return echoChamberController.GetColliderRadius();
    }
    public void SendFinishedRestoredEcho(){
        // From CanvasManager
        // -> From EchoSlider.cs
        echoChamberController.SendFinishedRestoredEcho();
    }
}
