
using UnityEngine;
using System.Collections.Generic;
using Hiro877.Utils;
using UnityEngine.UI;
using System.Collections;

class EchoChamberComponent
{

    private GameObject[] echoNumList;
    private int currentEchoNum = 0;
    private int maxEchoNum = 0;
    private Stack<int> echoStack = new Stack<int>();

    private float echoRange = 0f;
    private float echoRangeWeight = 1f;
    private EchoSlider currentEchoSlider;
    public Image[] echoImages{get; private set;}
    

    ~EchoChamberComponent(){}
    public EchoChamberComponent(GameObject echoNum){
        InitEchoNum(echoNum);
    }
    // private virtual void Update(Player player){}
    // internal virtual void FixedUpdate(){}

    private void InitEchoNum(GameObject echoNum)
    {
        if(echoNum == null){
            // Scene is CheckPoint.
            Debug.Log("Scene is CheckPoint.");
            return;
        }

        if(PlayerSceneData.isChallengeMode){
            currentEchoNum = 1;
            maxEchoNum = currentEchoNum;
            echoNumList = new GameObject[currentEchoNum];
            echoNumList[0] = echoNum.transform.GetChild(1).gameObject;
            currentEchoNum--;
            // Debug.Log("maxEchoNum: "+maxEchoNum);
            echoRangeWeight *= 0.5f; 
        }
        else{
            currentEchoNum = echoNum.transform.childCount;
            maxEchoNum = currentEchoNum;
            echoNumList = new GameObject[currentEchoNum];

            for (int i = 0; i < echoNum.transform.childCount; i++)
            {
                echoNumList[i] = echoNum.transform.GetChild(i).gameObject;
            }
            currentEchoNum--;
        }

        echoImages = echoNum.GetComponentsInChildren<Image>();

        Debug.Log("maxEchoNum: "+maxEchoNum + " / "+currentEchoNum + " / "+echoNumList.Length + " / "+GetStackCount());
        // Debug.Log(maxEchoNum);
    }

    // internal virtual void FixedUpdate(float particleTime, CircleCollider2D echoColider) {}

    internal void FixedUpdate(float particleTime, CircleCollider2D echoColider) {

        TransitionCollider(particleTime, echoColider);
        // SetAlphaOfRotWalls(rotWallsTilemap, 1.0f, echoRange);

    }

    internal void OnClick(){
        // GameUtils.SetAlpha(echoNumList[currentEchoNum].GetComponent<SpriteRenderer>(), 0f); //Sprite
        // GameUtils.SetAlphaUiImage(echoNumList[currentEchoNum].GetComponent<Image>(), 0f);    //12_29
        // EchoSlider echoSlider = echoNumList[currentEchoNum].transform.GetChild(0).GetComponent<EchoSlider>();
        // echoSlider.HideEcho();
        // Debug.Log("OnClick: "+currentEchoNum + " / "+maxEchoNum);
        if(currentEchoNum < maxEchoNum-1){
            // 使用回数が２回目以降の沖(currentNum < 2)
            EchoSlider echoSlider = echoNumList[currentEchoNum+1].transform.GetChild(0).GetComponent<EchoSlider>();
            float sliderValue = echoSlider.GetSliderValue();
            float echoTime = echoSlider.GetEchotime();
            echoSlider.ResetSlider();
            

            echoSlider = echoNumList[currentEchoNum].transform.GetChild(0).GetComponent<EchoSlider>();
            echoSlider.RestoreEchoContinue(sliderValue, echoTime);
        }
        else{
            // 使用回数が１回目の時(currentNum == 2)
            EchoSlider echoSlider = echoNumList[currentEchoNum].transform.GetChild(0).GetComponent<EchoSlider>();
            echoSlider.HideEcho();
        }

        echoStack.Push(currentEchoNum);
        currentEchoNum --;
    }

    private void TransitionCollider(float particleTime, CircleCollider2D echoColider){
        if(particleTime < 0.1f){
            // echoColider.radius = 0.0001f*echoRangeWeight;
            echoRange = 0f;
        }
        else if(particleTime < 0.15f){
            // echoColider.radius = 1.3f*echoRangeWeight;
            // echoRange = 5f;
            echoColider.radius = 1.3f*echoRangeWeight;
            echoRange = 7f;
        }
        else if(particleTime < 0.2f){
            // echoColider.radius = 2f*echoRangeWeight;
            // echoRange = 8f;
            echoColider.radius = 2f*echoRangeWeight;
            echoRange = 13f;
        }
        else if(particleTime < 2.8f){
            // echoColider.radius = 4f*echoRangeWeight;
            // echoRange = 16f;
            echoColider.radius = 5f*echoRangeWeight;
            echoRange = 25f;
        }
        else{
            echoColider.radius = 0.0001f;
            echoRange = 0f;
        }
    }

