using System.Collections;
using System.Collections.Generic;
using Manus.Skeletons;
using Manus.Haptics;
using UnityEngine;
using System.IO;
using Manus;

public class ManageMotion : MonoBehaviour
{
    public string savename="thumbs_up";
    public string save_hand = "Left";
    public GameObject righthand;
    public GameObject lefthand;
    public SkeletonData sdata;
    [System.Serializable]
    public class Motion
    {
        public List<string> nodename = new List<string>();
        public List<Vector3> node_transform_r = new List<Vector3>();
    }

    public void SaveMotionFunction()
    {
        if (save_hand == "Right")
        {
            sdata = righthand.GetComponent<GloveController>().sdata;
        }
        else
        {
            sdata = lefthand.GetComponent<GloveController>().sdata;
        }
        Debug.Log("" + sdata.chains[0].dataSide);
        if (save_hand == "" + sdata.chains[0].dataSide)
        {
            Motion motion = new Motion();
            //motion.motiondata = sdata;
            for (int i = 0; i < sdata.nodes.Count; i++)
            {
                motion.nodename.Add(sdata.nodes[i].nodeName);
                motion.node_transform_r.Add(sdata.nodes[i].unityTransform.localEulerAngles);
            }
            saveMotionData(motion, savename);
        }

    }
    public void saveMotionData(Motion motion, string name)
    {
        StreamWriter writer;

        string jsonstr = JsonUtility.ToJson(motion);

        writer = new StreamWriter(Application.dataPath + "/motionfiles/" + name + "data" + sdata.chains[0].dataSide + ".json", false);
        writer.Write(jsonstr);
        writer.Flush();
        writer.Close();
        Debug.Log("Saved");
    }
}
