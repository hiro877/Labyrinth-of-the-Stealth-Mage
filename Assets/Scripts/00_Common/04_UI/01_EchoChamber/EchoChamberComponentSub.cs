
using UnityEngine;
using System.Collections.Generic;
using Hiro877.Utils;
using UnityEngine.UI;

class EchoChamberComponentSub
{

    private GameObject[] echoNumList;
    private int currentEchoNum = 0;
    private int maxEchoNum = 0;
    private Stack<int> echoStack = new Stack<int>();

    private float echoRange = 0f;
    private float echoRangeWeight = 1f;

    ~EchoChamberComponentSub(){}
    public EchoChamberComponentSub(GameObject echoNum){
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

        // Debug.Log(maxEchoNum);
    }

    // internal virtual void FixedUpdate(float particleTime, CircleCollider2D echoColider) {}

    internal void FixedUpdate(float particleTime, CircleCollider2D echoColider) {

        TransitionCollider(particleTime, echoColider);
        // SetAlphaOfRotWalls(rotWallsTilemap, 1.0f, echoRange);

    }

    internal void OnClick(){
        // GameUtils.SetAlpha(echoNumList[currentEchoNum].GetComponent<SpriteRenderer>(), 0f); //Sprite
        GameUtils.SetAlphaUiImage(echoNumList[currentEchoNum].GetComponent<Image>(), 0f);    //12_29
        // EchoSlider echoSlider = echoNumList[currentEchoNum].transform.GetChild(0).GetComponent<EchoSlider>();
        // echoSlider.RestoreEcho();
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
        GameUtils.SetAlphaUiImage(echoNumList[PopStack()].GetComponent<Image>(), 255f);
    }

    internal int GetMaxEchoNum(){
        return maxEchoNum;
    } 
}

