using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using NatSuite.Sharing;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    // static public AudioManager instance;

    public enum BgmStateId
    {
        Default,
        EnemyIsActive,
        None
    }

    public enum SePlayMode
    {
        Default,
        Click,
        Select,
        Pooling,
        PointerClick,
        PointerSelect,
    };

    private enum SceneStateId
    {
        Title,
        CheckPoint,
        Stage,
    }

    [SerializeField] bool isStage;
    [SerializeField] SceneStateId sceneStateId;
    [SerializeField] AudioSource bgmAudioSource; //BGMを0番目に設定する。
    [SerializeField] AudioSource[] audioSourcesList; //BGMを0番目に設定する。
    [SerializeField] Slider bgmSlider;
    [SerializeField] Slider seSlider;
    [SerializeField] AudioClip defaultBGM;
    [SerializeField] AudioClip enemyIsActiveBGM;
    [SerializeField] AudioClip[] bgmClipList;
    /* SE */
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip cancelClip;
    [SerializeField] private AudioClip selectClip;
    [SerializeField] List<AudioClip> seAudioClipList;
    private bool isPlaySoundEffectRepeatedly=false;
    // private BgmStateId bgmStateId = BgmStateId.Default;
    private BgmStateId lastBgmStageId = BgmStateId.None;
    public AudioSource audioSourceManager{get; private set;}
    private SePlayMode sePlayMode = SePlayMode.Default;
    private Coroutine coroutine_ = null;
    private bool isInterrupt = false;
    // [SerializeField] private AudioSource myAudioSource;
    // [SerializeField] private AudioClip cameraShutter;

    /* SoundMNG From External Library */
    [SerializeField] private float FadeInTime;
    // フェードアウト時間の設定（秒）
    [SerializeField] private float FadeOutTime;
    // 現在のボリューム計算用
    private float SoundTime;
    // MAXボリューム
    private float MaxVolBGM;
    private float MaxVolSE;
    // BGM状態管理
    public enum BGM_STATE
    {
        WAIT,
        FADE_IN,
        FADE_IN_BGM,
        FADE_IN_WithSlider,
        NOW_PLAY,
        FADE_OUT,
        FADE_OUT_BGM,
        FADE_OUT_STAGE,
        FADE_OUT_WithSlider,
        FADE_STOP,
        PAUSE,
        END,
    }
    private BGM_STATE _bgm_state;
    private BGM_STATE _state_work;
    /* SoundMNG From External Library End */

    // public bool isComplete = false;
    private bool _isBackground = false;
    // private float fadeDuration = 1f; // 音量を変化させる時間（秒）



    [System.Serializable]
    public class ConfigData
    {
        /* Menu Option Data */
        public int languageValue = 0;
        public int resolutionValue = 2;
        public float bgmVolume = 0.5f;
        public float seVolume = 0.5f;
        /* Menu Option Data End */

        // /* Save/Load */
        // public string[] textSaveLoadContents = 
        // {"NO DATA", "NO DATA", "NO DATA", "NO DATA", "NO DATA", "NO DATA", "NO DATA", "NO DATA", "NO DATA", "NO DATA"};
    }

    private void Start() {
        audioSourceManager = this.gameObject.GetComponent<AudioSource>();
        PreloadBgmAudioData();
        PreloadSeAudioData();

        switch (sceneStateId)
        {
            case SceneStateId.Title:
                bgmSlider.onValueChanged.AddListener(value => this.bgmAudioSource.volume = value);
                foreach (AudioSource audioSource in audioSourcesList)
                {
                    seSlider.onValueChanged.AddListener(value => audioSource.volume = value);
                }
                seSlider.onValueChanged.AddListener(value => audioSourceManager.volume = value);
                // bgmSlider.GetComponent<UguiSliderSeInTitle>().isIgnoreOnValueChanged = true;
                // seSlider.GetComponent<UguiSliderSeInTitle>().isIgnoreOnValueChanged = true;
                if(PlayerSceneData.bgmVolume == 0) bgmSlider.value += 0.1f;
                if(PlayerSceneData.seVolume == 0) seSlider.value += 0.1f;
                bgmSlider.value = PlayerSceneData.bgmVolume;
                seSlider.value = PlayerSceneData.seVolume;
                // bgmSlider.GetComponent<UguiSliderSeInTitle>().isIgnoreOnValueChanged = false;
                // seSlider.GetComponent<UguiSliderSeInTitle>().isIgnoreOnValueChanged = false;
                break;
            case SceneStateId.CheckPoint:
                bgmSlider.onValueChanged.AddListener(value => this.bgmAudioSource.volume = value);
                foreach (AudioSource audioSource in audioSourcesList)
                {
                    seSlider.onValueChanged.AddListener(value => audioSource.volume = value);
                    // Debug.Log(audioSource.volume);
                }
                seSlider.onValueChanged.AddListener(value => audioSourceManager.volume = value);
                // seSlider.onValueChanged.AddListener(value => CheckPointManager.instance.sampleAdvEngineController.se);
                // bgmSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = true;
                // seSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = true;
                if(PlayerSceneData.bgmVolume == 0) bgmSlider.value += 0.1f;
                if(PlayerSceneData.seVolume == 0) seSlider.value += 0.1f;
                bgmSlider.value = PlayerSceneData.bgmVolume;
                seSlider.value = PlayerSceneData.seVolume;
                // CheckPointManager.instance.SetUtageAudio(PlayerSceneData.bgmVolume, PlayerSceneData.seVolume);
                // bgmSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = false;
                // seSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = false;
                break;
            case SceneStateId.Stage:
                bgmAudioSource.volume = PlayerSceneData.bgmVolume;
                foreach (AudioSource audioSource in audioSourcesList)
                {
                    audioSource.volume = PlayerSceneData.seVolume;
                }
                audioSourceManager.volume = PlayerSceneData.seVolume;   
                break;
            default:
                break;
        }

    }
    

    /* SoundMNG From Ecternal Library */
    // 実行中の処理
    private void Update()
    {
        switch (_bgm_state)
        {
            // フェードイン処理
            case BGM_STATE.FADE_IN:
                // Stageから使用
                if(FadeInTime > 0.0f){
                    SoundTime += Time.deltaTime;
                    if(SoundTime >= FadeInTime)
                    {
                        SoundTime = FadeInTime;
                        _bgm_state = BGM_STATE.NOW_PLAY;
                        bgmAudioSource.volume=MaxVolBGM;
                        // audioSourceManager.volume=MaxVolSE;
                        foreach (AudioSource audioSource in audioSourcesList)
                        {
                            audioSource.volume=MaxVolSE;
                        }

                    }
                    float fadeInValue = SoundTime / FadeInTime;
                    bgmAudioSource.volume = fadeInValue * MaxVolBGM;
                }
                break;

            // フェードイン処理 In CheckPoint
            case BGM_STATE.FADE_IN_WithSlider:
                if(FadeInTime > 0.0f){
                    SoundTime += Time.deltaTime;
                    if(SoundTime >= FadeInTime)
                    {
                        SoundTime = FadeInTime;
                        _bgm_state = BGM_STATE.NOW_PLAY;
                        bgmSlider.value = MaxVolBGM;
                        seSlider.value = MaxVolSE;
                        // bgmSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = false;
                        // seSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = false;

                    }
                    float fadeInValue = SoundTime / FadeInTime;
                    bgmSlider.value = fadeInValue * MaxVolBGM;
                    seSlider.value = fadeInValue * MaxVolSE;
                }
                break;

            // // 通常再生中処理
            // case BGM_STATE.NOW_PLAY:
            //     if (Sounds[SoundNum].length - MainAudioSource.time <= FadeOutTime)
            //     {
            //         SoundTime = FadeOutTime;
            //         _bgm_state = BGM_STATE.FADE_OUT;
            //     }
            //     break;

            // フェードアウト処理
            case BGM_STATE.FADE_OUT:
                // Stageから使用
                // Debug.Log("BGM_STATE.FADE_OUT");
                if(FadeOutTime > 0.0f)
                {
                    SoundTime -= Time.deltaTime;
                    if (SoundTime <= 0.0f)
                    {
                        SoundTime = 0.0f;
                        if (bgmAudioSource.isPlaying) {
                            bgmAudioSource.Pause();
                        }
                    }
                    float fadeOutValue = SoundTime / FadeOutTime;
                    bgmAudioSource.volume = fadeOutValue * MaxVolBGM;
                }

                if (!bgmAudioSource.isPlaying)
                {
                    _bgm_state = BGM_STATE.END;
                }
                break;
                
            // フェードアウト処理 In CheckPoint
            case BGM_STATE.FADE_OUT_WithSlider:
                // Debug.Log("BGM_STATE.FADE_OUT");
                if(FadeOutTime > 0.0f)
                {
                    SoundTime -= Time.deltaTime;
                    if (SoundTime <= 0.0f)
                    {
                        SoundTime = 0.0f;
                        audioSourceManager.Stop(); // add hiro877
                        if (bgmAudioSource.isPlaying) {
                            bgmAudioSource.Pause();
                        }

                        foreach (AudioSource audioSource in audioSourcesList)
                        {
                            if (audioSource.isPlaying) {
                                audioSource.Stop();
                            }
                        }
                    }
                    float fadeOutValue = SoundTime / FadeOutTime;
                    bgmSlider.value = fadeOutValue * MaxVolBGM;
                    seSlider.value = fadeOutValue * MaxVolSE;
                if (!bgmAudioSource.isPlaying)
                {
                    _bgm_state = BGM_STATE.END;
                    bgmSlider.value = MaxVolBGM;
                    seSlider.value = MaxVolSE;
                    // bgmSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = false;
                    // seSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = false;
                }
                }

                break;

            // フェードアウト処理
            case BGM_STATE.FADE_OUT_BGM:
                // Debug.Log("BGM_STATE.FADE_OUT");
                if(FadeOutTime > 0.0f)
                {
                    SoundTime -= Time.deltaTime;
                    if (SoundTime <= 0.0f)
                    {
                        SoundTime = 0.0f;
                        if (bgmAudioSource.isPlaying) {
                            bgmAudioSource.Pause();
                        }
                    }
                    float fadeOutValue = SoundTime / FadeOutTime;
                    bgmAudioSource.volume = fadeOutValue * MaxVolBGM;
                }

                if (!bgmAudioSource.isPlaying)
                {
                    _bgm_state = BGM_STATE.END;
                }
                break;

            case BGM_STATE.FADE_IN_BGM:
                if(FadeInTime > 0.0f){
                    SoundTime += Time.deltaTime;
                    if(SoundTime >= FadeInTime)
                    {
                        SoundTime = FadeInTime;
                        _bgm_state = BGM_STATE.NOW_PLAY;
                        bgmAudioSource.volume=MaxVolBGM;
                    }
                    float fadeInValue = SoundTime / FadeInTime;
                    bgmAudioSource.volume = fadeInValue * MaxVolBGM;
                }
                break;

            // // フェードアウト停止処理
            // case BGM_STATE.FADE_STOP:
            //     if (FadeOutTime > 0.0f)
            //     {
            //         SoundTime -= Time.deltaTime;
            //         if (SoundTime <= 0.0f)
            //         {
            //             SoundTime = 0.0f;
            //             MainAudioSource.Stop();
            //         }
            //         MainAudioSource.volume = SoundTime / FadeOutTime * MaxVol;
            //     }
            //     else
            //     {
            //         StopSoundNow();
            //     }

            //     if (!MainAudioSource.isPlaying)
            //     {
            //         _bgm_state = BGM_STATE.END;
            //     }
            //     break;
        }
    }

    private void OnApplicationPause(bool pauseStatus) {
        ChangeBackgroundStatus(pauseStatus);
    }

    private void OnApplicationFocus(bool hasFocus) {
        ChangeBackgroundStatus(!hasFocus);
    }

    private void OnApplicationQuit() {
        StartCoroutine(FadeOutBGMInner(0.5f));
    }

    //アプリがバックグラウンドにいるかのステータスを変更
    private void ChangeBackgroundStatus(bool isBackground) {
        if (isBackground == _isBackground) {
            return;
        }

        if (isBackground) {
            Debug.Log("アプリがバックグラウンドへ");
            // PauseAllSoundFadeOutBGM(BGM_STATE.FADE_OUT);
            // 音量を徐々に小さくするコルーチンを開始
            // StartCoroutine(FadeOutBGM());
            bgmAudioSource.Pause();
            // FadeOut(bgmAudioSource, 3f);
        }
        else{
            Debug.Log("アプリがバックグラウンドから復帰");
            // UnPauseAllFadeIn(BGM_STATE.FADE_IN);
            // 音量を徐々に元に戻すコルーチンを開始
            // StartCoroutine(FadeInBGM());
            bgmAudioSource.UnPause();
            // FadeIn(bgmAudioSource, PlayerSceneData.bgmVolume, 1f);
        }

        _isBackground = isBackground;
    }

    public void FadeOutBGM(){
        /**********/
        // LoadScene時にBGMをFadeOutする。切れ音（ノイズ）帽子のため
        // BGMはFadeOut
        // Call From Scripts:
        // - LoadScene(string sceneName) In Title(TitleManager.cs)
        // - LoadScene(string sceneName) In CheckPoint(CheckPointManager.cs)
        // - LoadMap(RoomId nextRoomId) In CheckPointManager.cs
        /**********/
        StartCoroutine(FadeOutBGMInner(0.5f));
        // bgmAudioSource.Pause();
    }

    public void FadeInBGM(){
        /**********/
        // LoadScene時にBGMをFadeOutする。切れ音（ノイズ）帽子のため
        // BGMはFadeIn
        // Call From Scripts:
        // - LoadMap(RoomId nextRoomId) In CheckPointManager.cs
        /**********/
        StartCoroutine(FadeInBGMInner(0.5f));
        // bgmAudioSource.Pause();
    }

    private IEnumerator FadeOutBGMInner(float fadeDuration)
    {
        float startVolume = bgmAudioSource.volume;
        float currentTime = 0f;
        // PlayerSceneData.bgmVolume = startVolume;

        while (currentTime < fadeDuration)
        {
            currentTime += Time.deltaTime;
            bgmAudioSource.volume = Mathf.Lerp(startVolume, 0f, currentTime / fadeDuration);
            yield return null;
        }

        // 音量を0に設定して音を切る
        bgmAudioSource.volume = 0f;
        bgmAudioSource.Stop();

    }

    private IEnumerator FadeInBGMInner(float fadeDuration)
    {
        float startVolume = 0f;
        float targetVolume = PlayerSceneData.bgmVolume;
        float currentTime = 0f;

        // 音量を0に設定して再生を開始する
        bgmAudioSource.volume = startVolume;
        bgmAudioSource.Play();

        while (currentTime < fadeDuration)
        {
            currentTime += Time.deltaTime;
            bgmAudioSource.volume = Mathf.Lerp(startVolume, targetVolume, currentTime / fadeDuration);
            yield return null;
        }

        // 音量を元の値に設定
        bgmAudioSource.volume = targetVolume;
    }

    private void FadeOut(AudioSource audioSource, float duration)
    {
        // float startVolume = audioSource.volume;

        // while (audioSource.volume > 0)
        // {
        //     audioSource.volume -= startVolume * Time.deltaTime / duration;
        //     Debug.Log(audioSource.volume);
        //     break;
        // }

        // audioSource.Stop();
        // audioSource.volume = startVolume;
        bgmAudioSource.volume = bgmAudioSource.volume / 3;
        bgmAudioSource.Pause();
    }

    // フェードイン
    private void FadeIn(AudioSource audioSource, float targetVolume, float duration)
    {
        // float startVolume = audioSource.volume;

        // audioSource.volume = 0;
        // audioSource.Play();

        // while (audioSource.volume < targetVolume)
        // {
        //     audioSource.volume += targetVolume * Time.deltaTime / duration;
        //     break;
        // }

        // audioSource.volume = targetVolume;
        float startVolume = audioSource.volume;

        // audioSource.volume = 0;
        audioSource.UnPause();

        while (audioSource.volume < targetVolume)
        {
            audioSource.volume += targetVolume * Time.deltaTime / duration;
            break;
        }

        audioSource.volume = targetVolume;
    }
    private void UnPauseAllSound(){
        /**********/
        // Uiで使用するAudioManager, UGUIAudioManger以外をUnPauseする。
        /**********/
        bgmAudioSource.UnPause();
        foreach (AudioSource audioSource in audioSourcesList)
        {
            audioSource.UnPause();
        }
    }

    public void PauseAllAudioAndFadeOutBGM_Stage(BGM_STATE bgm_state){
        /**********/
        // Uiで使用するAudioManager以外をPauseする。
        // BGMはFadeOut
        // Call From Scripts:
        // - GameToSetting In Stage(CanvasManager.cs)
        // Stage内ではSliderがないためPlayerSceneDataの音量を用いる
        /**********/
        SoundTime = FadeOutTime;
        _bgm_state = bgm_state;
        if(bgm_state == BGM_STATE.FADE_OUT){
            MaxVolBGM = PlayerSceneData.bgmVolume;
            MaxVolSE = PlayerSceneData.seVolume;
            foreach (AudioSource audioSource in audioSourcesList)
            {
                audioSource.Pause();
            }
        }
    }

    public void UnPauseAllAudioAndFadeInBGM_Stage(BGM_STATE bgm_state){
        /**********/
        // Call From Scripts:
        // - SettingToGame In Stage(CanvasManager.cs)
        /**********/
        SoundTime = 0f;
        _bgm_state = bgm_state;
        // if(bgm_state == BGM_STATE.FADE_IN_WithSlider){
        //     // 現在こちらのルートは使用されておりません。 8/27
        //     MaxVolBGM = bgmSlider.value;
        //     MaxVolSE = seSlider.value;
        //     bgmSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = true;
        //     seSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = true;
        //     bgmSlider.value = 0f;
        //     seSlider.value = 0f;
        //     UnPauseAllSound();
        // }
        if(bgm_state == BGM_STATE.FADE_IN){
            MaxVolBGM = PlayerSceneData.bgmVolume;
            MaxVolSE = PlayerSceneData.seVolume;
            bgmAudioSource.volume=0f;
            // audioSourceManager.volume=0f;
            foreach (AudioSource audioSource in audioSourcesList)
            {
                audioSource.volume=0f;
            }
            UnPauseAllSound();
        }
    }

    public void PauseBGMFadeOut(BGM_STATE bgm_state){
        /**********/
        // Uiで使用するUtageAudioManager以外をPauseする。
        // BGMはFadeOut
        // Call From Scripts:
        // - GameToSetting In CheckPoint(CanvasManagerCP.cs)
        // - GameToUtage In CheckPoint(CanvasManagerCP.cs)
        // - GameToSaveLoad In CheckPoint(CanvasManagerCP.cs)
        /**********/
        SoundTime = FadeOutTime;
        _bgm_state = bgm_state;
        if(bgm_state == BGM_STATE.FADE_OUT_BGM){
            MaxVolBGM = bgmSlider.value;
            // bgmSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = true;
            // seSlider.GetComponent<Utage.UguiDropdownSe>().isIgnoreOnValueChanged = true;
        }
    }

    public void UnPauseBGMFadeIn(BGM_STATE bgm_state){
        /**********/
        // Call From Scripts:
        // - SettingToGame In CheckPoint(CanvasManagerCP.cs)
        // - UtageToGame In CheckPoint(CanvasManagerCP.cs)
        // - SettingToGame In Stage(CanvasManager.cs)
        /**********/
        SoundTime = 0f;
        _bgm_state = bgm_state;
        if(bgm_state == BGM_STATE.FADE_IN_BGM){
            MaxVolBGM = bgmSlider.value;
            bgmAudioSource.volume=0f;
            bgmAudioSource.UnPause();
        }
    }

    /* BGM Audio Source */
    public void PlayBGM(BgmStateId bgmStateId){
        // if(!MainGameScene.instance.GetIsPlaying()) return;

        if(lastBgmStageId == bgmStateId) return;
        switch (bgmStateId)
        {
            case BgmStateId.Default:
                PlayBGMInner(defaultBGM);
                lastBgmStageId = BgmStateId.Default;
                break;
            case BgmStateId.EnemyIsActive:
                if(coroutine_ != null) {
                    StopCoroutine(coroutine_);
                    bgmAudioSource.volume = PlayerSceneData.bgmVolume;
                    coroutine_=null;
                }
                PlayBGMInner(enemyIsActiveBGM);
                lastBgmStageId = BgmStateId.EnemyIsActive;
                break;
            case BgmStateId.None:
                lastBgmStageId = BgmStateId.None;
                break;
            default:
                break;
        }
    }
    public void PlayBGMClipList(int clipIndex){
        /*
            From Timeline
        */
        Debug.Log("PlayBGMClipList() -------, "+lastBgmStageId);
        // if(!MainGameScene.instance.GetIsPlaying()) return;

        PlayBGMInner(bgmClipList[clipIndex]);
    }

    public bool IsBgmPlaying(BgmStateId bgmStateId){
        AudioClip targetClip = GetBgmClip(bgmStateId);
        return targetClip != null
            && bgmAudioSource != null
            && bgmAudioSource.isPlaying
            && bgmAudioSource.clip == targetClip
            && bgmAudioSource.volume > 0.001f;
    }

    private AudioClip GetBgmClip(BgmStateId bgmStateId){
        switch (bgmStateId)
        {
            case BgmStateId.Default:
                return defaultBGM;
            case BgmStateId.EnemyIsActive:
                return enemyIsActiveBGM;
            default:
                return null;
        }
    }

    private void PlayBGMInner(AudioClip audioClip){
        /* For Save in 2024/04/09 Changed when making Timeline
            これまではBGMが再生中の場合、再生中のBGMを停止して新しいBGMを再生していたが、
            停止中もBGMが再生されるように変更した。
         */
        // if(bgmAudioSource.isPlaying){
        //     Debug.Log("PlayBGMInner");
        //     bgmAudioSource.Stop();
        //     bgmAudioSource.clip = audioClip;
        //     bgmAudioSource.Play();
        // }
        bgmAudioSource.Stop();
        bgmAudioSource.clip = audioClip;
        bgmAudioSource.Play();
    }

    private void PreloadBgmAudioData(){
        LoadAudioDataIfNeeded(defaultBGM);
        LoadAudioDataIfNeeded(enemyIsActiveBGM);

        if(bgmClipList == null){
            return;
        }

        foreach (AudioClip audioClip in bgmClipList)
        {
            LoadAudioDataIfNeeded(audioClip);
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

    private void PreloadSeAudioData(){
        LoadAudioDataIfNeeded(clickClip);
        LoadAudioDataIfNeeded(cancelClip);
        LoadAudioDataIfNeeded(selectClip);

        if(seAudioClipList != null){
            foreach (AudioClip audioClip in seAudioClipList)
            {
                LoadAudioDataIfNeeded(audioClip);
            }
        }

        if(audioSourcesList != null){
            foreach (AudioSource audioSource in audioSourcesList)
            {
                if(audioSource == null){
                    continue;
                }

                LoadAudioDataIfNeeded(audioSource.clip);
            }
        }
    }

    public void FadeOutAndPlayBGM(BgmStateId bgmStateId, float fadeTime){
        // Debug.Log("FadeOutAndPlayBGM() -------, "+bgmStateId+"-------, "+lastBgmStageId);
        // if(!MainGameScene.instance.GetIsPlaying()) return;

        if(lastBgmStageId == bgmStateId) return;
        switch (bgmStateId)
        {
            case BgmStateId.Default:
                // PlayBGMInner(defaultBGM);
                coroutine_ = StartCoroutine(FadeOutAndPlayNew(bgmAudioSource, defaultBGM, fadeTime));
                lastBgmStageId = BgmStateId.Default;
                break;
            case BgmStateId.EnemyIsActive:
                // Debug.Log("case BgmStateId.EnemyIsActive:");
                // PlayBGMInner(enemyIsActiveBGM);
                StartCoroutine(FadeOutAndPlayNew(bgmAudioSource, enemyIsActiveBGM, fadeTime));
                lastBgmStageId = BgmStateId.EnemyIsActive;
                break;
            case BgmStateId.None:
                lastBgmStageId = BgmStateId.None;
                break;
            default:
                break;
        }
    }
    private IEnumerator FadeOutAndPlayNew(AudioSource source, AudioClip newClip, float fadeTime )
    {
        float startVolume = source.volume;

        // Fade out
        while (source.volume > 0)
        {
            if(isInterrupt) break;
            source.volume -= startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }

        // if(isInterrupt){
        //     switch (lastBgmStageId)
        //     {
        //         case BgmStateId.EnemyIsActive:
        //             source.clip = enemyIsActiveBGM;
        //             source.volume = startVolume;
        //             source.Play();  // 新しいBGMを直接再生します。
        //             break;
        //         default:
        //             break;
        //     }
        //     // isInterrupt=false;
        // }
        // else{
        //     source.Stop();
        //     source.clip = newClip;
        //     source.volume = startVolume;
        //     source.Play();  // 新しいBGMを直接再生します。
        // }

        source.Stop();
        source.clip = newClip;
        source.volume = startVolume;
        source.Play();  // 新しいBGMを直接再生します。
        isInterrupt=false;
    }

    // private void PlayBGMInterrupt(){
    //     switch (bgmStateId)
    //     {
    //         case BgmStateId.EnemyIsActive:
    //             source.clip = enemyIsActiveBGM;
    //             source.volume = startVolume;
    //             source.Play();  // 新しいBGMを直接再生します。
    //             break;
    //         default:
    //             break;
    //     }
    //     isInterrupt=false;
    // }

    public void StopBGM(){
        SoundTime = FadeOutTime;
        _bgm_state = BGM_STATE.FADE_OUT;
        MaxVolBGM = PlayerSceneData.bgmVolume;
        lastBgmStageId = BgmStateId.None;
    }
    public void StopBGMInstantly(){
        _bgm_state = BGM_STATE.END;
        lastBgmStageId = BgmStateId.None;
        bgmAudioSource.Stop();
    }

    // フェードアウト後に実行する任意の関数をAction型で受け取る
    public void FadeOutWithAction(float fadeOutTime, System.Action completionAction = null)
    {
        StartCoroutine(FadeOutWithAction_(bgmAudioSource, fadeOutTime, completionAction));
    }
    private IEnumerator FadeOutWithAction_(AudioSource source, float fadeTime, System.Action completionAction)
    {
        float startVolume = source.volume;

        // Fade out
        while (source.volume > 0)
        {
            source.volume -= startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }

        source.Stop();
        source.volume = startVolume;

        // 引数で受け取ったActionがnullでない場合は、その関数を実行
        completionAction?.Invoke();
    }
    //************ SE ************//
    //* UguiButtonSeInStage *//

    private void PlayOneShotSE(int seClipId){
        if(seAudioClipList[seClipId] == null){
            return;
        }
        audioSourceManager.PlayOneShot(seAudioClipList[seClipId]);
    }

    public AudioClip GetSEAudio(int seClipId){
        /**********/
        // Call From Scripts:
        // - MMainGameScene.cs
        /**********/
        return seAudioClipList[seClipId];
    }
    public void PlaySe(AudioClip clip, SePlayMode mode)
    {
        /**********/
        // Call From Scripts:
        // - TitleManager.cs
        // - CanvasManagerCP.cs
        // - MainGameScene.cs
        /**********/
        if(clip == null) return;
        if(sePlayMode == SePlayMode.PointerClick && mode == SePlayMode.PointerSelect){
            sePlayMode = mode;
            return;
        }
        if(audioSourceManager.isPlaying) audioSourceManager.Stop();
        audioSourceManager.PlayOneShot(clip);
        sePlayMode = mode;
    }

    public void PlayUiSe(AudioClip clip, SePlayMode mode)
    {
        if (clip != null)
        {
            PlaySe(clip, mode);
            return;
        }

        switch (mode)
        {
            case SePlayMode.Click:
            case SePlayMode.PointerClick:
                PlaySe(clickClip, mode);
                break;
            case SePlayMode.Select:
            case SePlayMode.PointerSelect:
                PlaySe(selectClip, mode);
                break;
            default:
                break;
        }
    }

    public void PlaySe(int clipId, SePlayMode mode)
    {
        /**********/
        // Call From Scripts:
        // - CheckPointManager.cs
        /**********/
        if(audioSourceManager.isPlaying) audioSourceManager.Stop();
        PlayOneShotSE(clipId);
        sePlayMode = mode;
    }

    public void PlayClickSe()
    {
        /**********/
        // Call From Scripts:
        // - TitleManager.cs
        // - MainGameScene.cs
        /**********/
        if(audioSourceManager.isPlaying) audioSourceManager.Stop();
        if(clickClip == null) return;
        audioSourceManager.PlayOneShot(clickClip);
        sePlayMode = SePlayMode.Click;
    }

    public void PlayCancelSe()
    {
        /**********/
        // Call From Scripts:
        // - TitleManager.cs
        // - MainGameScene.cs
        /**********/
        if(audioSourceManager.isPlaying) audioSourceManager.Stop();
        if(cancelClip == null) return;
        audioSourceManager.PlayOneShot(cancelClip);
        sePlayMode = SePlayMode.Click;
    }

    // 効果音の繰り返し再生を開始するためのメソッド
    public void StartPlaySERepeatedly(int clipId, float delaySeconds = 2f, SePlayMode mode=SePlayMode.Default)
    {
        if (isPlaySoundEffectRepeatedly) return; // 既に再生中なら何もしない
        isPlaySoundEffectRepeatedly = true;
        StartCoroutine(PlaySoundEffectRepeatedly(clipId, delaySeconds, mode));
    }

    private IEnumerator PlaySoundEffectRepeatedly(int clipId, float delaySeconds = 2f, SePlayMode mode=SePlayMode.Default)
    {
        // isPlayingフラグがtrueの間、効果音を繰り返し再生
        while (isPlaySoundEffectRepeatedly)
        {
            PlaySe(clipId, mode);; // 効果音を再生

            // 指定された秒数だけ待機
            yield return new WaitForSeconds(delaySeconds);
        }
    }

    // 効果音の繰り返し再生を停止するためのメソッド
    public void StopPlaySERepeatedly()
    {
        isPlaySoundEffectRepeatedly = false;
    }
    //************ SE End ************//

    //* UguiButtonSe *//
    public AudioClip GetClickClip(){
        /**********/
        // Call From Scripts:
        // - CheckPointManager.cs
        /**********/
        return clickClip;
    }
    public AudioClip GetCancelClip(){
        /**********/
        // Call From Scripts:
        // - CheckPointManager.cs
        /**********/
        return cancelClip;
    }

    /* Get AudioSource */
    public AudioSource GetAudioManagerSource(string name, int id=0){
        /**********/
        // Call From Scripts:
        // - TitleManager.cs
        // - CheckPointManager.cs
        // - CanvasManager.cs
        /**********/
        // Debug.Log(name);
        switch (name)
        {
            case "audioManager":
                return audioSourceManager;
            case "bgm":
                return bgmAudioSource;
            case "se":
                return audioSourcesList[id];
        }
        return null;
    }

    // For Slider
    public float GetSESliderValue(){
        return seSlider.value;
    }
    public float GetBGMSliderValue(){
        return bgmSlider.value;
    }

    // public delegate void audioPoling();
    // private IEnumerator AudioChecking (audioPoling callback) {
    //     while(true) {
    //         Debug.Log("11111");
    //         yield return new WaitForFixedUpdate();
    //         Debug.Log("22222");
    //         if (!myAudioSource.isPlaying) {
    //             Debug.Log("33333");
    //             callback();
    //             break;
    //         }
    //     }
    // }
}
