using UnityEngine;

public class ExitMazeObject : MonoBehaviour
{
    [SerializeField] Animator doorShutterAnimator=null;
    [SerializeField] int stageId=0;
    private bool isPlayingDoorShutterAnim = false;
    // private bool isClosedDoorShutter = false;

    private void FixedUpdate() {
        // Debug.Log("EnterMazeObject: FixedUpdate");
        if(doorShutterAnimator==null) return;
        if(isPlayingDoorShutterAnim){
            if(doorShutterAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f){
                isPlayingDoorShutterAnim = false;
                MainGameScene.instance.ExitMazeScene();
            }
        }

    }

    private void OnCollisionEnter2D(Collision2D collision){
        // Debug.Log("ExitMazeObject: OnCollisionEnter2D");
        if (collision.gameObject.tag == "Player")
        {
            // Debug.Log("ExitMazeObject: OnCollisionEnter2D");
            MainGameScene.instance.WaitingLoadScene();
            if (stageId == 7) MainGameScene.instance.StopCameraScroll();
            if (doorShutterAnimator != null)
            {
                doorShutterAnimator.Play("doorshutter_close");
                isPlayingDoorShutterAnim = true;
                // // UI EchoNumを削除する
                // CanvasManager.instance.RemoveUIEchonum();

                // if(isClosedDoorShutter) CheckPointManager.instance.MoveGameScene(sceneName, initPos);
            }
            else
            {
                MainGameScene.instance.ExitMazeScene();
            }

            return;
        }
    }
}
