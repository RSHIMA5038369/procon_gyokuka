using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

public class Joint_Fire_Sphere : MonoBehaviour
{
    public GameObject[] fire_spheres;
    public float joint_threshold=0.3f;
    private Vector3 diff;
    public int step=0;
    public int stepmax = 250;
    [System.Serializable]
    public class StarInfo
    {
        public int star_num;
        public string[] composition_name;
        public float[] composition;
        public float radious;
        public Color[] color;
        public float[] smoke;
        public float[] burnout_time;
        public Color[] smoke_color;
        public StarInfo()
        {

        }
    }
    [System.Serializable]
    public class FireSphere
    {
        public List<Vector3> localPos=new List<Vector3>();
        public List<StarInfo> starinfo=new List<StarInfo>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        diff = fire_spheres[0].transform.root.position - fire_spheres[1].transform.root.position;
        if(Vector3.Dot(diff,diff)<joint_threshold)
        {
            for(int i=0;i<2;i++)
            {
                foreach(var rb in fire_spheres[i].GetComponentsInChildren<Rigidbody>())
                {
                    Destroy(rb);
                }
            }
            fire_spheres[0].transform.LookAt(fire_spheres[1].transform);
            fire_spheres[1].transform.LookAt(fire_spheres[0].transform);
            fire_spheres[0].transform.root.position = Vector3.Lerp(fire_spheres[0].transform.root.position,fire_spheres[1].transform.root.position,(float)step/stepmax);
            if(stepmax<=step)
            {

                fire_spheres[0].transform.SetParent(fire_spheres[1].transform);
                this.enabled = false;
                DirectoryInfo dir = new DirectoryInfo(Application.dataPath + "/Prefabs/FireSpheres");
                FileInfo[] info = dir.GetFiles(fire_spheres[0].name+"*.prefab");
                string name = fire_spheres[0].name + info.Length;
                //PrefabUtility.SaveAsPrefabAsset(fire_spheres[0].transform.root.gameObject, "Assets/Prefabs/FireSpheres/"+name+".prefab"); 

            }
            step++;

        }
    }

    //private void SaveFireSphere()
    //{
    //    StreamWriter writer;

    //    string jsonstr = JsonUtility.ToJson(motion);

    //    writer = new StreamWriter(Application.dataPath + "/FireSpheres/" + name + ".json", false);
    //    writer.Write(jsonstr);
    //    writer.Flush();
    //    writer.Close();
    //    Debug.Log("Saved");
    //}
    //private void LoadFireSphere()
    //{

    //}
}
