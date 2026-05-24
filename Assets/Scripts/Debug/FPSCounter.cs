using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UI;

    /// <summary>
    /// For debugging: FPS Counter
    /// デバッグ用: FPS カウンタ
    /// </summary>
public class FPSCounter : MonoBehaviour
{
    /// <summary>
    /// Reflect measurement results every 'EveryCalcurationTime' seconds.
    /// EveryCalcurationTime 秒ごとに計測結果を反映する
    /// </summary>
    [SerializeField, Range(0.1f, 1.0f)]
    float EveryCalcurationTime = 0.5f;

    /// <summary>
    /// FPS value
    /// </summary>
    public float Fps
    {
        get; private set;
    }

    int frameCount;
    float prevTime;
    private Text _tex;


    void Start()
    {
        frameCount = 0;
        prevTime = 0.0f;
        Fps = 0.0f;
        // テキストコンポーネントの取得
        _tex = this.GetComponent<Text>();
    }

    void Update()
    {
        frameCount++;
        float time = Time.realtimeSinceStartup - prevTime;

        // n秒ごとに計測
        if (time >= EveryCalcurationTime)
        {
            Fps = frameCount / time;
            _tex.text = "FPS: " + Fps.ToString("f2");
            if(Fps < 20) _tex.color = new Color(0.2f, 0.8f, 0.1f, 1.0f);
            else if(Fps < 25) _tex.color = new Color(0.2f, 0.8f, 0.1f, 1.0f);
            else  _tex.color = new Color(0.2f, 0.8f, 0.1f, 1.0f);
            
            frameCount = 0;
            prevTime = Time.realtimeSinceStartup;
        }   
    }
}