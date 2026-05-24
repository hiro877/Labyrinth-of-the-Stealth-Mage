using System.Collections;
using UnityEngine;
using IceMilkTea.Core;
using Unity.Mathematics;
using Hiro877.Utils;
using System.Collections.Generic;
using UnityEngine.UI;
public class EchoChamberController : MonoBehaviour
{
    [SerializeField] public bool isInfinity = false;
    [SerializeField] private GameObject echOn;
    [SerializeField] private GameObject echOff;
    // private GameObject rotWalls;
    // private Tilemap rotWallsTilemap;
    [SerializeField] private AudioClip echoSound;
    private AudioSource audioSource;
    [SerializeField] private ParticleSystem echoParticle;
    private CircleCollider2D echoColider;
    private EchoChamberComponent echoChamber;

    // Echo中に変動するFlag
    private bool canEchoButton = true;
    private bool isFirstRestore = true;
    private bool canRestoreEchoNum = true; //true
    private bool isReset = false;

    [SerializeField] CircleCollider2D collider;
    private ParticleSystem[] echoParticleChildren;
    private bool ignoreEcho = false;
    // private bool isEndGame = false;
    // [SerializeField] public bool isInfinity{private get; set;}=false;
    private float blinkInterval = 0.5f;
    private Coroutine blinkCoroutine;
    private bool isChallengeMode = false;


    void Start(){
        /*
        rotWalls = GameObject.FindWithTag("RotatingWallsTilemap");
        rotWallsTilemap = rotWalls.GetComponent<Tilemap>();*/

        audioSource = GetComponent<AudioSource>();
        // echOn = GameObject.FindWithTag("EchoOn");
        echoChamber = new EchoChamberComponent(echOn);
        echoColider = echoParticle.GetComponent<CircleCollider2D>();

        /* [Diffculty] ChallengeMode */
        if(PlayerSceneData.isChallengeMode){
            // Change EchoParticleSystem Size
            echoParticleChildren = new ParticleSystem[echoParticle.transform.childCount];
            for (int i = 0; i < echoParticle.transform.childCount; i++)
            {
                echoParticleChildren[i] = echoParticle.transform.GetChild(i).gameObject.GetComponent<ParticleSystem>();
                echoParticleChildren[i].startSize *= 0.5f;
            }

            // Disable Echo On/Off Objects
            for (int i = 0; i < echOn.transform.childCount; i++)
            {
                if(i==1)continue;
                echOn.transform.GetChild(i).gameObject.SetActive(false);
                echOff.transform.GetChild(i).gameObject.SetActive(false);
            }
            echoChamber.SetChallengeMode(true);
        }

        ignoreEcho = PlayerSceneData.isInSenario;   // For Timeline

        /* RotatingWallsの位置を取得. colorを操作できるように初期化する */
        /*
        int i = 0;
        foreach (var position in rotWallsTilemap.cellBounds.allPositionsWithin) {
            i++;
            if (!rotWallsTilemap.HasTile(position)) {
                continue;
            }
 
            var color = rotWallsTilemap.GetColor(position);
            color.a = 0.0f;
            rotWallsTilemap.SetTileFlags(position, TileFlags.None);
            rotWallsTilemap.SetColor(position, color);
        }*/
    }

    private void EnsureInitialized(){
        if(audioSource == null){
            audioSource = GetComponent<AudioSource>();
        }

        if(echoChamber == null){
            echoChamber = new EchoChamberComponent(echOn);
        }

        if(echoColider == null && echoParticle != null){
            echoColider = echoParticle.GetComponent<CircleCollider2D>();
        }
    }

    private void FixedUpdate() {
        EnsureInitialized();
        if(echoChamber == null || echoParticle == null || echoColider == null){
            return;
        }

        if(isInfinity){
            if(!canEchoButton){
                echoChamber.FixedUpdate(echoParticle.time, echoColider);
            }
            return;
        }
        // Debug.Log(echoChamber.GetStackCount());

        // if(echoChamber.GetStackCount() != 0 && !isFirstRestore){
        //     if(canRestoreEchoNum){
        //         canRestoreEchoNum = false;
        //         StartCoroutine(RestoreEchoNum());
        //     }
        // }
        if(!canEchoButton){
            echoChamber.FixedUpdate(echoParticle.time, echoColider);
        }
    }

