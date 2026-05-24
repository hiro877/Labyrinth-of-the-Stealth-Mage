using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectStageButton : MonoBehaviour
{
    public void SelectStage(string stageName){
        if(!string.IsNullOrEmpty(stageName)) TitleManager.instance.SelectStage(stageName);
    }
}
