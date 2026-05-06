using Hiro877.Utils;

using UnityEngine;

public class RecognitionAreaEnemy2 : MonoBehaviour
{
    private Vector2 enterPos;
    private Vector2 exitPos;

    private float offsetY = 0.2f; // PlayrerのColliderのoffsetY * PlayerのTransformのScale = 0.25 * o,8
    // private bool isChecking = false;
    private float[] pointsX = new float[4]; // 配列を初期化
    private float[] pointsY = new float[4]; // 配列を初期化
    private void Start() {
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            Vector2 center = boxCollider.bounds.center;
            Vector2 size = boxCollider.bounds.size;

            Vector2 topLeft = new Vector2(center.x - size.x / 2, center.y + size.y / 2);
            Vector2 topRight = new Vector2(center.x + size.x / 2, center.y + size.y / 2);
            Vector2 bottomLeft = new Vector2(center.x - size.x / 2, center.y - size.y / 2);
            Vector2 bottomRight = new Vector2(center.x + size.x / 2, center.y - size.y / 2);

            pointsX[0] = topLeft.x;
            pointsX[1] = topRight.x;
            pointsX[2] = bottomRight.x;
            pointsX[3] = bottomLeft.x;
            
            pointsY[0] = topLeft.y;
            pointsY[1] = topRight.y;
            pointsY[2] = bottomRight.y;
            pointsY[3] = bottomLeft.y;
            // Debug.Log("Top Left: " + topLeft);
            // Debug.Log("Top Right: " + topRight);
            // Debug.Log("Bottom Left: " + bottomLeft);
            // Debug.Log("Bottom Right: " + bottomRight);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider) {
        if(collider.gameObject.tag == "Player"){
            Vector3 playerPos = collider.gameObject.transform.position;
            playerPos.y += offsetY;
            enterPos = GameUtils.GetCentralCoordinate(playerPos);
            // Debug.Log("OnTriggerEnter2D"+enterPos);
            // isChecking = true;
        }
    }

    // private void OnTriggerStay2D(Collider2D collider) {
    //     if(!isChecking) return;
    //     if(collider.gameObject.tag == "Player"){
    //         Vector2 playerPos = collider.gameObject.transform.position;
    //         playerPos.y += offsetY;
    //         playerPos = GameUtils.GetCentralCoordinate(playerPos);
    //         if(playerPos != enterPos){
    //             Debug.Log("Colliderの中に入った。");
    //             isChecking = false;
    //         }
    //     }
    // }

    private void OnTriggerExit2D(Collider2D collider) {
        if(collider.gameObject.tag == "Player"){
            // Debug.Log("OnTriggerExit2D");
            Vector2 playerPos = collider.gameObject.transform.position;
            playerPos.y += offsetY;
            // exitPos = GameUtils.GetCentralCoordinate(playerPos);
            CalcExitDirection(playerPos);
        }
          
    }

    private void CalcExitDirection(Vector2 colliderPos){
        // Debug.Log(colliderPos+Vector2.right);
        if(GameUtils.IsPointInsideRectangle(colliderPos+Vector2.right, pointsX, pointsY)){
            // colliderPosの右側からExitした。
            // Debug.Log("colliderPosの右側からExitした。");
            Vector2 exitDirection = Vector2.left;
            Vector2 edgePos = GameUtils.GetCentralCoordinate(colliderPos);
            edgePos += Vector2.right;
            SendExitPyaler(edgePos, exitDirection);
            return;
       }
        if(GameUtils.IsPointInsideRectangle(colliderPos+Vector2.left, pointsX, pointsY)){
            // colliderPosの左側からExitした。
            // Debug.Log("colliderPosの左側からExitした。");
            Vector2 exitDirection = Vector2.right;
            Vector2 edgePos = GameUtils.GetCentralCoordinate(colliderPos);
            edgePos += Vector2.left;
            SendExitPyaler(edgePos, exitDirection);
            return;
       }
        if(GameUtils.IsPointInsideRectangle(colliderPos+Vector2.up, pointsX, pointsY)){
            // colliderPosの上側からExitした。
            // Debug.Log("colliderPosの上側からExitした。");
            Vector2 exitDirection = Vector2.down;
            Vector2 edgePos = GameUtils.GetCentralCoordinate(colliderPos);
            edgePos += Vector2.up;
            SendExitPyaler(edgePos, exitDirection);
            return;
       }
        if(GameUtils.IsPointInsideRectangle(colliderPos+Vector2.down, pointsX, pointsY)){
            // colliderPosの下側からExitした。
            // Debug.Log("colliderPosの下側からExitした。");
            Vector2 exitDirection = Vector2.up;
            Vector2 edgePos = GameUtils.GetCentralCoordinate(colliderPos);
            edgePos += Vector2.down;
            SendExitPyaler(edgePos, exitDirection);
            return;
       }
    }
    private void SendExitPyaler(Vector2 edgePos, Vector2 exitDirection){
        Enemy2Controller enemy2Controller = transform.parent.gameObject.transform.GetChild(0).gameObject.GetComponent<Enemy2Controller>();
        if(enemy2Controller!=null){
            enemy2Controller.RecieveExitPyaler(edgePos, exitDirection);
        }
    }









    // private void OnTriggerExit2D(Collider2D collider) {
    //     if(collider.gameObject.tag == "Player"){
    //         Vector2 playerPos = collider.gameObject.transform.position;
    //         playerPos.y += offsetY;
    //         exitPos = GameUtils.GetCentralCoordinate(playerPos);
    //         Vector2 exitDirection = exitPos - enterPos;
    //         if(exitDirection != Vector2.zero){
    //             // Colliderの外に出た。 //
    //             Debug.Log("Colliderの外に出た。");
    //             Enemy2Controller enemy2Controller = transform.parent.gameObject.transform.GetChild(0).gameObject.GetComponent<Enemy2Controller>();
    //             if(enemy2Controller!=null){
    //                 Vector2 edgePos = enterPos + exitDirection;
    //                 enemy2Controller.RecieveExitPyaler(edgePos, exitDirection);
    //             }
    //         }
    //         else{
    //             Debug.Log("Colliderの中");
    //         }
    //     }
          
    // }
}
