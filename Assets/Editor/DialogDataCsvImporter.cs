using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public class DialogDataCsvImporter : AssetPostprocessor
{
    private const string CsvPath = "Assets/ExcelData/DialogData.csv";
    private const string AssetPath = "Assets/ExcelData/DialogData.asset";

    [MenuItem("Tools/Dialog Data/Import CSV")]
    public static void ImportDialogData()
    {
        ImportDialogData(CsvPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void OnPostprocessAllAssets(
        string[] importedAssets,
        string[] deletedAssets,
        string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        foreach (string importedAsset in importedAssets)
        {
            if (NormalizePath(importedAsset) != CsvPath)
            {
                continue;
            }

            ImportDialogData(importedAsset);
            AssetDatabase.SaveAssets();
            return;
        }
    }

    private static void ImportDialogData(string csvPath)
    {
        if (!File.Exists(csvPath))
        {
            Debug.LogWarning("DialogData CSV was not found: " + csvPath);
            return;
        }

        List<List<string>> rows = ParseCsv(File.ReadAllText(csvPath, Encoding.UTF8));
        if (rows.Count == 0)
        {
            Debug.LogWarning("DialogData CSV is empty: " + csvPath);
            return;
        }

        ValidateHeader(rows[0], csvPath);

        DialogData asset = AssetDatabase.LoadAssetAtPath<DialogData>(AssetPath);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<DialogData>();
            Directory.CreateDirectory(Path.GetDirectoryName(AssetPath));
            AssetDatabase.CreateAsset(asset, AssetPath);
            asset.hideFlags = HideFlags.NotEditable;
        }

        asset.TrialInstruction = new List<DialogDataEntity>();
        for (int i = 1; i < rows.Count; i++)
        {
            List<string> row = rows[i];
            if (IsEmptyRow(row))
            {
                continue;
            }

            if (row.Count > 0 && row[0].StartsWith("#", StringComparison.Ordinal))
            {
                continue;
            }

            asset.TrialInstruction.Add(new DialogDataEntity
            {
                title = GetCell(row, 0),
                contents = GetCell(row, 1),
                leftButtonText = GetCell(row, 2),
                rightButtonText = GetCell(row, 3)
            });
        }

        EditorUtility.SetDirty(asset);
        Debug.Log("Imported DialogData CSV: " + asset.TrialInstruction.Count + " rows.");
    }

    private static void ValidateHeader(List<string> header, string csvPath)
    {
        string[] expected = { "title", "contents", "leftButtonText", "rightButtonText" };
        for (int i = 0; i < expected.Length; i++)
        {
            if (StripBom(GetCell(header, i)) == expected[i])
            {
                continue;
            }

            throw new InvalidDataException(
                csvPath + " header column " + (i + 1) + " must be '" + expected[i] + "'.");
        }
    }

    private static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    bool escapedQuote = i + 1 < text.Length && text[i + 1] == '"';
                    if (escapedQuote)
                    {
                        cell.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else if (c == '\r')
                {
                    if (i + 1 < text.Length && text[i + 1] == '\n')
                    {
                        i++;
                    }
                    cell.Append('\n');
                }
                else
                {
                    cell.Append(c);
                }
                continue;
            }

            if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                row.Add(cell.ToString());
                cell.Length = 0;
            }
            else if (c == '\r' || c == '\n')
            {
                row.Add(cell.ToString());
                cell.Length = 0;
                rows.Add(row);
                row = new List<string>();

                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                {
                    i++;
                }
            }
            else
            {
                cell.Append(c);
            }
        }

        if (inQuotes)
        {
            throw new InvalidDataException("CSV contains an unclosed quoted field.");
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            rows.Add(row);
        }

        return rows;
    }

    private static bool IsEmptyRow(List<string> row)
    {
        for (int i = 0; i < row.Count; i++)
        {
            if (!string.IsNullOrEmpty(row[i]))
            {
                return false;
            }
        }

        return true;
    }

    private static string GetCell(List<string> row, int index)
    {
        return index < row.Count ? row[index] : string.Empty;
    }

    private static string StripBom(string value)
    {
        return value.Length > 0 && value[0] == '\uFEFF' ? value.Substring(1) : value;
    }

    private static string NormalizePath(string path)
    {
        return path.Replace('\\', '/');
    }
}
