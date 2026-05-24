using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Text;

public class EnemyManager1F : EnemyManagerBase
{
    static public EnemyManager1F instance;
    [SerializeField] List<Enemy1Controller> enemy1Controllers = null;
    [SerializeField]public Tilemap cantWalk1F;
    [SerializeField] public Tilemap cantWalk2F;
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
    [SerializeField] private float bgmDeactivateDelay = 0.75f;
    [SerializeField] private bool warmUpPathfindingOnLoad = true;

    /* Growling Audio */
    [SerializeField] private AudioSource enemyAudio1;
    [SerializeField] private AudioSource enemyAudio2;
    // [SerializeField] private AudioClip growlClip1;
    // [SerializeField] private AudioClip growlClip2;
    private float randomTime1;
    private float randomTime2;
    private readonly Dictionary<string, Pathfinding> pathfindingCache = new Dictionary<string, Pathfinding>();
    private readonly List<Enemy1Controller> chasingEnemies = new List<Enemy1Controller>();
    private readonly Dictionary<Enemy1Controller, float> nextRepathTimes = new Dictionary<Enemy1Controller, float>();
    private readonly List<Enemy1Controller> pendingReturningEnemies = new List<Enemy1Controller>();
    private readonly int2 pathfindingGridSize = new int2(100, 100);
    private readonly int2 pathfindingGridOffset = new int2(-12, -12);
    private int nextRepathIndex = 0;
    private float lastEnemyActiveTime;
 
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
        lastEnemyActiveTime = Time.time;
        PreloadEnemyAudio();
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
        ProcessScheduledPathfinding();

