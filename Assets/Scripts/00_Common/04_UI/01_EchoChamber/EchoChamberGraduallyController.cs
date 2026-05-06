// using System.Collections;
// using UnityEngine;
// using IceMilkTea.Core;
// using Unity.Mathematics;
// using Hiro877.Utils;
// using System.Collections.Generic;
// using UnityEngine.UI;

// public class EchoChamberGraduallyController : MonoBehaviour
// {

//     private enum StateEventId
//     {
//         Pool,
//         Echo,
//         Restore,
//         Reset,
//         Stop,
//         Infinity,
//     }
//     private ImtStateMachine<EchoChamberController> stateMachine;

//     [SerializeField] public bool isInfinity = false;
//     [SerializeField] private GameObject echOn;
//     [SerializeField] private GameObject echOff;
//     // private GameObject rotWalls;
//     // private Tilemap rotWallsTilemap;
//     [SerializeField] private AudioClip echoSound;
//     private AudioSource audioSource;
//     [SerializeField] private ParticleSystem echoParticle;
//     private CircleCollider2D echoColider;
//     // private EchoChamberComponent echoChamber;

//     // Echo中に変動するFlag
//     private bool canEchoButton = true;
//     private bool isFirstRestore = true;
//     private bool canRestoreEchoNum = true; //true
//     private bool isReset = false;

//     [SerializeField] CircleCollider2D collider;
//     private ParticleSystem[] echoParticleChildren;
//     private bool ignoreEcho = false;
//     private bool isEndGame = false;
//     // [SerializeField] public bool isInfinity{private get; set;}=false;

//     /* Restore */
//     // private float restoreTimer=0f;
//     // private float restoreInterval=7f;
//     /* Resore End */
    
//     /* EchoChamberComponent */
//     private GameObject[] echoNumList;
//     private int currentEchoNum = 0;
//     private int maxEchoNum = 0;
//     private Stack<int> echoStack = new Stack<int>();

//     private float echoRange = 0f;
//     private float echoRangeWeight = 1f;
//     /* EchoChamberComponent End */

//     /* EchoSlider */
//     private float echoTimer=0f;
//     private float echoRestoreTime=7f;
//     private float echoInterval=1f;
//     private bool isRestore = false;
//     private Slider echoSlider;
//     /* EchoSlider */

//     void Start(){
//         stateMachine = new ImtStateMachine<EchoChamberController>(this);
//         /* 1F(Observing) */
//         // stateMachine.AddTransition<ObservingState, ChasingState>((int)StateEventId.Chasing);
//         // stateMachine.AddAnyTransition<GameOverState>((int)StateEventId.GameOver);

//         // stateMachine.SetStartState<ObservingState>();
//         stateMachine.AddTransition<PoolState, EchoState>((int)StateEventId.Echo);
//         stateMachine.AddTransition<EchoState, RestoreState>((int)StateEventId.Restore);
//         stateMachine.AddTransition<RestoreState, PoolState>((int)StateEventId.Stop);
//         stateMachine.AddTransition<RestoreState, PoolState>((int)StateEventId.Pool);
//         // For MapScene
//         stateMachine.AddTransition<PoolState, InfinityState>((int)StateEventId.Infinity);

//         stateMachine.AddAnyTransition<StopState>((int)StateEventId.Stop);
//         stateMachine.SetStartState<PoolState>();


//         audioSource = GetComponent<AudioSource>();
//         // echoChamber = new EchoChamberComponent(echOn);
//         echoColider = echoParticle.GetComponent<CircleCollider2D>();

//         /* [Diffculty] ChallengeMode */
//         if(PlayerSceneData.isChallengeMode){
//             // Change EchoParticleSystem Size
//             echoParticleChildren = new ParticleSystem[echoParticle.transform.childCount];
//             for (int i = 0; i < echoParticle.transform.childCount; i++)
//             {
//                 echoParticleChildren[i] = echoParticle.transform.GetChild(i).gameObject.GetComponent<ParticleSystem>();
//                 echoParticleChildren[i].startSize *= 0.5f;
//             }

//             // Disable Echo On/Off Objects
//             for (int i = 0; i < echOn.transform.childCount; i++)
//             {
//                 if(i==1)continue;
//                 echOn.transform.GetChild(i).gameObject.SetActive(false);
//                 echOff.transform.GetChild(i).gameObject.SetActive(false);
//             }
//         }

//         /* For EchoChamberComponent */
//         InitEchoNum(echOn);
//     }

//     private void FixedUpdate() {
//         stateMachine.Update();



//         // if(isInfinity){
//         //     if(!canEchoButton){
//         //         echoChamber.FixedUpdate(echoParticle.time, echoColider);
//         //     }
//         //     return;
//         // }

//         // if(echoChamber.GetStackCount() != 0 && !isFirstRestore){
//         //     if(canRestoreEchoNum){
//         //         canRestoreEchoNum = false;
//         //         StartCoroutine(RestoreEchoNum());
//         //     }
//         // }
//         // if(!canEchoButton){
//         //     echoChamber.FixedUpdate(echoParticle.time, echoColider);
//         // }
//     }

