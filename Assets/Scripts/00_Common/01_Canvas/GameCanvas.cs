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
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject smokePrefab;
    [SerializeField] private float smokeCooldownSeconds = 1f;
    private float nextSmokeCastTime = 0f;
#if UNITY_STANDALONE || UNITY_WEBGL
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
#if UNITY_STANDALONE || UNITY_WEBGL
        if (IsEchoChamberPressed())
        {
            HandleActionButton();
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

    private void HandleActionButton()
    {
        if (playerController != null && playerController.TryCurrentAction())
        {
            return;
        }

        CastSmoke();
    }

    private void CastSmoke()
    {
        if (!MainGameScene.instance.GetIsPlaying() || playerController == null || smokePrefab == null || !playerController.CanReceiveActionInput())
        {
            return;
        }

        if (Time.time < nextSmokeCastTime)
        {
            return;
        }

        Vector3 targetPosition = GameUtils.GetCentralCoordinate(playerController.transform.position);
        Vector2 inputVec = playerController.GetInputVec();

        if (inputVec != Vector2.zero)
        {
            targetPosition += new Vector3(inputVec.x, inputVec.y, 0f);
        }

        Instantiate(smokePrefab, targetPosition, Quaternion.identity);
        nextSmokeCastTime = Time.time + Mathf.Max(0f, smokeCooldownSeconds);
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
