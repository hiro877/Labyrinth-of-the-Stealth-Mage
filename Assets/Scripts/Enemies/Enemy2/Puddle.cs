using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hiro877.Utils;
public class Puddle : MonoBehaviour
{

    public List<bool> isElectrifiedList;
    private List<Vector2> centerCoordinates = new List<Vector2>();
    // private Vector3 plaeyrEnterPos;
    [SerializeField] private int isElectrifiedInit = -1;    // Enemyの初期位置がPuddle内の場合、帯電エフェクトのためにEnemyIdを設定
    [SerializeField] private bool isOnePuddle=false;
    private bool isEnemyInside = false;

    // private void Awake() {
    //     for (int i = 0; i < 5; i++)
    //     {
    //         isElectrifiedList.Add(false);
    //     }

    //     foreach (Transform child in transform)
    //     {
    //         // 子オブジェクトに対する処理をここに書く
    //         centerCoordinates.Add(child.position);
    //     }
    // }
    void Start()
    {
        // Debug.Log(Enemy2Manager.instance.enemy2Controllers.Count);
        for (int i = 0; i < Enemy2Manager.instance.enemy2Controllers.Count; i++)
        {
            isElectrifiedList.Add(false);
        }

        foreach (Transform child in transform)
        {
            // 子オブジェクトに対する処理をここに書く
            centerCoordinates.Add(child.position);
        }
        if(isOnePuddle){
            centerCoordinates.Add(transform.position);
        }


        if(isElectrifiedInit > -1){
            isElectrifiedList[isElectrifiedInit] = true;
        }
    }