//     public void OnClick(){
//         if(ignoreEcho) return;
//         if(isInfinity){
//             EchoInfinity();
//             return;
//         }
//         if (canEchoButton){
//             if(GetCurrentEchoNum() < 0){
//                 return;
//             }
//             collider.enabled = true;
//             canEchoButton = false;
//             audioSource.PlayOneShot(echoSound);
//             echoParticle.Play();
//             // echoChamber.OnClick();
//             stateMachine.SendEvent((int)StateEventId.Echo);
//         }

//     }

//     public void OnClickCP(){
//         if(ignoreEcho) return;
//         if (canEchoButton){
//             if(CheckPointManager.instance.TryEventAction()){
//                 return;
//             }
//             collider.enabled = true;
//             canEchoButton = false;
//             audioSource.PlayOneShot(echoSound);
//             echoParticle.Play();
//         }

//     }
//     private void EchoInfinity(){
//         if (canEchoButton){
//             collider.enabled = true;
//             canEchoButton = false;
//             audioSource.PlayOneShot(echoSound);
//             echoParticle.Play();
//         }
//     }
//     private void OnParticleSystemStopped(){
//         Debug.Log("パーティクル終わったよ！");
//         canEchoButton = true;
//         collider.enabled = false;

//         // in Fixing
//         if( !isInfinity && isFirstRestore ){
//             isFirstRestore = false;
//             canRestoreEchoNum = false;
//             // StartCoroutine(RestoreEchoNum());
            
//             stateMachine.SendEvent((int)StateEventId.Restore);
//         }
//         if(GetStackCount() == GetMaxEchoNum()){
//             Debug.Log(GetMaxEchoNum());
//             isReset = true;
//             canEchoButton = false;
//             StartCoroutine(ResetEchoNum());
//         }
//     }
//     private IEnumerator RestoreEchoNum()
//     {
//         yield return new WaitForSeconds(7f);    // 08/30 WaitForSeconds(8f)
//         if(isEndGame  || isReset) yield break;
//         RestoreEchoNum();   // EchoChamberComponent
//         canRestoreEchoNum = true;
//         //Fix
//         if(GetStackCount() == 0){
//             isFirstRestore = true;
//         }

//         yield return null;
//     }

//     private IEnumerator ResetEchoNum()
//     {
//         yield return new WaitForSeconds(10f);
//         if(isEndGame) yield break;
//         while (GetStackCount() != 0)
//         {
//             RestoreEchoNum();
//         }
//         isFirstRestore = true;
//         canRestoreEchoNum = true;
//         canEchoButton = true;
//         isReset = false;

//         yield return null;
//     }

//     public void IgnoreClick(){
//         ignoreEcho = true;
//     }

//     public void ResumeClick(){
//         ignoreEcho = false;
//     }
//     public void EndGame(){
//         /* Playerが死んだ時、またはGoalした時 */
//         ignoreEcho = true;
//         isEndGame = true;
//         echoParticle.Pause();
//     }

//     public float GetColliderRadius(){
//         return echoColider.radius;
//     }



//     private class PoolState : ImtStateMachine<EchoChamberController>.State
//     {
//         protected override void Enter(){
//             // if(Context.DEBUG) Debug.Log("ObservingState: Enter, "+Context.enemyId);
//             Debug.Log("PoolState: Enter");
//         }

//         protected override void Update(){

//         }
//     }
//     private class EchoState : ImtStateMachine<EchoChamberController>.State
//     {
//         protected override void Enter(){
//             // if(Context.DEBUG) Debug.Log("ObservingState: Enter, "+Context.enemyId);
//             Debug.Log("EchoState: Enter");
//             Context.OnClickEchoChamberComponent();
//             // Context.echoStack.Push(Context.currentEchoNum);
//             // Context.currentEchoNum --;
//             // Context.echoSlider.value = 1f;
//         }

//         protected override void Update(){
//             Context.TransitionCollider();

//         }
//     }
//     private class RestoreState : ImtStateMachine<EchoChamberController>.State
//     {
//         protected override void Enter(){
//             // if(Context.DEBUG) Debug.Log("ObservingState: Enter, "+Context.enemyId);
//             Debug.Log("RestoreState: Enter");
//             // Context.restoreTimer=0f;
//             Context.echoTimer = 0;
//             // Context.echoSlider = Context.echoNumList[Context.currentEchoNum].transform.GetChild(0).GetComponent<Slider>();
//         }

//         protected override void Update(){
//             // Context.restoreTimer += Time.deltaTime;
//             Context.RestoreSlider();

//             // if (Context.restoreTimer < Context.restoreInterval ) return;
//             // Context.stateMachine.SendEvent((int)StateEventId.Pool);
            
//         }
//     }
//     private class StopState : ImtStateMachine<EchoChamberController>.State
//     {
//         protected override void Enter(){
//             // if(Context.DEBUG) Debug.Log("ObservingState: Enter, "+Context.enemyId);
//             Debug.Log("StopState: Enter");
//         }

