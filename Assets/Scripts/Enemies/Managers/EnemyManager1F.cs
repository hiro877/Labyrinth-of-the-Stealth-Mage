using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class EnemyManager1F : EnemyManagerBase
{
    static public EnemyManager1F instance;
    [SerializeField] List<Enemy1Controller> enemy1Controllers = null;
    [SerializeField]public Tilemap cantWalk1F;
    /* Pathfinding */
    // private int findPathMaxIndex = 100;
    // public Pathfinding pathfinding;
    // private List<Vector2> pathVectorList;
    // private int currentPathIndex;
    // private int2 sourcePos;
    // private int2 targetPos;
    // private int2 gridOffset = new int2(-11, -11);
    // private Vector3 gridOffsetVec3;
    /* Pathfinding End */
    // private string TAG = "EnemyManager1F: ";
    [SerializeField] private AudioClip isActiveSound;
    [SerializeField] private List<bool> isActiveList;
    public bool isActive{private get; set;}=false;

    /* Growling Audio */
    [SerializeField] private AudioSource enemyAudio1;
    [SerializeField] private AudioSource enemyAudio2;
    // [SerializeField] private AudioClip growlClip1;
    // [SerializeField] private AudioClip growlClip2;
    private float randomTime1;
    private float randomTime2;
 
    // void Awake()
    // {
    //     if (instance == null){
    //         instance = this;
    //         // DontDestroyOnLoad(gameObject);
    //     }else{
    //         Destroy(gameObject);
    //         return;
    //     }

    //     gridOffsetVec3 = new Vector3(gridOffset.x, gridOffset.y, 0);
    //     pathfinding = new Pathfinding(new int2(100, 100), gridOffset);
    //     pathfinding.SetWallsPlace(cantWalk1F);

    //     /* Growling Audio */
    //     randomTime1 = UnityEngine.Random.Range (15f, 45f);
    //     randomTime2 = UnityEngine.Random.Range (30f, 75f);
    //     // randomTime1 = UnityEngine.Random.Range (1f, 4f);
    //     // randomTime2 = UnityEngine.Random.Range (3f, 7f);
    //     // Debug.Log(randomTime1);
    //     // Debug.Log(randomTime2);
    // }

    // private void FixedUpdate() {
    //     if(isActive){
    //         int i=0;
    //         foreach (Enemy1Controller enemy1Controller in enemy1Controllers)
    //         {
    //             if(enemy1Controller.isActive){
    //                 i++;
    //             }
    //         }
    //         if(i == 0){
    //             MainGameScene.instance.PlayBGM(AudioManager.BgmStateId.Default);
    //             isActive=false;
    //         }
    //     }

    //     /* Growling Audio */
    //     RandomGrowl_1();
    //     RandomGrowl_2();
    // }

    // void OnDestroy(){
    //     pathfinding.Destroy();
    // }

    // public void SetIsExitChasingArea(int enemyId, bool isExit){
    //     /**********/
    //     // Call From Scripts:
    //     // - ChasingArea1.cs
    //     //   -> OnTriggerExit2D "Player"
    //     /**********/
    //     // Attention: ChasingArea1.cs is not currently used.

    //     // currentChasingEnemyNum = -1; //TODO -1に変更する箇所を検討
    //     if (enemy1Controllers != null && enemy1Controllers.Count > 0){
    //         // enemy1Controllers[enemyId].SetIsExitChasingArea(isExit); //TODO: remove after new enemyfunction. 11/15
    //         // SetIsActiveList(enemyId, false); //TODO: remove after new enemyfunction. 11/15
    //     }

    // }

    // public void SetIsActiveList(int enemyId, bool isActive){
    //     if(isActiveList != null || isActiveList.Count != 0){
    //         // Debug.Log("SetIsActiveList: " + isActive);
    //         isActiveList[enemyId] = isActive;
    //     }
    // }

    // public void GameOver(){
    //     foreach (Enemy1Controller enemy1Controller in enemy1Controllers)
    //     {
    //         enemy1Controller.GameOver();
    //     }
    // }

    public override void Awake_()
    {
        if (instance == null){
            instance = this;
            // DontDestroyOnLoad(gameObject);
        }else{
            Destroy(gameObject);
            return;
        }

        /* PathFinding */
        // gridOffsetVec3 = new Vector3(gridOffset.x, gridOffset.y, 0);
        // pathfinding = new Pathfinding(new int2(100, 100), gridOffset);
        // pathfinding.SetWallsPlace(cantWalk1F);

        /* Growling Audio */
        randomTime1 = UnityEngine.Random.Range (15f, 45f);
        randomTime2 = UnityEngine.Random.Range (30f, 75f);
        // randomTime1 = UnityEngine.Random.Range (1f, 4f);
        // randomTime2 = UnityEngine.Random.Range (3f, 7f);
        // Debug.Log(randomTime1);
        // Debug.Log(randomTime2);
    }
//     public override void Start_(){
// #if DISTRIBUTION_VERSION
//         MainGameScene.instance.SetAfterGoalPos(new Vector3(-2.5f, 0.5f));
// #endif
//     }

    public override void FixedUpdate_()
    {
        if(isActive){
            int i=0;
            foreach (Enemy1Controller enemy1Controller in enemy1Controllers)
            {
                if(enemy1Controller.isActive){
                    i++;
                }
            }
            if(i == 0){
                // MainGameScene.instance.PlayBGM(AudioManager.BgmStateId.Default);
                MainGameScene.instance.FadeOutAndPlayBGM(AudioManager.BgmStateId.Default, 2f);
                isActive=false;
            }
        }

        /* Growling Audio */
        RandomGrowl_1();
        RandomGrowl_2();
    }
    // public override void OnDestroy_()
    // {
    //     pathfinding.Destroy();

    // }
    public override void GameOver(){
        foreach (Enemy1Controller enemy1Controller in enemy1Controllers)
        {
            enemy1Controller.GameOver();
        }
    }

    private void RandomGrowl_1(){
        if(randomTime1 == 100f) return;
        randomTime1 -= Time.fixedDeltaTime;
        
        if (randomTime1 <= 0.0f)
        {
            // Debug.Log(randomTime1);
            randomTime1 = 100f;
            enemyAudio1.Play();
            StartCoroutine(AudioChecking( ()=>{
                randomTime1 = UnityEngine.Random.Range (15f, 45f);
            }, enemyAudio1));        }
        else {
            // do nothing
        }
        
    }

    private void RandomGrowl_2(){
        if(randomTime2 == 100f) return;
        randomTime2 -= Time.fixedDeltaTime;
        
        if (randomTime2 <= 0.0f)
        {
            // Debug.Log(randomTime2);
            randomTime2 = 100f;
            enemyAudio1.Play();
            StartCoroutine(AudioChecking( ()=>{
                randomTime2 = UnityEngine.Random.Range (30f, 75f);
            }, enemyAudio2));        }
        else {
            // do nothing
        }
        
    }

    // public delegate void audioPoling();
    // private IEnumerator AudioChecking (audioPoling callback, AudioSource audiosource) {
    //     while(true) {
    //         if (!audiosource.isPlaying){
    //             callback();
    //             break;
    //         }
    //         yield return null;
    //     }
    // }
}
