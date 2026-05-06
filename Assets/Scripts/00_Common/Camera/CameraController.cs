using UnityEngine;
using System.Collections;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

public class CameraController : MonoBehaviour
{
    /* For Debug */
    public bool isChasePlayer=true;

    /************/

    // public enum RenderingStateId
    // {
    //     Init,
    //     OnBeginCameraRendering,
    //     OnEndCameraRendering
    // }

    [SerializeField] protected GameObject player;
    // public System.Action OnShakeComplete; // シェイク終了時の通知用
    // private Camera camera = null;
    // [SerializeField]
    // private Text text;
    // [SerializeField] private PixelPerfectCamera pixelPerfectCamera;
    // [SerializeField] UniversalAdditionalCameraData UtageSpriteCamera;
    // [SerializeField] UniversalAdditionalCameraData UtageUiCamera;

    // public RenderingStateId renderingStateId{get; private set;} = RenderingStateId.Init;

#if UNITY_EDITOR
    /* FPS 固定 */
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        Application.targetFrameRate = 30;
    }
#endif

    private void Awake() {
        // int width  = 480;
        // int height = 270;

        // bool fullscreen = true;

        // int preferredRefreshRate = 60;

        // Screen.SetResolution(width , height, fullscreen, preferredRefreshRate);

        // float screenRate = (float)1024 / Screen.height;
        // if( screenRate > 1 ) screenRate = 1;
        // int width = (int)(Screen.width * screenRate);
        // int height = (int)(Screen.height * screenRate);
        // Screen.SetResolution( width , height, true, 15);


        // PixelPerfectCamera pixelPerfectCamera = this.gameObject.GetComponent<PixelPerfectCamera>();
        // float heightRate = (float)pixelPerfectCamera.refResolutionY / Screen.height;
        // pixelPerfectCamera.refResolutionX = (int)(Screen.width*heightRate);
        // pixelPerfectCamera.refResolutionY = (int)(Screen.height*heightRate);

        // Debug.Log(heightRate);
        // Debug.Log((int)(Screen.height*heightRate));
        // Debug.Log(pixelPerfectCamera.refResolutionX+", "+pixelPerfectCamera.refResolutionY);

        // UniversalAdditionalCameraData cameraData = GetComponent<Camera>().GetUniversalAdditionalCameraData();
        // cameraData.renderPostProcessing = false;
        // Debug.Log(cameraData.volumeLayerMask);
        // Debug.Log(cameraData.requiresVolumeFrameworkUpdate);
        // Debug.Log(UtageSpriteCamera.requiresVolumeFrameworkUpdate);
        // Debug.Log(UtageUiCamera.requiresVolumeFrameworkUpdate);

        // ScriptableRenderer scriptableRenderer = GetComponent<ScriptableRenderer>();
        // Debug.Log(scriptableRenderer);
    }
    void Start()
    {
        Start_();
    }
    void Update()
    {
        Update_();
    }
    // public void PlusOrthograficSize(float targetOrthographicSize){
    //     if(camera.orthographicSize == 99f){
    //         return;
    //     }
    //     camera.orthographicSize += targetOrthographicSize;
    // }

    // public void MinusOrthograficSize(float targetOrthographicSize){
    //     if(camera.orthographicSize == 1f){
    //         return;
    //     }
    //     camera.orthographicSize -= targetOrthographicSize;
    // }

    public IEnumerator Shake(float duration, float magnitude)
    {
        Vector2 originalPosition = transform.position;
        float posZ = transform.position.z;
        float elapsed = 0f;
        // Debug.Log("Start Shake(): "+transform.position);

        while (elapsed < duration)
        {
            transform.position = originalPosition + Random.insideUnitCircle * magnitude;
            transform.position = new Vector3(transform.position.x, transform.position.y, posZ);
            // originalPosition = originalPosition + Random.insideUnitCircle * magnitude;
            // transform.position = new Vector3(originalPosition.x, originalPosition.y, posZ);
            elapsed += Time.deltaTime;
            // Debug.Log(transform.position);
            yield return null;
        }
        // transform.position = originalPosition;
        transform.position = new Vector3(originalPosition.x, originalPosition.y, posZ);
        // Debug.Log("End Shake(): "+transform.position);
    }

    // public IEnumerator ShakeFromTimeline(float duration, float magnitude)
    // {
    //     Vector2 originalPosition = transform.position;
    //     float posZ = transform.position.z;
    //     float elapsed = 0f;

    //     while (elapsed < duration)
    //     {
    //         // transform.position = originalPosition + Random.insideUnitCircle * magnitude;
    //         originalPosition = originalPosition + Random.insideUnitCircle * magnitude;
    //         transform.position = new Vector3(originalPosition.x, originalPosition.y, posZ);
    //         elapsed += Time.deltaTime;
    //         yield return null;
    //     }
    //     // transform.position = originalPosition;
    //     transform.position = new Vector3(originalPosition.x, originalPosition.y, posZ);
    //     OnShakeComplete?.Invoke(); // シェイクが完了したことを通知
    // }

    // public void ShakeFromTimeline()
    // {
    //     Debug.Log("ShakeFromTimeline");
    //     float duration = 1.5f;
    //     float magnitude= 0.3f;
    //     isChasePlayer = false;
    //     StartCoroutine(Shake(duration, magnitude));
    // }

    // private void ShakeCompleted()
    // {
    //     // シェイクが終了したときに行いたい処理
    //     Debug.Log("Camera shake completed.");
    //     isChasePlayer = true;
    // }

    public virtual void Start_()
    {
        player = GameObject.FindWithTag("Player");
        // OnShakeComplete += ShakeCompleted;
        // camera = GetComponent<Camera>();
        // RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        // RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
    }
    public virtual void Update_()
    {
        if(isChasePlayer){
            Vector3 playerPos = player.transform.position;
            //カメラとプレイヤーの位置を同じにする
            transform.position = new Vector3(playerPos.x, playerPos.y+0.4f, -10);
        }

        // if(text != null){
        //     text.text = camera.orthographicSize.ToString();
        // }

        // Debug for Resolution
        // if(Input.GetKeyDown("e")){
        //     Screen.SetResolution(1920 , 1080, false, 60);
        //     Debug.Log(Screen.width + ", " +Screen.height);
        // }
        // if(Input.GetKeyDown("r")){
        //     Screen.SetResolution(1280 , 720, false, 60);
        //     Debug.Log(Screen.width + ", " +Screen.height);
        // }
        // if(Input.GetKeyDown("t")){
        //     Screen.SetResolution(640 , 360, false, 60);
        //     Debug.Log(Screen.width + ", " +Screen.height);
        // }
    }

    // void OnEnable()
    // {
    //         RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
    //         RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
    // }

    // void OnDisable()
    // {
    //         RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
    //         RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
    // }

    // void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
    // {
    //     // Debug.Log("OnBeginCameraRendering()");
    //     renderingStateId = RenderingStateId.OnBeginCameraRendering;
    // }
    // void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
    // {
    //     // Debug.Log("OnEndCameraRendering()");
    //     renderingStateId = RenderingStateId.OnEndCameraRendering;
    // }
    // void OnDestroy()
    // {
    //     RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
    //     RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
    // }
    public virtual void StopScroll(){
        return;
    }
    public virtual void SwitchBossSprite(bool isEnable){
        return;
    }

    /* For Debug */
    public void SetCameraOnPlayer(Vector3 playerPos){
        Debug.Log("SetCameraOnPlayer");
        transform.position = new Vector3(playerPos.x, playerPos.y+0.4f, -10);
    }
    public void CameraChasePlayer(Vector3 playerPos){
        transform.position = Vector3.MoveTowards(transform.position, playerPos, Time.fixedDeltaTime*3f);
    }
}
