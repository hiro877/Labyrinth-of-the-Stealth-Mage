using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChasingArea1 : MonoBehaviour
{
    [SerializeField] private int enemyId;

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player"){
            // Debug.Log("OnTriggerExit2D " + collision.gameObject.tag);
            // EnemyManager1F.instance.SetIsExitChasingArea(enemyId, true);
        }
    }
}
