using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class StarFileManager : MonoBehaviour
{
    public FileInfo[] info;
    string starfilePath = "/Stars";
    private void Start()
    {
        DirectoryInfo dir = new DirectoryInfo(Application.dataPath + starfilePath);//ファイル参照
        info = dir.GetFiles("*.json");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
