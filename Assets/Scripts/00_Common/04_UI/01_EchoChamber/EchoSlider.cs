using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EchoSlider : MonoBehaviour
{
    private float echoTimer=0f;
    private float echoRestoreTime=7f;
    private float echoInterval=1f;  //1f
    private bool isRestore = false;
    private float echoRestoreAllTime=6f;    //6f
    private float echoRestoreAllInterval=0.1f;
    private bool isRestoreAll = false;
    // public bool isRetored{get; private set;} = false;
    private Slider slider;
    private bool isChallengeMode = false;
    
    private void Start() {
        slider = GetComponent<Slider>();
    }
    private void FixedUpdate() {
        /* For ChallengeMode */
        // if(isChallengeMode){
        //     RestoreEchoAll();
        //     return;
        // }
        

        if(isRestoreAll){
            RestoreEchoAll();
        }
        else{
            RestoreEchoOne();
        }
        // if(!isRestore) return;
        // echoTimer += Time.deltaTime;

        // if (echoTimer < echoInterval ) return;
        // slider.value -= echoInterval / echoRestoreTime;
        // echoTimer = 0;
        // if(slider.value <= 0f){
        //     isRestore = false;
        //     slider.value = 0f;
        //     // isRetored=true;
        //     CanvasManager.instance.SendFinishedRestoredEcho();
        // }
    }

    private void RestoreEchoAll(){
        if(!isRestore) return;
        echoTimer += Time.deltaTime;

        if (echoTimer < 0.5f ) return;  //0.5f
        slider.value -= echoRestoreAllInterval;
        echoTimer = 0;
        if(slider.value <= 0f){
            isRestore = false;
            isRestoreAll = false;
            slider.value = 0f;
            // isRetored=true;
            CanvasManager.instance.SendFinishedRestoredEcho();
        }
    }

    private void RestoreEchoOne(){
        if(!isRestore) return;
        echoTimer += Time.deltaTime;

        if (echoTimer < echoInterval ) return;
        slider.value -= (1f) / echoRestoreTime;
        echoTimer = 0;
        if(slider.value <= 0f){
            isRestore = false;
            slider.value = 0f;
            // isRetored=true;
            CanvasManager.instance.SendFinishedRestoredEcho();
        }
    }

    public void RestoreEcho(){
        isRestore = true;
        // isRetored = false;
        // slider.value = 1f;
    }

    public void RestoreEchoContinue(float value, float continueTime){
        isRestore = true;
        slider.value = value;
        echoTimer = continueTime;
        // isRetored = false;
        // slider.value = 1f;
    }

    public void HideEcho(){
        slider.value = 1f;
    }

    public float GetSliderValue(){
        return slider.value;
    }
    public float GetEchotime(){
        return echoTimer;
    }

    public void ResetSlider(){
        slider.value = 1f;
        isRestore = false;
        echoTimer = 0;
        // isRetored = false;
    }

    public void ResetAllSlider(){
        Debug.Log("ResetAllSlider" + slider.value);
        // slider.value = 1f;
        isRestore = false;
        isRestoreAll = true;
        echoTimer = 0;
        /* For ChallengeMode */
        if(isChallengeMode){
            echoRestoreAllInterval = (slider.value) / (3*echoRestoreAllTime);
            return;
        }
        else{
            echoRestoreAllInterval = (slider.value) / echoRestoreAllTime;
        }
        // echoRestoreAllInterval = (slider.value) / echoRestoreAllTime;
    }

    public void Stop(){
        isRestore = false;
        isRestoreAll = false;
    }

    public void SetChallengeMode(bool isChallengeMode){
        this.isChallengeMode = isChallengeMode;
    }
}
