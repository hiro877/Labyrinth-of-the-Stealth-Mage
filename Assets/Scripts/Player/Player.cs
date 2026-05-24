using UnityEngine;
using IceMilkTea.Core;

public class Player
{
    // ステートマシンのイベントID列挙型
    private enum StateEventId
    {
        Alive,
        IgnoreInput,
        EnterDoor,
        Dead,
        EventMoving,
    }

    public enum AnimState
    {
        Front,
        Back,
        Left,
        Right,
        Wait
    }

    internal bool isRunning = false;
    internal float walkSpeed;
    internal float runSpeed;

    internal Vector2 inputVec;
    private InputComponent input;
    private AudioComponent audio;
    private AnimationComponent animation;
    internal AnimState animState=AnimState.Front;
    // ステートマシン変数の定義、もちろんコンテキストは Player クラス
    private ImtStateMachine<Player> stateMachine;
    // internal Player self = null;

    private AudioClip deathSound;
    private AudioClip footstepSound;
    private Vector3 currentInputVec = Vector3.zero;
    private Vector3 previousInputVec = Vector3.zero;
    internal bool isPause { private get; set; } = false;
    internal Animator animatorTemp = null;
    internal Vector2 futuerInputVec { private get; set; } = Vector2.zero;
    private float enterDoorReleaseTime = 0f;

    /* SoundMNG From External Library */
    private float FadeInTime = 0.5f;
    // フェードアウト時間の設定（秒）
    private float FadeOutTime= 0.1f;
    // 現在のボリューム計算用
    private float SoundTime;
    private float MaxVol;
    // private bool useFootstepSound = false;
    private bool isPlaying = true;
    // private Vector3 fixedInputVec = Vector3.zero;

    /* External Moving */
    // internal bool isExternalMoving { private get; set; } = false;

    // BGM状態管理
    public enum Audio_STATE
    {
        WAIT,
        FADE_IN,
        NOW_PLAY,
        FADE_OUT,
        FADE_STOP,
        PAUSE,
        END,
    }
    private Audio_STATE _audio_state;
    /* SoundMNG From External Library End */

    public Player(InputComponent input, Animator animator, AudioSource audioSource,
        float walkSpeed, float runSpeed, AudioClip deathSound, AudioClip footstepSound,
        Player.AnimState animState=Player.AnimState.Front, bool isInSenario=false){
        this.walkSpeed = walkSpeed;
        this.runSpeed = runSpeed;
        this.input = input;
        this.animState = animState;
        this.animation = new PlayerAnimationComponent(animator, animState);
        this.audio = new AudioComponent(audioSource);
        this.deathSound = deathSound;
        this.footstepSound = footstepSound;
        this.MaxVol = PlayerSceneData.seVolume;

        if(footstepSound != null) audioSource.clip = footstepSound;

        // ステートマシンの遷移テーブルを構築（コンテキストのインスタンスはもちろん自分自身）
        stateMachine = new ImtStateMachine<Player>(this);
        stateMachine.AddTransition<AliveState, DeadState>((int)StateEventId.Dead);
        stateMachine.AddTransition<AliveState, IgnoreInputState>((int)StateEventId.IgnoreInput);
        stateMachine.AddTransition<AliveState, EnterDoorState>((int)StateEventId.EnterDoor);
        stateMachine.AddTransition<EnterDoorState, IgnoreInputState>((int)StateEventId.IgnoreInput);
        stateMachine.AddTransition<IgnoreInputState, AliveState>((int)StateEventId.Alive);

        // For Scenario
        Debug.Log("isInSenario: "+isInSenario);
        if (isInSenario){
            stateMachine.SetStartState<IgnoreInputState>();
            isPause = true;
            }
        else{
            stateMachine.SetStartState<AliveState>();
            }
        
    }

    // public void Init(Player player){
    //     self = player;
    // }

    public void Update(){
        stateMachine.Update();
    }

    public void FixedUpdate(Player player, Rigidbody2D rb2D){
        // if(isExternalMoving) return;
        currentInputVec = player.inputVec;
        input.FixedUpdate(player, rb2D);
        animation.FixedUpdate(player);
    }