    public void OnClick(){
        EnsureInitialized();
        if(ignoreEcho) return;
        if(isInfinity){
            EchoInfinity();
            return;
        }
        if (canEchoButton && collider != null && audioSource != null && echoParticle != null){
            if(echoChamber.GetCurrentEchoNum() < 0){
                return;
            }
            collider.enabled = true;
            canEchoButton = false;
            audioSource.PlayOneShot(echoSound);
            echoParticle.Play();
            echoChamber.OnClick();
        }

    }

    public void OnClickCP(){
        EnsureInitialized();
        if(ignoreEcho) return;
        if (canEchoButton && collider != null && audioSource != null && echoParticle != null){
            // if(CheckPointManager.instance.GetIsOnEventObjects()){
            //     CheckPointManager.instance.JumpHint();
            //     return;
            // }
            if(CheckPointManager.instance.TryEventAction()){
                return;
            }
            collider.enabled = true;
            canEchoButton = false;
            audioSource.PlayOneShot(echoSound);
            echoParticle.Play();
            // echoChamber.OnClick();
        }

    }
    private void EchoInfinity(){
        EnsureInitialized();
        if (canEchoButton && collider != null && audioSource != null && echoParticle != null){
            collider.enabled = true;
            canEchoButton = false;
            audioSource.PlayOneShot(echoSound);
            echoParticle.Play();
        }
    }
    private void OnParticleSystemStopped(){
        // Debug.Log("パーティクル終わったよ！");
        // SetAlphaOfAllRotWalls(rotWallsTilemap, 0f);
        EnsureInitialized();
        if(echoChamber == null || collider == null){
            return;
        }
        canEchoButton = true;
        collider.enabled = false;

        // in Fixing
        // if( !isInfinity && isFirstRestore ){
        //     isFirstRestore = false;
        //     canRestoreEchoNum = false;
        //     echoChamber.RestoreEchoNum();
        //     // StartCoroutine(RestoreEchoNum());    // 12_29
            
        // }
        if(echoChamber.GetStackCount() == echoChamber.GetMaxEchoNum()){
            Debug.Log(echoChamber.GetMaxEchoNum());
            isReset = true;
            canEchoButton = false;
            echoChamber.RestoreAllEchoSlider();
            blinkCoroutine  = StartCoroutine(BlinkEchoImages(echoChamber.echoImages));
            // StartCoroutine(ResetEchoNum());
            return;
        }
        if( !isInfinity ){
            // isFirstRestore = false;
            // canRestoreEchoNum = false;
            echoChamber.RestoreEchoNum();
            // StartCoroutine(RestoreEchoNum());    // 12_29
            
        }
    }

    public IEnumerator BlinkEchoImages(Image[] images)
    {
        while (true)
        {
            for (int i = 0; i < images.Length; i++)
            {
                images[i].enabled = !images[i].enabled;
            }
            // imageToBlink.enabled = !imageToBlink.enabled;
            yield return new WaitForSeconds(blinkInterval);
        }
    }

    private void StopBlinkEchoImages(){
        if(blinkCoroutine == null) return;
        StopCoroutine(blinkCoroutine);
        blinkCoroutine = null;
        // for (int i = 0; i < echoChamber.echoImages.Length; i++)
        // {
        //     echoChamber.echoImages[i].enabled = true;
        // }
    }

    // private void RestoreEchoNumGradually()
    // {
    //     if(isEndGame  || isReset) return;   //TODO
    //     echoChamber.RestoreEchoNum();
    //     canRestoreEchoNum = true;
    //     //Fix
    //     if(echoChamber.GetStackCount() == 0){
    //         isFirstRestore = true;
    //     }

    // }
    // private IEnumerator RestoreEchoNum()
    // {
    //     yield return new WaitForSeconds(7f);    // 08/30 WaitForSeconds(8f)
    //     if(isEndGame  || isReset) yield break;
    //     // echoChamber.RestoreEchoNum();    // 12_29
    //     canRestoreEchoNum = true;
    //     //Fix
    //     if(echoChamber.GetStackCount() == 0){
    //         isFirstRestore = true;
    //     }

