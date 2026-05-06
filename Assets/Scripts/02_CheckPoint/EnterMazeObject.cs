using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hiro877.Utils;

public class EnterMazeObject : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] Vector3 retryPos;
    [SerializeField] Animator doorShutterAnimator=null;
    // [SerializeField] public Generic4DirectState enterDirection;
    private bool isPlayingDoorShutterAnim = false;
    // private bool isClosedDoorShutter = false;

    private void FixedUpdate() {
        // Debug.Log("EnterMazeObject: FixedUpdate");
        if(doorShutterAnimator==null) return;
        if(isPlayingDoorShutterAnim){
            if(doorShutterAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f){
                isPlayingDoorShutterAnim = false;
                CheckPointManager.instance.MoveGameScene(sceneName, retryPos);
            }
        }

    }

    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.tag == "Player"){
            CheckPointManager.instance.PlayerIgnoreInput();
            if(doorShutterAnimator != null){
                doorShutterAnimator.Play("doorshutter_close");
                isPlayingDoorShutterAnim = true;
                // if(isClosedDoorShutter) CheckPointManager.instance.MoveGameScene(sceneName, initPos);
            }
            else{
                Debug.Log("EnterMazeObject: Error");
                // CheckPointManager.instance.MoveGameScene(sceneName, initPos);
            }

            return;
        }
    }

#if UNITY_EDITOR
    [ContextMenu("SetEntryPos")]
    public void SetEntryPos()
    {
        DoorShutter doorShutter = transform.parent.GetChild(1).gameObject.GetComponent<DoorShutter>();
        retryPos = transform.position;
        Debug.Log("retryPos: " + retryPos);
        retryPos.y -= 0.4f;
        switch (doorShutter.enterDirection)
        {
            case Generic4DirectState.Back:
                retryPos.y += -2.0f;
                break;
            case Generic4DirectState.Front:
                retryPos.y += 2.0f;
                break;
            case Generic4DirectState.Left:
                retryPos.x += 2.0f;
                // if(retryPos.y < 0){
                //     retryPos.y += 0.4f;
                // }else{
                //     retryPos.y -= 0.4f;
                // }
                break;
            case Generic4DirectState.Right:
                retryPos.x += -2.0f;
                // if(retryPos.y < 0){
                //     retryPos.y += 0.4f;
                // }else{
                //     retryPos.y -= 0.4f;
                // }
                break;
            default:
                break;
        }

    }
#endif
}