        if(isActive){
            int activeEnemyCount = 0;
            foreach (Enemy1Controller enemy1Controller in enemy1Controllers)
            {
                if(enemy1Controller.isActive){
                    activeEnemyCount++;
                }
            }
            MainGameScene.instance.SetPlayerLightChaseSource(this, activeEnemyCount > 0);

            if(activeEnemyCount > 0){
                lastEnemyActiveTime = Time.time;
            }
            else if(Time.time - lastEnemyActiveTime >= bgmDeactivateDelay){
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
        MainGameScene.instance.SetPlayerLightChaseSource(this, false);
        foreach (Enemy1Controller enemy1Controller in enemy1Controllers)
        {
            enemy1Controller.GameOver();
        }
    }

    public Tilemap GetCantWalkTilemap(FloorLevel floorLevel){
        if(floorLevel == FloorLevel.Second && cantWalk2F != null){
            return cantWalk2F;
        }

        return cantWalk1F;
    }

    public Pathfinding GetSharedPathfinding(FloorLevel floorLevel, List<Vector3> gCosts){
        string cacheKey = BuildPathfindingCacheKey(floorLevel, gCosts);
        if(pathfindingCache.TryGetValue(cacheKey, out Pathfinding cachedPathfinding)){
            return cachedPathfinding;
        }

        Pathfinding pathfinding = new Pathfinding(pathfindingGridSize, pathfindingGridOffset);
        pathfinding.SetWallsPlace(GetCantWalkTilemap(floorLevel));
        if(gCosts != null && gCosts.Count > 0){
            pathfinding.SetGCost(gCosts, 1000000);
        }
        if(warmUpPathfindingOnLoad){
            pathfinding.WarmUp();
        }

        pathfindingCache.Add(cacheKey, pathfinding);
        return pathfinding;
    }

    public void RegisterChasingEnemy(Enemy1Controller enemy1Controller){
        if(enemy1Controller == null){
            return;
        }

        if(!nextRepathTimes.ContainsKey(enemy1Controller)){
            chasingEnemies.Add(enemy1Controller);
        }

        nextRepathTimes[enemy1Controller] = Time.time;
    }

    public void UnregisterChasingEnemy(Enemy1Controller enemy1Controller){
        if(enemy1Controller == null){
            return;
        }

        nextRepathTimes.Remove(enemy1Controller);
        int removeIndex = chasingEnemies.IndexOf(enemy1Controller);
        if(removeIndex < 0){
            return;
        }

        chasingEnemies.RemoveAt(removeIndex);
        if(nextRepathIndex > removeIndex){
            nextRepathIndex--;
        }
        if(nextRepathIndex >= chasingEnemies.Count){
            nextRepathIndex = 0;
        }
    }

    public void MarkRepathDueNow(Enemy1Controller enemy1Controller){
        if(enemy1Controller == null){
            return;
        }

        if(nextRepathTimes.ContainsKey(enemy1Controller)){
            nextRepathTimes[enemy1Controller] = Time.time;
        }
    }

    public void DelayNextRepath(Enemy1Controller enemy1Controller, float delay){
        if(enemy1Controller == null){
            return;
        }

        if(nextRepathTimes.ContainsKey(enemy1Controller)){
            nextRepathTimes[enemy1Controller] = Time.time + delay;
        }
    }

    public void RegisterReturningEnemy(Enemy1Controller enemy1Controller){
        if(enemy1Controller == null){
            return;
        }

        if(!pendingReturningEnemies.Contains(enemy1Controller)){
            pendingReturningEnemies.Add(enemy1Controller);
        }
    }

    public void UnregisterReturningEnemy(Enemy1Controller enemy1Controller){
        if(enemy1Controller == null){
            return;
        }

        pendingReturningEnemies.Remove(enemy1Controller);
    }

    public override void OnDestroy_()
    {
        foreach (Pathfinding pathfinding in pathfindingCache.Values)
        {
            pathfinding.Destroy();
        }
        pathfindingCache.Clear();
        chasingEnemies.Clear();
        nextRepathTimes.Clear();
        pendingReturningEnemies.Clear();
        if(MainGameScene.instance != null){
            MainGameScene.instance.SetPlayerLightChaseSource(this, false);
        }
    }

    private string BuildPathfindingCacheKey(FloorLevel floorLevel, List<Vector3> gCosts){
        StringBuilder builder = new StringBuilder();
        builder.Append((int)floorLevel);
        builder.Append('|');

        if(gCosts == null || gCosts.Count == 0){
            builder.Append("default");
            return builder.ToString();
        }

        for (int i = 0; i < gCosts.Count; i++)
        {
            Vector3 coordinate = gCosts[i];
            builder.Append(coordinate.x);
            builder.Append(',');
            builder.Append(coordinate.y);
            builder.Append(',');
            builder.Append(coordinate.z);
            builder.Append(';');
        }

        return builder.ToString();
    }

    private void ProcessScheduledPathfinding(){
        if(ProcessScheduledRepath()){
            return;
        }

        ProcessScheduledReturnPath();
    }

    private bool ProcessScheduledRepath(){
        if(chasingEnemies.Count == 0){
            nextRepathIndex = 0;
            return false;
        }

        if(nextRepathIndex >= chasingEnemies.Count){
            nextRepathIndex = 0;
        }

        float currentTime = Time.time;
        int processedCount = 0;
        while(processedCount < chasingEnemies.Count){
            Enemy1Controller enemy1Controller = chasingEnemies[nextRepathIndex];
            nextRepathIndex = (nextRepathIndex + 1) % chasingEnemies.Count;
            processedCount++;

            if(enemy1Controller == null){
                continue;
            }

            if(!nextRepathTimes.TryGetValue(enemy1Controller, out float nextRepathTime)){
                continue;
            }

            if(currentTime < nextRepathTime){
                continue;
            }

            enemy1Controller.RunScheduledRepath();
            nextRepathTimes[enemy1Controller] = currentTime + enemy1Controller.GetRepathInterval();
            return true;
        }

        return false;
    }

    private void ProcessScheduledReturnPath(){
        for (int i = 0; i < pendingReturningEnemies.Count; i++)
        {
            Enemy1Controller enemy1Controller = pendingReturningEnemies[i];
            pendingReturningEnemies.RemoveAt(i);

            if(enemy1Controller == null){
                i--;
                continue;
            }

            enemy1Controller.RunScheduledReturnPath();
            return;
        }
    }

    private void PreloadEnemyAudio(){
        LoadAudioDataIfNeeded(isActiveSound);
        if(enemyAudio1 != null){
            LoadAudioDataIfNeeded(enemyAudio1.clip);
        }
        if(enemyAudio2 != null){
            LoadAudioDataIfNeeded(enemyAudio2.clip);
        }
    }

    private void LoadAudioDataIfNeeded(AudioClip audioClip){
        if(audioClip == null){
            return;
        }

        if(audioClip.loadState == AudioDataLoadState.Unloaded){
            audioClip.LoadAudioData();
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