//         protected override void Update(){

//         }
//     }
//     private class InfinityState : ImtStateMachine<EchoChamberController>.State
//     {
//         protected override void Enter(){
//             // if(Context.DEBUG) Debug.Log("ObservingState: Enter, "+Context.enemyId);
//             Debug.Log("InfinityState: Enter");
//         }

//         protected override void Update(){

//         }
//     }


//     /* ================================================================================ */

//     /* For EchoChamberComponent */
//     private void InitEchoNum(GameObject echoNum)
//     {
//         if(echoNum == null){
//             // Scene is CheckPoint.
//             Debug.Log("Scene is CheckPoint.");
//             return;
//         }

//         if(PlayerSceneData.isChallengeMode){
//             currentEchoNum = 1;
//             maxEchoNum = currentEchoNum;
//             echoNumList = new GameObject[currentEchoNum];
//             echoNumList[0] = echoNum.transform.GetChild(1).gameObject;
//             currentEchoNum--;
//             // Debug.Log("maxEchoNum: "+maxEchoNum);
//             echoRangeWeight *= 0.5f; 
//         }
//         else{
//             currentEchoNum = echoNum.transform.childCount;
//             maxEchoNum = currentEchoNum;
//             echoNumList = new GameObject[currentEchoNum];

//             for (int i = 0; i < echoNum.transform.childCount; i++)
//             {
//                 echoNumList[i] = echoNum.transform.GetChild(i).gameObject;
//             }
//             currentEchoNum--;
//         }

//         // Debug.Log(maxEchoNum);
//     }
//     private void OnClickEchoChamberComponent(){
//         // GameUtils.SetAlpha(echoNumList[currentEchoNum].GetComponent<SpriteRenderer>(), 0f); //Sprite
//         // GameUtils.SetAlphaUiImage(echoNumList[currentEchoNum].GetComponent<Image>(), 0f);    //12_29
//         // EchoSlider echoSlider = echoNumList[currentEchoNum].transform.GetChild(0).GetComponent<EchoSlider>();
//         // echoSlider.RestoreEcho();


//         /* EchoSliderでEchoNumを隠す */
//         echoSlider = echoNumList[currentEchoNum].transform.GetChild(0).GetComponent<Slider>();
//         echoSlider.value = 1f;

//         /* EchoNumを１つ削除 */
//         echoStack.Push(currentEchoNum);
//         currentEchoNum --;
//     }

//     private void TransitionCollider(){
//         float particleTime = echoParticle.time;
//         if(particleTime < 0.1f){
//             // echoColider.radius = 0.0001f*echoRangeWeight;
//             echoRange = 0f;
//         }
//         else if(particleTime < 0.15f){
//             // echoColider.radius = 1.3f*echoRangeWeight;
//             // echoRange = 5f;
//             echoColider.radius = 1.3f*echoRangeWeight;
//             echoRange = 7f;
//         }
//         else if(particleTime < 0.2f){
//             // echoColider.radius = 2f*echoRangeWeight;
//             // echoRange = 8f;
//             echoColider.radius = 2f*echoRangeWeight;
//             echoRange = 13f;
//         }
//         else if(particleTime < 2.8f){
//             // echoColider.radius = 4f*echoRangeWeight;
//             // echoRange = 16f;
//             echoColider.radius = 5f*echoRangeWeight;
//             echoRange = 25f;
//         }
//         else{
//             echoColider.radius = 0.0001f;
//             echoRange = 0f;
//         }
//     }

//     // private void PushStack(int puchEchoNum){
//     //     echoStack.Push(puchEchoNum);
//     // }

//     private int GetStackCount(){
//         return echoStack.Count;
//     } 

//     private int GetCurrentEchoNum(){
//         return currentEchoNum;
//     } 

//     private void PopStack(){
//         currentEchoNum++;
//         Debug.Log("PopStack: "+echoStack.Peek()+" "+currentEchoNum);
//         echoStack.Pop();
//         // return echoStack.Pop();
//     }

//     private void RestoreEchoNumEchoChamberComponent(){        
//         PopStack();
//         canRestoreEchoNum = true;
//         //Fix
//         if(echoStack.Count == 0){
//             isFirstRestore = true;
//         }
//         else if(echoStack.Count == maxEchoNum){
//             stateMachine.SendEvent((int)StateEventId.Pool);
//         }
//         else{
            
//         }
//     }

//     internal int GetMaxEchoNum(){
//         return maxEchoNum;
//     } 
//     /* EchoChamberComponent End*/

//     /* For RestoreSlider */
//     private void RestoreSlider() {
//         echoTimer += Time.deltaTime;

//         if (echoTimer < echoInterval ) return;
//         echoSlider.value -= echoInterval / echoRestoreTime;
//         echoTimer = 0;
//         if(echoSlider.value <= 0f){
//             echoSlider.value = 0f;
//             Debug.Log("RestoreSlider: "+echoSlider.value);
//             RestoreEchoNumEchoChamberComponent();
//         }
//     }
//     /* RestoreSlider End */
// }