    void FixedUpdate(){
        if(isEnemyInside){
            if(IsPointInsidePolygon(MainGameScene.instance.GetPlayerPostion(), centerCoordinates)){
                // Debug.Log("Puddle: FixedUpdate");
                MainGameScene.instance.PlayerIsElectrocution(isElectrifiedList);
                isEnemyInside=false;
            }
        }
        // bool isInside = IsPointInsidePolygon(MainGameScene.instance.GetPlayerPostion(), centerCoordinates);


        // if (isInside)
        // {
        //     Debug.Log("点は多角形内にあります。");
        // }
        // else
        // {
        //     Debug.Log("点は多角形内にありません。");
        // }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.tag=="Player"){
            // Debug.Log("Puddle: Player OnTriggerEnter2D");
            foreach (bool isElectrified in isElectrifiedList)
            {
                if(isElectrified){
                    isEnemyInside=false;
                    MainGameScene.instance.PlayerIsElectrocution(isElectrifiedList);
                }   
            }
            // Enemy2Manager.instance.playerIsInPuddle++;
            // plaeyrEnterPos = GameUtils.GetCentralCoordinate(MainGameScene.instance.GetPlayerColCenter());
            // Enemy2Manager.instance.isPlayerInPuddle = true;
            Enemy2Manager.instance.SetPlayerFootStepSoundInPuddle(true);
        }
        if(collider.gameObject.tag=="Enemies"){
            // Debug.Log("Puddle: Enemies OnTriggerEnter2D");
            isEnemyInside=true;
            if(IsPointInsidePolygon(MainGameScene.instance.GetPlayerPostion(), centerCoordinates)){
                // Debug.Log("Puddle: IsPointInsidePolygon=True");
                isEnemyInside=false;
                MainGameScene.instance.PlayerIsElectrocution(isElectrifiedList);
            }
        }
    }
    void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.gameObject.tag=="Enemies"){
            // Debug.Log("Puddle: Enemies OnTriggerExit2D");
            if(!IsPointInsidePolygon(collider.transform.position, centerCoordinates)){
                // Debug.Log("Puddle: IsPointInsidePolygon=True");
                // Debug.Log("EnemiesがPuddleの外に出ました。");
                isEnemyInside=false;
                // Enemy2Manager.instance.isPlayerInPuddle = false;
                Enemy2Controller enemy2Controller = collider.gameObject.GetComponent<Enemy2Controller>();
                if(enemy2Controller != null){
                    isElectrifiedList[enemy2Controller.enemyId] = false;
                    // enemy2Controller.RecieveExitPuddle();
                }
            }
        }
        if(collider.gameObject.tag=="Player"){
            // Debug.Log("Puddle: OnTriggerExit2D");
            // Enemy2Manager.instance.playerIsInPuddle--;
            // Vector3 exitPos = GameUtils.GetCentralCoordinate(MainGameScene.instance.GetPlayerColCenter());
            // if(exitPos - plaeyrEnterPos == Vector3.zero){
            //     Debug.Log("Playerが");
            // }
            if(!IsPointInsidePolygon(MainGameScene.instance.GetPlayerColCenter(), centerCoordinates)){
                // Debug.Log("Puddle: IsPointInsidePolygon=True");
                // Debug.Log("PlayerがPuddleの外に出ました。");
                // Enemy2Manager.instance.isPlayerInPuddle = false;
                Enemy2Manager.instance.SetPlayerFootStepSoundInPuddle(false);
            }
        }
    }

    // bool CheckPointInsideCollider(Vector2 point, Collider2D collider)
    // {
    //     RaycastHit2D hit = Physics2D.Raycast(point, Vector2.right, Mathf.Infinity, layerMask);
    //     return hit.collider != null && hit.collider == collider;
    // }
    // private bool IsPointInsidePolygon(Vector2 point, List<Vector2> vertices)
    // {
    //     int count = 0;

    //     for (int i = 0, j = vertices.Count - 1; i < vertices.Count; j = i++)
    //     {
    //         if (((vertices[i].y > point.y) != (vertices[j].y > point.y)) &&
    //             (point.x < (vertices[j].x - vertices[i].x) * (point.y - vertices[i].y) / (vertices[j].y - vertices[i].y) + vertices[i].x))
    //         {
    //             count++;
    //         }
    //         Debug.Log(i+", "+j);
    //     }

    //     return (count % 2) == 1;
    // }
    private static bool IsPointInsidePolygon(Vector2 point, List<Vector2> centerCoordinates)
    {
        foreach (Vector2 center in centerCoordinates)
        {
            float halfSize = 0.5f;
            float[] pointsX = { center.x - halfSize, center.x + halfSize, center.x + halfSize, center.x - halfSize };
            float[] pointsY = { center.y + halfSize, center.y + halfSize, center.y - halfSize, center.y - halfSize };

            if (IsPointInsideRectangle(point, pointsX, pointsY))
            {
                return true;
            }
        }

        return false;
    }
    public static bool IsPointInsideRectangle(Vector2 point, float[] pointsX, float[] pointsY)
    {
        int count = 0;

        for (int i = 0, j = 3; i < 4; j = i++)
        {
            if (((pointsY[i] > point.y) != (pointsY[j] > point.y)) &&
                (point.x < (pointsX[j] - pointsX[i]) * (point.y - pointsY[i]) / (pointsY[j] - pointsY[i]) + pointsX[i]))
            {
                count++;
            }
        }

        return (count % 2) == 1;
    }
    // private static HashSet<Vector2> GetBoxCollideVertices(HashSet<Vector2> vertices, Vector2 cp)
    // {
    //     // 対象Colliderはサイズ1x1のBoxCollider2D


    //     // Transform trs = Col.transform;
    //     // Vector3 sc = trs.lossyScale;

    //     // sc.x *= Col.size.x;
    //     // sc.y *= Col.size.y;
    //     // sc.z *= Col.size.z;

    //     // sc *= 0.5f;

    //     // Vector3 cp = Col.transform.position;

    //     // Vector3 vx = trs.right * sc.x;
    //     // Vector3 vy = trs.up * sc.y;
    //     // Vector3 vz = trs.forward * sc.z;

    //     Vector2 p1 = new Vector2(0.5f, 0.5f);
    //     Vector2 p2 = new Vector2(0.5f, -0.5f);
    //     // Vector3 p3 = vx + -vy + vz;
    //     // Vector3 p4 = -vx + -vy + vz;

    //     // Vector3[] vertices = new Vector3[8];

    //     // vertices[0] = cp + p1;
    //     // vertices[1] = cp + p2;
    //     // vertices[2] = cp - p1;
    //     // vertices[3] = cp - p2;

    //     // vertices[4] = cp - p1;
    //     // vertices[5] = cp - p2;
    //     // vertices[6] = cp - p3;
    //     // vertices[7] = cp - p4;
    //     vertices.Add(cp + p1);
    //     vertices.Add(cp + p2);
    //     vertices.Add(cp - p1);
    //     vertices.Add(cp - p2);

    //     return vertices;
    // }
}