    // public bool FixedInputVec(){
    //     return input.FixedInputVec();
    // }

    public void OnCollisionEnter2D(Vector3 inputVec){
        // previousInputVec = inputVec;
        input.OnCollisionEnter2D(inputVec);
    }

    public void OnCollisionExit2D(){
        // previousInputVec = Vector3.zero;
        input.OnCollisionExit2D();
    }

    public void ChangeDeathSound(AudioClip clip){
        deathSound = clip;
    }

    public void Alive(){
        stateMachine.SendEvent((int)StateEventId.Alive);
    }

    public void IgnoreInput(){
        Debug.Log("IgnoreInput()");
        inputVec = Vector2.zero;
        stateMachine.SendEvent((int)StateEventId.IgnoreInput);
    }

    public void EnterDoor(float minimumWaitSeconds = 0f){
        audio.Stop();
        inputVec = Vector2.zero;
        enterDoorReleaseTime = Time.time + Mathf.Max(0f, minimumWaitSeconds);
        stateMachine.SendEvent((int)StateEventId.EnterDoor);
    }

    public void Dead(){
        if(isPlaying){
            isPlaying = false;
            inputVec = Vector2.zero;
            stateMachine.SendEvent((int)StateEventId.Dead);
            // Debug.Log("Dead() audio.stop before: "+audio.audioSource.volume);
            audio.Stop();   //FootStepの音を止めるために使用
            audio.SetVolume(MaxVol);    // 死んだ時の音を再生するときはMaxVolで
            // Debug.Log("Dead() audio.stop after: "+audio.audioSource.volume);
            audio.PlayOneShot(deathSound);  //死んだ時の音を再生. DeadStateから移動
        }
        // inputVec = Vector2.zero;
        // stateMachine.SendEvent((int)StateEventId.Dead);
        // // Debug.Log("Dead() audio.stop before: "+audio.audioSource.volume);
        // audio.Stop();   //FootStepの音を止めるために使用
        // audio.SetVolume(MaxVol);    // 死んだ時の音を再生するときはMaxVolで
        // // Debug.Log("Dead() audio.stop after: "+audio.audioSource.volume);
        // audio.PlayOneShot(deathSound);
    }

    private class AliveState : ImtStateMachine<Player>.State
    {
        protected override void Enter()
        {
            Debug.Log("AliveState: Enter()");
        }
        protected override void Update(){
            if(Context.isPause) return;
            Context.input.Update(Context);
            // if(Context.footstepSound == null) return;
            // if(!Context.useFootstepSound) return;
            if(Context.audio.audioSource.clip == null) return;


            if(Context.currentInputVec == Vector3.zero){
                Context.audio.Stop();
            } else {                
            if (!Context.audio.isPlaying()) {
                Context.audio.PlayLoop();
                Context.PlayFaideIn();
            }
            }
            
            Context.AudioUpdate();
        }
    }

    private class DeadState : ImtStateMachine<Player>.State
    {
        protected override void Enter()
        {

        }
    }

    private class IgnoreInputState : ImtStateMachine<Player>.State
    {
        protected override void Enter()
        {
            Debug.Log("AliveState: Enter()");
        }

    }
    private class EnterDoorState : ImtStateMachine<Player>.State
    {
        protected override void Enter()
        {
            // Context.inputVec=Vector2.right;
        }
        protected override void Update(){
            // if(Context.isPause) return;
            // Context.input.Update(Context);
            // if(Context.footstepSound == null) return;


            // if(Context.currentInputVec == Vector3.zero){
            //     Context.audio.Stop();
            // } else {                
            // if (!Context.audio.isPlaying()) {
            //     Context.audio.PlayLoop();
            //     Context.PlayFaideIn();
            // }
            // }
            
            // Context.AudioUpdate();
            if(Time.time < Context.enterDoorReleaseTime){
                return;
            }

            if(Context.animatorTemp == null){
                Context.inputVec=Context.futuerInputVec;
                return;
            }

            if(Context.animatorTemp.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f){
                Context.inputVec=Context.futuerInputVec;
            }
            // else
            // {
            //     Debug.Log("333333333333333333333333333");
            // }
        }
    }

