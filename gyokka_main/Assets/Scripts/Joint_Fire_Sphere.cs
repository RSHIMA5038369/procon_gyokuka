using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

public class Joint_Fire_Sphere : MonoBehaviour
{
    public GameObject[] fire_spheres=new GameObject[2];
    public float joint_threshold=0.3f;
    private Vector3 diff;
    private Vector3 offset=new Vector3(90,0,0);
    public int step=0;
    public int stepmax = 250;
    public bool joint = false;
    public float sphere_scale_radius=0.075f;
    private int beat_count = 0;
    public int beat_max=5;
    public StarFileManager SFM;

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
        public Vector3[] localPos;
        public string[] starfile;
        //public string[] parent_obj;
    }

    private void Start()
    {
        int count = 0;
        foreach(var fs in GameObject.FindGameObjectsWithTag("fire_sphere"))
        {
            if(fs.activeSelf==true&&fs.transform.parent==null)
            {
                fire_spheres[count++] = fs;
            }
        }
        SFM = GameObject.Find("StarManager").GetComponent<StarFileManager>();
        joint_threshold = joint_threshold * fire_spheres[0].transform.lossyScale.x / 4;
    }
    // Update is called once per frame
    private void FixedUpdate()
    {
        diff = fire_spheres[0].transform.position - fire_spheres[1].transform.position;
        if (joint)
        {
            this.gameObject.transform.position = fire_spheres[1].transform.position;
        }
        if (Vector3.Dot(diff, diff) < joint_threshold&&beat_count<beat_max&&joint==false)
        {
            for (int i = 0; i < 2; i++)
            {
                foreach (var rb in fire_spheres[i].GetComponentsInChildren<Rigidbody>())
                {
                    Destroy(rb);
                }
                if(fire_spheres[i].TryGetComponent<TrackToObject>(out var TTO))
                {
                    Destroy(TTO);
                }
            }
            fire_spheres[0].transform.LookAt(fire_spheres[1].transform);
            fire_spheres[0].transform.rotation *= Quaternion.Euler(offset);
            fire_spheres[1].transform.LookAt(fire_spheres[0].transform);
            fire_spheres[1].transform.rotation *= Quaternion.Euler(offset);
            fire_spheres[0].transform.position = Vector3.Lerp(fire_spheres[0].transform.position, fire_spheres[1].transform.position * 0.9999f, (float)step / stepmax);
            if (stepmax <= step)
            {
                joint = true;
                this.gameObject.transform.position = fire_spheres[1].transform.position;
                if (this.gameObject.GetComponent<SphereCollider>() == null)
                {
                    fire_spheres[0].transform.SetParent(fire_spheres[1].transform);
                    var sc = this.gameObject.AddComponent<SphereCollider>();
                    //var rb = this.gameObject.AddComponent<Rigidbody>();
                    //rb.isKinematic = true;
                    sc.radius = sphere_scale_radius;
                    sc.isTrigger = true;
                    this.gameObject.AddComponent<TapePaste>();
                }

                //PrefabUtility.SaveAsPrefabAsset(fire_spheres[0].transform.root.gameObject, "Assets/Prefabs/FireSpheres/"+name+".prefab"); 

            }
            else
                step++;

        }
        else
            step = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (joint == true)
        {
            if (other.gameObject.name == "stick" && beat_count >= beat_max)
            {
                fire_spheres[0].transform.SetParent(fire_spheres[1].transform);
                this.enabled = false;
                DirectoryInfo dir = new DirectoryInfo(Application.dataPath + "/Prefabs/FireSpheres");
                FileInfo[] info = dir.GetFiles(fire_spheres[0].name + "*.json");
                string name = fire_spheres[0].name + info.Length;
                foreach (var child in fire_spheres[1].GetComponentsInChildren<Transform>(true))
                {
                    Debug.Log(child.name);
                    child.SetParent(fire_spheres[1].transform);
                }
                foreach (var child in fire_spheres[1].GetComponentsInChildren<Transform>(true))
                {
                    if (child.tag == "guide_sphere" || child.tag == "guide_ball")
                        Destroy(child.gameObject);
                }
                foreach (var sg in fire_spheres[1].GetComponentsInChildren<SphereGuide>(true))
                {
                    sg.enabled = false;
                }
                SaveFunction();
            }
            else if (other.gameObject.name == "stick")
            {
                Debug.Log("beat");
                beat_count++;
                fire_spheres[0].transform.position = Vector3.Lerp(fire_spheres[0].transform.position, fire_spheres[1].transform.position, (float)beat_count / beat_max);
            }
        }
    }

    public void SaveFunction()
    {
        fire_spheres[1].transform.rotation = Quaternion.identity;
        List<Vector3> local_pos = new List<Vector3>();
        List<string> file_name = new List<string>();
        foreach (var child in fire_spheres[1].GetComponentsInChildren<Transform>(true))
        {
            if (child.tag == "gun_powder")
            {
                local_pos.Add(child.localPosition);
                if(SFM.info.Length>0)
                    file_name.Add(SFM.info[int.Parse(child.name)].Name);
            }
        }
        FireSphere sphereinfo = new FireSphere();
        sphereinfo.localPos = local_pos.ToArray();
        sphereinfo.starfile = file_name.ToArray();
        string name=fire_spheres[1].name;
        name = "fire_sphere5";
        //FileInfo[] info;
        //string firespherefilePath = "/Prefabs/FireSpheres";
        //DirectoryInfo dir = new DirectoryInfo(Application.dataPath + firespherefilePath);//ファイル参照
        //info = dir.GetFiles("*.json");
        //foreach (FileInfo f in info)
        //{
            

        //}
        SaveSphereData(sphereinfo, name);
    }

    public void SaveSphereData(FireSphere firesphere, string name)
    {
        StreamWriter writer;

        string jsonstr = JsonUtility.ToJson(firesphere);

        writer = new StreamWriter(Application.dataPath + "/FireSpheres/" + name + ".json", false);
        writer.Write(jsonstr);
        writer.Flush();
        writer.Close();
        Debug.Log("Saved");
    }

    public FireSphere LoadSphereData(string name)
    {
        string datastr = "";
        StreamReader reader;
        reader = new StreamReader(Application.dataPath + "/FireSpheres/" + name + ".json");
        datastr = reader.ReadToEnd();
        reader.Close();
        Debug.Log("Loaded");
        return JsonUtility.FromJson<FireSphere>(datastr);
    }
}
