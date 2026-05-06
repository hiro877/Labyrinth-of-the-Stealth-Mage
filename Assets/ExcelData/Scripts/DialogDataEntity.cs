using UnityEngine;
[System.Serializable] // このアトリビュートの追加必要
public class DialogDataEntity
{
    // publicでExcelデータの1行目と同じパラメータ
    public string title;
    public string contents;
    public string leftButtonText;
    public string rightButtonText;
}