    public void InputVecZero(){
        inputVec = Vector2.zero;
    }

    private bool VerifyInputVec(){
        // Debug.Log("PlayerInputComponent: OnCollisionEnter2DInner");
        // Debug.Log("PlayerInputComponent: "+previousInputVec+", "+ currentInputVec);
        if(previousInputVec.x > 0 && previousInputVec.y > 0){    //右上
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y < 0){         //左下
                return true;
            }
        }
        else if(previousInputVec.x > 0 && previousInputVec.y < 0){//右下
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y > 0){         //左上
                return true;
            }
        }
        else if(previousInputVec.x < 0 && previousInputVec.y > 0){//左上
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y < 0){         //右下
                return true;
            }
        }
        else if(previousInputVec.x < 0 && previousInputVec.y < 0){//左下
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y > 0){         //右上
                return true;
            }
        }

        else if(previousInputVec.x == 0 && previousInputVec.y > 0){//上
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y < 0){         //右下
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y < 0){         //左下
                return true;
            }
        }
        else if(previousInputVec.x == 0 && previousInputVec.y < 0){//下
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y > 0){         //右上
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y > 0){         //左上
                return true;
            }
        }
        else if(previousInputVec.x > 0 && previousInputVec.y == 0){//右
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y > 0){         //左上
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y < 0){         //左下
                return true;
            }
        }
        else if(previousInputVec.x > 0 && previousInputVec.y == 0){//左
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y > 0){         //右上
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y < 0){         //右下
                return true;
            }
        }
        else{
            return true;
        }
        return false;
    }

    private void PlayFaideIn(){
        SoundTime = 0f;
        // Debug.Log(SoundTime);
        _audio_state = Audio_STATE.FADE_IN;
        audio.SetVolume(0f);
    }

    private void AudioUpdate()
    {
        // Debug.Log("3333333");
        switch (_audio_state)
        {
            // フェードイン処理
            case Audio_STATE.FADE_IN:
                // if (FadeInTime >= footstepSound.length)
                // {
                //     SoundTime += Time.deltaTime;
                //     if (SoundTime >= footstepSound.length * 0.9f)
                //     {
                //         SoundTime = footstepSound.length * 0.9f;
                //         _audio_state = Audio_STATE.NOW_PLAY;
                //     }
                //     audio.SetVolume(SoundTime / (footstepSound.length * 0.9f) * MaxVol);
                // }
                // else
                // {
                //     SoundTime += Time.deltaTime;
                //     if(SoundTime >= FadeInTime)
                //     {
                //         SoundTime = FadeInTime;
                //         _audio_state = Audio_STATE.NOW_PLAY;
                //     }
                //     audio.SetVolume(SoundTime / FadeInTime * MaxVol);
                // }
                if(FadeInTime > 0.0f){
                    SoundTime += Time.deltaTime;
                    if(SoundTime >= FadeInTime)
                    {
                        SoundTime = FadeInTime;
                        _audio_state = Audio_STATE.NOW_PLAY;
                        audio.SetVolume(MaxVol);
                    }
                    // Debug.Log("SoundTime: "+SoundTime / FadeInTime * MaxVol);
                    audio.SetVolume(SoundTime / FadeInTime * MaxVol);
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
            case Audio_STATE.FADE_OUT:
                // Debug.Log("BGM_STATE.FADE_OUT");
                if(FadeOutTime > 0.0f)
                {
                    SoundTime -= Time.deltaTime;
                    if (SoundTime <= 0.0f)
                    {
                        SoundTime = 0.0f;
                        if (audio.isPlaying()) {
                            audio.Pause();
                        }
                    }
                    audio.SetVolume(SoundTime / FadeOutTime * MaxVol);
                }

                if (!audio.isPlaying())
                {
                    _audio_state = Audio_STATE.END;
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

    /* Audio Component */
    public void ChangeAudioComponentClip(AudioClip clip){
        audio.audioSource.clip = clip;
    }
    /* Audio Component End */
}
