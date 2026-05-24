using UnityEngine;
using UnityEngine.EventSystems;
// using NatSuite.Sharing;
using System.Collections;
using UnityEngine.UI;
using Hiro877.Utils;
using UnityEngine.InputSystem;
public class MenuCanvas : MonoBehaviour
{    
//     private enum StateEventId
//     {
//         KeyHelp,
//         None

//     }
    [SerializeField] private GameObject firstSelect;
    // [SerializeField] private AudioSource audioSource;
    // [SerializeField] private AudioClip cameraShutter;
    // [SerializeField] private GameObject[] menuCanvasObjects;
    // [SerializeField] private Button firstSellectButton;
    // private Button previousSellectedButton = null; // Focus hiro

    /* Panel For Menu Buttons */
    // private StateEventId stateEventId = StateEventId.None;


    // private bool isShareButton = false;

    // private void Start() {
    //     menuCanvasObjects = new GameObject[transform.childCount];

    //     for (int i = 0; i < transform.childCount; i++)
    //     {
    //         menuCanvasObjects[i] = transform.GetChild(i).gameObject;
    //     }
    //     // TakePhoto();
    // }

    private void Update() {
        // Debug.Log(isShareButton);
        if(IsMouseButtonPressedThisFrame()){
            // Focus hiro
            // if(previousSellectedButton != null){
            //     Debug.Log("True: "+EventSystem.current.currentSelectedGameObject);
            //     previousSellectedButton.Select();
            // }
            // else{
            //     firstSellectButton.Select();
            // }
            return;
        }
        
        if(IsCancelPressedThisFrame()){
            MainGameScene.instance.PlayCancelSe(); // clipId:2 => cancel
            CanvasManager.instance.SettingToGame();
        }
        // In MenuCanvas, Time off
        // if(isShareButton){
        //     Debug.Log("isShareButton");
        //     isShareButton = false;
        //     StartCoroutine(TakePhoto());
        // }
    }

    private bool IsCancelPressedThisFrame()
    {
        bool keyboardPressed = Keyboard.current != null &&
                               Keyboard.current.xKey.wasPressedThisFrame;

        return keyboardPressed || ControllerProperty.CancelPressedThisFrame();
    }

    private bool IsMouseButtonPressedThisFrame()
    {
        if (Mouse.current == null) return false;

        return Mouse.current.leftButton.wasPressedThisFrame ||
               Mouse.current.rightButton.wasPressedThisFrame ||
               Mouse.current.middleButton.wasPressedThisFrame;
    }

    public void SetFirstSelectedGameObject(){
        EventSystem.current.SetSelectedGameObject(firstSelect);
    }

    // private void FixedUpdate() {
    //     Debug.Log(isShareButton);
    //     if(isShareButton){
    //         Debug.Log("isShareButton");
    //         TakePhoto();
    //     }
    // }

    // private void OnApplicationFocus(bool focusStatus) {
    //     Debug.Log("MenuCanvas: OnApplicationFocus. : focusStatus="+focusStatus);
    //     Debug.Log(EventSystem.current.currentSelectedGameObject);
    //     // if(!focusStatus) previousSellectedButton = EventSystem.current.currentSelectedGameObject.GetComponent<Button>(); // Focus hiro

    //     // EventSystem.current.SetSelectedGameObject(firstSelect);
    //     // button.Select();
    //     // button.Select();
    // }

    // public void ClickShareButton(){
    //     isShareButton = true;
    //     Debug.Log("isShareButton: true");
    // }


    /* comment out in 2022/10/17 -> this function moved to CanvasManagerCP.cs */
    // public void TakePhoto()
    // {
    //     if(!isShareButton){
    //         isShareButton = true;
    //         // SetActive(false) Objects
    //         foreach (var menuObject in menuCanvasObjects)
    //         {
    //             menuObject.SetActive(false);
    //         }

    //         // Capture a screenshot
    //         audioSource.PlayOneShot(cameraShutter);
    //         StartCoroutine(AudioChecking( ()=>{
    //             var screenshot = ScreenCapture.CaptureScreenshotAsTexture();

    //             // Create a share payload
    //             var payload = new SharePayload();
    //             // Add the image
    //             payload.AddImage(screenshot);
    //             // Add text
    //             payload.AddText("NatShare機能お試し中!! #Unity #インディーゲーム制作 https://www.hiro877.com/");
    //             // Share!
    //             payload.Commit();

    //             // SetActive(true) Objects
    //             foreach (var menuObject in menuCanvasObjects)
    //             {
    //                 menuObject.SetActive(true);
    //             }
    //             isShareButton = false;
    //         } ));
    //     }
    //     // var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
    //     // CanvasManager.instance.SetActiveMenuCanvas(true);

    //     // // Create a share payload
    //     // var payload = new SharePayload();
    //     // // Add the image
    //     // payload.AddImage(screenshot);
    //     // // Add text
    //     // payload.AddText("インディーゲーム制作　NatShareお試し中　#トマシープ　https://www.hiro877.com/");
    //     // // Share!
    //     // payload.Commit();
    // }

    // public delegate void audioPoling();
    // private IEnumerator AudioChecking (audioPoling callback) {
    //     while(true) {
    //         // Debug.Log("11111");
    //         // yield return new WaitForSeconds(0.1f);
    //         // Debug.Log("22222");
    //         if (!audioSource.isPlaying) {
    //             Debug.Log("33333");
    //             callback();
    //             break;
    //         }
    //         yield return null;
    //     }
    // }



    /*
        Menu Button Functions
    */

}