    // private void PushStack(int puchEchoNum){
    //     echoStack.Push(puchEchoNum);
    // }

    internal int GetStackCount(){
        return echoStack.Count;
    } 

    internal int GetCurrentEchoNum(){
        return currentEchoNum;
    } 

    private int PopStack(){
        currentEchoNum++;
        return echoStack.Pop();
    }

    internal void RestoreEchoNum(){
        // GameUtils.SetAlpha(echoNumList[PopStack()].GetComponent<SpriteRenderer>(), 255f); //Sprite
        // GameUtils.SetAlphaUiImage(echoNumList[PopStack()].GetComponent<Image>(), 255f);
        Debug.Log("RestoreEchoNum: "+currentEchoNum + " / "+maxEchoNum);
        
        if(currentEchoNum < maxEchoNum-2){
            // 使用回数が２回目以降の沖(currentNum < 1)
            EchoSlider echoSlider = echoNumList[currentEchoNum+1].transform.GetChild(0).GetComponent<EchoSlider>();
            float sliderValue = echoSlider.GetSliderValue();
            float echoTime = echoSlider.GetEchotime();
            echoSlider.ResetSlider();

            echoSlider = echoNumList[echoStack.Peek()].transform.GetChild(0).GetComponent<EchoSlider>();
            echoSlider.RestoreEchoContinue(sliderValue, echoTime);
        }
        else{
            // 使用回数が１回目の時(currentNum == 1)
            EchoSlider echoSlider = echoNumList[echoStack.Peek()].transform.GetChild(0).GetComponent<EchoSlider>();
            echoSlider.RestoreEcho();
        }

        // EchoSlider echoSlider = echoNumList[PopStack()].transform.GetChild(0).GetComponent<EchoSlider>();
        // echoSlider.RestoreEcho();
        
    }
    public void RestoreAllEchoSlider(){
        EchoSlider echoSlider;
        for (int i = 0; i < echoNumList.Length; i++)
        {
            Image image = echoNumList[i].GetComponent<Image>();
            image.color = new Color(255, 0, 0, 1f);
            echoSlider = echoNumList[i].transform.GetChild(0).GetComponent<EchoSlider>();
            echoSlider.ResetAllSlider();
        }
        echoSlider = echoNumList[echoStack.Peek()].transform.GetChild(0).GetComponent<EchoSlider>();
        echoSlider.RestoreEcho();

    }
    internal int GetMaxEchoNum(){
        return maxEchoNum;
    }

    public void StopEcho(){
        if(echoStack.Count == 0) return;
        EchoSlider echoSlider = echoNumList[echoStack.Peek()].transform.GetChild(0).GetComponent<EchoSlider>();
        echoSlider.Stop();
    }

    public void SendFinishedRestoredEcho(){
        if(PopStack() == maxEchoNum-1) return;
        EchoSlider echoSlider = echoNumList[echoStack.Peek()].transform.GetChild(0).GetComponent<EchoSlider>();
        echoSlider.RestoreEcho();
    }

    public void SendFinishedRestoredAllEcho(){
        for (int i = 0; i < echoNumList.Length; i++)
        {
            Image image = echoNumList[i].GetComponent<Image>();
            image.color = new Color(255f, 255f, 255f, 1f);

        }
        for (int i = 0; i < echoImages.Length; i++)
        {
            // echoImages[i].color = new Color(255f, 255f, 255f, 1f);
            echoImages[i].enabled = true;
        }
    }

    public void SetChallengeMode(bool isChallengeMode){
        for (int i = 0; i < echoNumList.Length; i++)
        {
            int chilidCount = echoNumList[i].transform.childCount;
            if(chilidCount == 0) continue;
            EchoSlider echoSlider = echoNumList[i].transform.GetChild(0).GetComponent<EchoSlider>();
            echoSlider.SetChallengeMode(isChallengeMode);
        }
    }




    // public delegate void echoSliderPoling();
    // private IEnumerator SliderChecking (echoSliderPoling callback) {
    //     while(true) {
    //         Debug.Log("11111");
    //         yield return new WaitForFixedUpdate();
    //         Debug.Log("22222");
    //         if (!currentEchoSlider.isRetored) {
    //             Debug.Log("33333");
    //             callback();
    //             break;
    //         }
    //     }
    // }
}

