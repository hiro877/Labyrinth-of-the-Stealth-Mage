using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MoveRoom : MonoBehaviour
{
    [SerializeField] Animator doorShutterAnimator=null;
    [SerializeField] private CheckPointManager.RoomId nextRoomId;
    private bool isPlayingDoorShutterAnim = false;
    private void FixedUpdate() {
        // Debug.Log("EnterMazeObject: FixedUpdate");
        if(doorShutterAnimator==null) return;
        if(isPlayingDoorShutterAnim){
            if(doorShutterAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f){
                isPlayingDoorShutterAnim = false;
                CheckPointManager.instance.MoveMapRoom(nextRoomId, doorShutterAnimator);
                // ChangeDoorStatus();
            }
        }

    }
    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.tag == "Player"){
            // CheckPointManager.instance.PlayerPauseInput();
            CheckPointManager.instance.PlayerIgnoreInput();
            if(doorShutterAnimator != null){
                doorShutterAnimator.Play("doorshutter_close");
                isPlayingDoorShutterAnim = true;
                // if(isClosedDoorShutter) CheckPointManager.instance.MoveGameScene(sceneName, initPos);
            }
            else{
                Debug.Log("MoveRoom: Error");
                // CheckPointManager.instance.MoveGameScene(sceneName, initPos);
            }

            return;
        }
    }

    // private void ChangeDoorStatus(){
    //     switch (nextRoomId)
    //     {
    //         case CheckPointManager.RoomId.Lv0:
    //             break;
    //         case CheckPointManager.RoomId.Lv1:
    //             break;
    //         case CheckPointManager.RoomId.Lv2:
    //             break;
    //         case CheckPointManager.RoomId.Lv3:
    //             ChangeDoorColor();
    //             break;
    //         default:
    //             break; 
    //     }
    // }
    // private void ChangeDoorColor(){
    //     Debug.Log("ChangeDoorColor");
    //     Transform FootLightTran = doorShutterAnimator.transform.GetChild(0);
    //     SpriteRenderer spriteRenderer = FootLightTran.GetComponent<SpriteRenderer>();
    //     if(spriteRenderer != null){
    //         spriteRenderer.color = new Color(1,0,0,1);
    //     }
    //     Light2D light2D = FootLightTran.GetChild(0).GetComponent<Light2D>();
    //     if(light2D != null){
    //         light2D.color = new Color(1,0,0,1);
    //     }
    // }
}
