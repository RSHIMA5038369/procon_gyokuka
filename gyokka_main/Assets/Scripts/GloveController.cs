using System.Collections;
using System.Collections.Generic;
using Manus.Skeletons;
using UnityEngine;
using System.IO;
using Manus;

public class GloveController : MonoBehaviour
{
    public GameObject ORObject;
    public LineRenderer lineRenderer;
    Vector3 prehitpos=Vector3.zero;
    float difx;
    public float threshold=0.5f;
    public float length = 5f;
    public ChooseMove[] targets;
    public Skeleton skeleton;
    public SkeletonData sdata;
    public string savename = "practicedata";
    public GameObject[] detectfingers;
    public float fingerthreshold = 30;
    string motiontype="null";
    string premotion= "null";
    public float[] strength;    //0～4親指から順番　範囲は0～1

    [System.Serializable]
    public class Motion
    {
        public List<string> nodename=new List<string>();
        public List<Vector3> node_transform_r=new List<Vector3>();
    }
    Motion touchmotion=new Motion();
    // Start is called before the first frame update
    void Start()
    {
        lineRenderer=this.gameObject.GetComponent<LineRenderer>();
        sdata=skeleton.skeletonData;
        touchmotion = loadMotionData(savename);
        //Debug.Log(sdata.GetNodeWithId(0).transform.rotation);
        //SaveMotionFunction();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        motiontype=MotionDetector();
        if(premotion!=motiontype)
        {
            premotion = motiontype;
            Debug.Log(motiontype);
        }
        Ray ray = new Ray(ORObject.transform.position,-ORObject.transform.right*length); // Rayを生成;
        lineRenderer.SetPosition(0,ORObject.transform.position);
        lineRenderer.SetPosition(1, ORObject.transform.position-ORObject.transform.right*length);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit)) // もしRayを投射して何らかのコライダーに衝突したら
        {
            //変位でスライド検出
            if(prehitpos==Vector3.zero)
            {
                prehitpos = hit.point;
            }
            difx=hit.point.x - prehitpos.x;
            //Debug.Log(difx);
            if (Mathf.Abs(difx)>threshold)
            {
                if(difx>0)
                {
                    for (int j = 0; j < targets.Length; j++)
                    {
                        targets[j].panelrotation(1);    //右回転
                    }
                }
                else
                {
                    for (int j = 0; j < targets.Length; j++)
                    {
                        targets[j].panelrotation(2);    //左回転
                    }
                }
                vibration();
            }
            if(motiontype=="touch")
            {
                //Vector3 difobj = -ORObject.transform.right;
            }
            prehitpos = hit.point;
        }
        else
        {
            prehitpos = Vector3.zero;
        }
    }
    public void vibration()
    {
        ManusManager.communicationHub?.SendHapticDataForSkeleton(sdata.id, sdata.chains[0].dataSide, strength);
    }
    public string MotionDetector()
    {
        if (isTouchMotion())
            return "touch";
        return "null";
    }
    public bool isTouchMotion()
    {
        for (int i = 0; i < touchmotion.nodename.Count; i++)
        {
            if (!isDetect(touchmotion.nodename[i]))
            {
                continue;
            }
            
            if (Mathf.Abs(r_e(sdata.GetNodeWithName(touchmotion.nodename[i]).unityTransform.localEulerAngles.z) - r_e(touchmotion.node_transform_r[i].z)) > fingerthreshold)
                return false;
        }
        return true;
    }

    public bool isDetect(string name)
    {
        for (int j = 0; j < detectfingers.Length; j++)
        {
            if (name == detectfingers[j].name)
                return true;

        }
        return false;
    }
    public float r_e(float r)
    {
        if (Mathf.Abs(r - 360) < r)
            return Mathf.Abs(r - 360);
        return r;
    }

    public void SaveMotionFunction()
    {
        Motion motion = new Motion();
        //motion.motiondata = sdata;
        for(int i=0;i<sdata.nodes.Count;i++)
        {
            motion.nodename.Add(sdata.nodes[i].nodeName);
            motion.node_transform_r.Add(sdata.nodes[i].unityTransform.localEulerAngles);
        }
        saveMotionData(motion,savename);
    }
    public void saveMotionData(Motion motion,string name)
    {
        StreamWriter writer;

        string jsonstr = JsonUtility.ToJson(motion);

        writer = new StreamWriter(Application.dataPath + "/motionfiles/"+name+".json", false);
        writer.Write(jsonstr);
        writer.Flush();
        writer.Close();
        Debug.Log("Saved");
    }

    public Motion loadMotionData(string name)
    {
        string datastr = "";
        StreamReader reader;
        reader = new StreamReader(Application.dataPath + "/motionfiles/"+name+".json");
        datastr = reader.ReadToEnd();
        reader.Close();
        Debug.Log("Loaded");
        return JsonUtility.FromJson<Motion>(datastr);
    }
}
