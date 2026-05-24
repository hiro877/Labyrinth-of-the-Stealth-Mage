using UnityEngine.Profiling;
using UnityEngine.UI;
using System.Text;
using UnityEngine;

public class UnityMemoryChecker : MonoBehaviour
{
    private float Used;
    private float Unused;
    private float Total;

    private string UsedText;
    private string UnusedText;
    private string TotalText;
    private Text m_text;
    void Start()
    {
        // テキストコンポーネントの取得
        m_text = this.GetComponent<Text>();
    }
    public void FixedUpdate()
    {
        // Unity によって割り当てられたメモリ
        Used = ( Profiler.GetTotalAllocatedMemoryLong() >> 10 ) / 1024f;

        // 予約済みだが割り当てられていないメモリ
        Unused = ( Profiler.GetTotalUnusedReservedMemoryLong() >> 10 ) / 1024f;

        // Unity が現在および将来の割り当てのために確保している総メモリ
        Total = ( Profiler.GetTotalReservedMemoryLong() >> 10 ) / 1024f;

        // UsedText = Used.ToString( "0.0" ) + " MB";
        // UnusedText = Unused.ToString( "0.0" ) + " MB";
        // TotalText = Total.ToString( "0.0" ) + " MB";

        StringBuilder sb = new StringBuilder();
        sb.AppendLine( "<b>Memory</b>" );
        sb.AppendLine( $" Used: {Used.ToString( "0.0" ) + " MB"}" );
        sb.AppendLine( $" Unused: {Unused.ToString( "0.0" ) + " MB"}" );
        sb.AppendLine( $" Total: {Total.ToString( "0.0" ) + " MB"}" );

        // var text = sb.ToString();
        m_text.text = sb.ToString();
    }
}