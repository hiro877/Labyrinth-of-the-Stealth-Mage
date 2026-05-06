using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics.Tracing;

public static class PlayerSceneData
{
    /**********
    - TitleManger.cs
    Load:
        Awake()->LoadConfigData(): configData(bgmVolume, seVolume, resolutionValue, languageValue)
        PressBtnContinue() ->OnClickLoadContentInTitle():
            savedata(position, difficultyValue, isChallengeMode, clearedSceneIndex, isClearedSceneList, isCollectedDairy)
    Save:
        LoadScene(): configData(bgmVolume, seVolume, resolutionValue, languageValue)
    - CheckPointManager
    Load:
        Load()<-SaveLoadCanvas.OnClickLoadContent(): 
            savedata(position, difficultyValue, isChallengeMode, clearedSceneIndex, isClearedSceneList, isCollectedDairy)
            LoadScene(): configData(bgmVolume, seVolume, resolutionValue, languageValue)
        LoadScene()<- MoveGameScene(), ReturnTitle(), Load():
            configData(bgmVolume, seVolume, resolutionValue, languageValue)
    Save:
        Save(int saveNum, string textSaveLoadContent)<-SaveLoadCanvas.SaveContent()<-OnClickSaveContent():
            savedata(position, difficultyValue, isChallengeMode, clearedSceneIndex, isClearedSceneList, isCollectedDairy)
            configData(bgmVolume, seVolume, resolutionValue, languageValue)
     **********/


    /* Param: direction */
    //     public enum AnimState
    // {
    //     Front,
    //     Back,
    //     Left,
    //     Right,
    //     Wait
    // }
    /********************/
    public enum SceneState
    {
        None,
        Title,
        CheckPoint,
        Stage1A,
        Stage2C,
        Stage3C,
        Stage4C,
        Stage5C,
        Stage6C,
        Stage7A,
        Stage7B,
        Stage7C,
    }
    public static string name = "";
    // public static Vector3 position = Vector3.zero;
    public static Vector3 position = new Vector3(-4.5f, -5.9f, 0);


    // public static Player.AnimState direction = 0;
    /* Option Data */
    public static int languageValue = 0;    // 0:日本語, 1:English
    public static int resolutionValue = 2;
    public static int difficultyValue = 0;
    public static bool isChallengeMode = false;
    public static float bgmVolume = 0.5f;
    public static float seVolume = 0.5f;
    /* Option Data End */
    public static List<int> clearedSceneIndex = null;
    public static List<List<bool>> isClearedSceneList = new List<List<bool>>(){
        new List<bool>(){false, false, false},
        new List<bool>(){false, false, false},
        new List<bool>(){false, false, false},
        new List<bool>(){false, false, false},
        new List<bool>(){false, false, false},
        new List<bool>(){false, false, false},
        new List<bool>(){false, false, false},
        };

    /* Dairy */
    public static List<bool> isCollectedDairy = new List<bool>(){
        false, false, false, false, false, false, false, false, false, false
        , false, false, false, false};

    /* SaveLoadCanvas */
    public static string levelText="レベル1";
    public static string savePointText="セーブポイント01";

    /* Select Stage */
    // 前のSceneの名前をStateとして管理するのもあり
    public static bool isSelectStage = false;   //Game内の一時的なデータ
    public static string selectStageName="";    //Game内の一時的なデータ
    /* UI */
    public static int scrolledPos = 0;  //Game内の一時的なデータ
    /* RTA */
    public static bool isRTA = false;
    public static float rtaTime = 0;
    /* Stream */
    public static bool isStreaming = false;

    /* Senario */
    public static int timelineIndex = 0;
    public static bool isInSenario = false;
}
