using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR
public class CsvToScriptableObject : AssetPostprocessor
{
    static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        foreach (string str in importedAssets)
        {
            //　IndexOfの引数は"/(読み込ませたいファイル名)"とする。
            if (str.IndexOf("/ColorMatchingFunctions.csv") != -1)
            {
                Debug.Log("CSVファイルがあった!!!");
                //　Asset直下から読み込む（Resourcesではないので注意）
                TextAsset textasset = AssetDatabase.LoadAssetAtPath<TextAsset>(str);
                //　同名のScriptableObjectファイルを読み込む。ない場合は新たに作る。
                string assetfile = str.Replace(".csv", ".asset");
                ColorMatchingFunctions cd = AssetDatabase.LoadAssetAtPath<ColorMatchingFunctions>(assetfile);
                if (cd == null)
                {
                    cd = new ColorMatchingFunctions();
                    AssetDatabase.CreateAsset(cd, assetfile);
                }

                cd.cie_datas = CSVSerializer.Deserialize<CIE_DATA>(textasset.text);
                Debug.Log("length:" + cd.cie_datas.Length+","+cd.cie_datas[0].lamda+","+cd.cie_datas[0].X+","+ cd.cie_datas[0].Y + ","+ cd.cie_datas[0].Z + ",");
                EditorUtility.SetDirty(cd);
                AssetDatabase.SaveAssets();
            }
        }
    }
}
#endif