    //     yield return null;
    // }

    // private IEnumerator ResetEchoNum()
    // {
    //     yield return new WaitForSeconds(10f);
    //     if(isEndGame) yield break;
    //     while (echoChamber.GetStackCount() != 0)
    //     {
    //         echoChamber.RestoreEchoNum();
    //     }
    //     isFirstRestore = true;
    //     canRestoreEchoNum = true;
    //     canEchoButton = true;
    //     isReset = false;

    //     yield return null;
    // }

    // private void RestoreEchoNum(GameObject obj)
    // {
    //     obj.SetActive(true);
    // }

    public void IgnoreClick(){
        Debug.Log("IgnoreClick===============");
        ignoreEcho = true;
    }

    public void ResumeClick(){
        Debug.Log("ResumeClick===============");
        ignoreEcho = false;
    }
    public void EndGame(){
        /* Playerが死んだ時、またはGoalした時 */
        EnsureInitialized();
        ignoreEcho = true;
        // isEndGame = true;
        if(echoParticle != null){
            echoParticle.Pause();
        }
        echoChamber?.StopEcho();
        StopBlinkEchoImages();
    }

    public float GetColliderRadius(){
        EnsureInitialized();
        if(echoColider == null){
            return 0f;
        }
        // Debug.Log("GetColliderRadius: " + echoColider.radius);
        return echoColider.radius;
    }
    public void SendFinishedRestoredEcho(){
        EnsureInitialized();
        if(echoChamber == null){
            return;
        }
        // From EchoSlider.cs
        echoChamber.SendFinishedRestoredEcho();
        if(isReset){
            if(echoChamber.GetStackCount() == 0){
                isReset = false;
                canEchoButton = true;
                StopBlinkEchoImages();
                echoChamber.SendFinishedRestoredAllEcho();
            }
        }
    }

    public void DoEchoChamber(){
        // Debug.Log("DoEchoChamber");
        EnsureInitialized();
        if (canEchoButton && collider != null && audioSource != null && echoParticle != null){
            collider.enabled = true;
            canEchoButton = false;
            audioSource.PlayOneShot(echoSound);
            echoParticle.Play();
        }
    }

    public void ConsecutiveDoEchoChamber(float startTime, float repeatTIme){
        InvokeRepeating("DoEchoChamber", startTime, repeatTIme);
    }
    public void CancelInvokeEchoChamber(){
        CancelInvoke("DoEchoChamber");
    }

    // public void OnChallengeMode(){
    //     // Change EchoParticleSystem Size
    //     echoParticleChildren = new ParticleSystem[echoParticle.transform.childCount];
    //     for (int i = 0; i < echoParticle.transform.childCount; i++)
    //     {
    //         echoParticleChildren[i] = echoParticle.transform.GetChild(i).gameObject.GetComponent<ParticleSystem>();
    //         echoParticleChildren[i].startSize *= 0.5f;
    //     }

    //     // Disable Echo On/Off Objects
    //     for (int i = 0; i < echOn.transform.childCount; i++)
    //     {
    //         if(i==1)continue;
    //         echOn.transform.GetChild(i).gameObject.SetActive(false);
    //         echOff.transform.GetChild(i).gameObject.SetActive(false);
    //     }
    // }
    // public void OffChallengeMode(){
    //     // Change EchoParticleSystem Size
    //     echoParticleChildren = new ParticleSystem[echoParticle.transform.childCount];
    //     for (int i = 0; i < echoParticle.transform.childCount; i++)
    //     {
    //         echoParticleChildren[i] = echoParticle.transform.GetChild(i).gameObject.GetComponent<ParticleSystem>();
    //         echoParticleChildren[i].startSize *= 2f;
    //     }

    //     // Disable Echo On/Off Objects
    //     for (int i = 0; i < echOn.transform.childCount; i++)
    //     {
    //         if(i==1)continue;
    //         echOn.transform.GetChild(i).gameObject.SetActive(true);
    //         echOff.transform.GetChild(i).gameObject.SetActive(true);
    //     }
    // }
}
