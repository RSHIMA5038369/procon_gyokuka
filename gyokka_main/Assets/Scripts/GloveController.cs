using System.Collections;
using System.Collections.Generic;
using Manus.Skeletons;
using Manus.Haptics;
using UnityEngine;
using System.IO;
using Manus;

public class GloveController : MonoBehaviour
{
    public bool display_razer = true; //レーザーの表示非表示(スタート画面専用)
    public GameObject ORObject; //  レーザー始点
    public LineRenderer lineRenderer; //レーザー用
    Vector3 prehitpos = Vector3.zero;
    public float threshold = 0.5f;
    public float length = 5f;
    //public ChooseMove[] targets;    //スライドオブジェクト
    public Skeleton skeleton;
    public SkeletonData sdata;
    public string[] savename = { "touchdata" ,"releasedata"};
    public int save_num = 1;
    public string save_hand = "Left";
    public GameObject[] detectfingers;  //モーションファイルと見比べるオブジェクトの指定
    public GameObject[] grabfingers; //0は親指
    public float grabthreshold = 1;
    public float fingerthreshold = 30;
    string motiontype = "null";
    string premotion = "null";
    public float[] strength;    //0～4親指から順番　範囲は0～1
    float[] strength_zero = { 0, 0, 0, 0, 0 };
    Ray grabray;
    public GameObject grabObj = null;
    public float anglethreshold;
    public float grabray_length = 0.1f;
    public float collisionRange = 7f;
    public FingerHaptics[] FH;
    public GameObject mesh;
    public Vector3 GloveResetR = new Vector3(350, 86, 351);
    public GameObject CenterEye;
    public SceneChanger scene_changer;
    public Vector3[] offset;
    private int layermask;
    [System.Serializable]
    public class Motion
    {
        public List<string> nodename = new List<string>();
        public List<Vector3> node_transform_r = new List<Vector3>();
    }
    Motion touchmotion = new Motion();
    Motion releasemotion = new Motion();
    // Start is called before the first frame update
    void Start()
    {
        layermask = 1 << LayerMask.NameToLayer("Thlidable");
        lineRenderer = this.gameObject.GetComponent<LineRenderer>();  //add alinerenderer
        sdata = skeleton.skeletonData;    //スケルトンデータの取得
        //touchmotion = loadMotionData(savename[0]); //loadMotions
        //releasemotion = loadMotionData(savename[1]);
        grabthreshold *= grabfingers[0].transform.root.lossyScale.x;    //つかみの閾値の調整
        FH = this.gameObject.GetComponentsInChildren<FingerHaptics>();
        if(skeleton.enableHaptics==true&&FH==null)
        {
            Invoke("GetComponent_FH",3);
            
        }
        CenterEye = GameObject.Find("CenterEyeAnchor");
        //SaveMotionFunction();
    }

    void GetComponent_FH()
    {
        FH = this.gameObject.GetComponentsInChildren<FingerHaptics>();
        if (skeleton.enableHaptics == true && FH == null)
        {
            Invoke("GetComponent_FH", 3);

        }
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        keybordInput();

        if (mesh != null)
        {
            if (!check_collisions())
            {
                //this.gameObject.GetComponent<Skeleton>().ResetToBindPose();
                mesh.GetComponent<Skeleton>().enabled = false;
                //Debug.Log("stop");
            }
            else
            {
                mesh.GetComponent<Skeleton>().enabled = true;
            }
            if (mesh.GetComponent<Skeleton>().enabled == true)
                motiontype = MotionDetector();
        }
        else
        {
            if (this.GetComponent<Skeleton>().enabled == true)
                motiontype = MotionDetector();
        }

        grabfunction();

        for (int i = 0; i < FH.Length; i++)
        {
            //Debug.Log(FH[i].t_Collisions.Length);
            foreach (var coll in FH[i].t_Collisions)
            {
                Debug.Log(coll.gameObject.name);
                if (coll.gameObject.tag == "selectable")
                {
                    StarController SC = GameObject.FindGameObjectWithTag("star_controller").GetComponent<StarController>();
                    if (int.Parse(coll.gameObject.name) != SC.selectindex)
                    {
                        SC.SelectStars(int.Parse(coll.gameObject.name));

                    }
                }
                if (coll.gameObject.tag == "button")
                {
                    scene_changer.Change_Scene(coll.gameObject.name);
                }
            }
        }

        slidefunction();


        if (premotion != motiontype)
        {
            premotion = motiontype;
            Debug.Log(sdata.chains[0].dataSide + ":" + motiontype);
        }
    }

    private void keybordInput()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
            this.transform.Translate(-0.1f, 0, 0);
        if (Input.GetKey(KeyCode.RightArrow))
            this.transform.Translate(0.1f, 0, 0);
        if (Input.GetKey(KeyCode.UpArrow))
            this.transform.Translate(0, 0, 0.1f);
        if (Input.GetKey(KeyCode.DownArrow))
            this.transform.Translate(0, 0, -0.1f);
        if (Input.GetKey(KeyCode.R))
        {
            var dif = this.gameObject.transform.position - ORObject.transform.position;
            ORObject.transform.parent.transform.position += dif;
            var look_rotation = Quaternion.LookRotation(Camera.main.transform.forward,Vector3.up);//正面,左、頭上,下 //lateupdateでlocalを上書きしたい
            //var diff_rotation = Quaternion.Inverse(look_rotation) * ORObject.transform.rotation;
            Debug.Log("rotation_" + sdata.chains[0].dataSide +":"+ look_rotation.eulerAngles);
            //var offsetrotation = Quaternion.FromToRotation(offset[0], offset[1]);
            this.transform.rotation *= look_rotation;
            ////GameObject.Find("hand_l").transform.rotation= look_rotation * offsetrotation;
            ////this.gameObject.GetComponent<Skeleton>().enabled = false;
        }
        if (Input.GetKey(KeyCode.A))
            this.gameObject.GetComponent<Skeleton>().enabled = true;
        if (Input.GetKey(KeyCode.P))
        {
            //debug
        }
    }

    private void grabfunction()
    {
        if (grabObj != null && motiontype == "grabBydot" && premotion != "grabBydot")
        {
            Debug.Log(grabObj.name);
            grabObj.gameObject.transform.SetParent(grabfingers[0].transform);
            if (grabObj.tag == "fire_sphere")
            {
                foreach (var rb in grabObj.GetComponentsInChildren<Rigidbody>())
                    rb.isKinematic = true;
            }
            else
                grabObj.GetComponent<Rigidbody>().isKinematic = true;
        }
        else if (grabObj != null && motiontype != "grabBydot" && premotion == "grabBydot")
        {
            Debug.Log("unpair");
            if (grabObj.tag == "fire_sphere")
            {
                foreach (var rb in grabObj.GetComponentsInChildren<Rigidbody>())
                    rb.isKinematic = false;
            }
            else
                grabObj.GetComponent<Rigidbody>().isKinematic = false;
            grabObj.transform.parent = null;
            grabObj = null;
        }
        if (motiontype == "grab" && premotion != "grab")
        {
            RaycastHit grabhit;
            if (Physics.Raycast(grabray, out grabhit))
            {
                if (grabhit.collider.gameObject.tag == "grabbable")
                {
                    grabObj = grabhit.collider.gameObject;
                    Debug.Log(grabhit.collider.gameObject.name);
                    grabhit.collider.gameObject.transform.SetParent(grabfingers[0].transform);
                    grabhit.collider.gameObject.GetComponent<Rigidbody>().isKinematic = true;
                }

            }
        }
        else if (grabObj != null && motiontype != "grab" && premotion == "grab")
        {
            if (grabObj.tag == "fire_sphere")
            {
                foreach (var rb in grabObj.GetComponentsInChildren<Rigidbody>())
                    rb.isKinematic = false;
                grabObj.transform.parent = null;
            }
            else
            {
                grabObj.GetComponent<Rigidbody>().isKinematic = false;
                grabObj.transform.parent = null;
            }

        }
    }

    private void slidefunction()
    {
        Ray ray = new Ray(ORObject.transform.position, -ORObject.transform.right * length); // Rayを生成;
        if (display_razer)
        {
            lineRenderer.SetPosition(0, ORObject.transform.position);
            lineRenderer.SetPosition(1, ORObject.transform.position - ORObject.transform.right * length);
        }
        

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit,layermask)) // もしRayを投射して何らかのコライダーに衝突したら
        {
            //Debug.Log(hit.collider.gameObject.name);
            //変位でスライド検出
            if (prehitpos == Vector3.zero)
            {
                prehitpos = hit.point;
            }
            var dif = hit.point - prehitpos;
            float difx = Vector3.Dot(dif, -hit.collider.gameObject.transform.forward);
            if (Mathf.Abs(difx) > threshold)
            {
                var CM=hit.collider.gameObject.transform.root.GetComponent<ChooseMove>();
                CM?.SlideDetection((int)Mathf.Sign(difx));

                vibration(strength, 0.3f);
            }
            if (motiontype == "touch")
            {
                //freeslide
                //Vector3 difobj = -ORObject.transform.right;
            }
            prehitpos = hit.point;
        }
        else
        {
            prehitpos = Vector3.zero;
        }
    }

    private bool check_collisions()
    {
        bool flag = false;
        for (int i = 0; i < FH.Length; i++)
        {
            Debug.Log(FH[i].t_Collisions.Length);
            if (FH[i].t_Collisions.Length == 0)
                flag = true;
        }
        return flag;
    }

    public void vibration(float[] p_strength,float time)
    {
        ManusManager.communicationHub?.SendHapticDataForSkeleton(sdata.id, sdata.chains[0].dataSide, p_strength);
        Invoke("vibration_stop", time);
    }
    public void vibration_stop()
    {
        ManusManager.communicationHub?.SendHapticDataForSkeleton(sdata.id, sdata.chains[0].dataSide, strength_zero);
    }
    public string MotionDetector()
    {
        if (IsTouchMotion())
            return "touch";
        if (IsReleaseMotion())
            return "release";
        //if (IsGrabByCollision())
        //    return "grabByCollision";
        if (IsGrabByDot())
            return "grabBydot";
        //if (IsGrab())
        //    return "grab";
        return premotion;
    }
    public bool IsGrab()    //距離判定
    {
        //Transform transform_thumb= grabfingers[0].transform;
        Transform transform_thumb= grabfingers[0].transform;
        //Debug.Log("thumb" + transform_thumb.position);
        for(int i=1;i<grabfingers.Length;i++)
        {

            //float distance=Vector3.Distance(grabfingers[i].transform.position, transform_thumb.position);
            float distance = Vector3.Distance(grabfingers[i].transform.position, transform_thumb.position);
            //Debug.Log(distance);
            if (distance < grabthreshold)
            {
                grabray = new Ray(grabfingers[i].transform.position, transform_thumb.position - grabfingers[i].transform.position);
                //lineRenderer.SetPosition(0, transform_thumb.position);
                //lineRenderer.SetPosition(1, grabfingers[i].transform.position);
                return true;
            }
        }
        return false;
    }
    public bool IsGrabByDot()
    {
        Dictionary<GameObject, GameObject> dic=new Dictionary<GameObject, GameObject>();
        for(int i=0;i<grabfingers.Length;i++)
        {
            Ray g_ray;
            if(sdata.chains[0].dataSide==CoreSDK.Side.Right)
                g_ray= new Ray(grabfingers[i].transform.position, -grabfingers[i].transform.up);
            else
                g_ray = new Ray(grabfingers[i].transform.position, grabfingers[i].transform.up);
            if (i==1)
            {
                Debug.DrawRay(g_ray.origin, g_ray.direction, Color.red, 1f);
                //Debug.Log("transform:" + -grabfingers[i].transform.up * grabray_length);
            }
            
                //Debug.Log(grabfingers[1].transform.forward);
            //lineRenderer.SetPosition(2*i, grabfingers[i].transform.position);
            //lineRenderer.SetPosition(2*i+1, -grabfingers[i].transform.up*grabray_length+grabfingers[i].transform.position);

            RaycastHit g_hit;
            if (Physics.Raycast(g_ray, out g_hit,grabray_length))
            {
                dic.Add(grabfingers[i],g_hit.collider.gameObject);
            }
        }
        foreach(var d in dic)
        {
            foreach(var check in dic)
            {
                if (d.Key == check.Key)
                    continue;
                if(d.Value==check.Value)//grabobjが入ったらangleだけ確かめる？
                {
                    //Debug.Log("d:"+d.Key + d.Value);
                    //Debug.Log("check:"+check.Key+check.Value);
                    float dot_d = Vector3.Dot(-d.Key.transform.up, -check.Key.transform.up);
                    //Debug.Log("dot_d:"+dot_d);
                    if (dot_d < anglethreshold)
                    {
                        if (d.Value.tag == "grabbable")
                            grabObj = d.Value;
                        else if (d.Value.transform.root.tag == "shovel"|| d.Value.transform.root.tag=="fire_sphere")
                            grabObj = d.Value.transform.root.gameObject;
                        return true;
                    }
                        
                }
            }
        }
        dic.Clear();
        return false;
    }

    private bool IsGrabByCollision()
    {
        LayerMask layerMask = ~0;
        //Dictionary<GameObject, Collider[]> dic = new Dictionary<GameObject, Collider[]>();
        //for(int i=0;i<grabfingers.Length;i++)
        //    dic.Add(grabfingers[i],Physics.OverlapSphere(GetCollisionPosition(), collisionRange / 100f, layerMask));
        //foreach (var d in dic)
        //{
        //    foreach (var collider_array in dic)
        //    {
        //        for()
        //        {

        //        }
        //    }
        //}
        return false;
    }
    private Vector3 GetCollisionPosition()
    {
        return (transform.position * 3f + transform.parent.position) / 4f;
    }


    public bool IsTouchMotion()
    {
        bool adjustflag = false;
        for (int i = 0; i < touchmotion.nodename.Count; i++)
        {
            if (!IsDetect(touchmotion.nodename[i]))
            {
                continue;
            }
            adjustflag = true;
            if (Mathf.Abs(r_e(sdata.GetNodeWithName(touchmotion.nodename[i]).unityTransform.localEulerAngles.z) - r_e(touchmotion.node_transform_r[i].z)) > fingerthreshold)
                return false;
        }
        if (adjustflag == false)
            return false;
        return true;
    }

    public bool IsReleaseMotion()
    {
        bool adjustflag = false;
        for (int i = 0; i < releasemotion.nodename.Count; i++)
        {
            if (!IsDetect(releasemotion.nodename[i]))
            {
                continue;
            }
            adjustflag = true;
            if (Mathf.Abs(r_e(sdata.GetNodeWithName(releasemotion.nodename[i]).unityTransform.localEulerAngles.z) - r_e(releasemotion.node_transform_r[i].z)) > fingerthreshold)
                return false;
        }
        if (adjustflag == false)
            return false;
        return true;
    }

    public bool IsDetect(string name)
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
        Debug.Log("" + sdata.chains[0].dataSide);
        if(save_hand== ""+sdata.chains[0].dataSide)
        {
            Motion motion = new Motion();
            //motion.motiondata = sdata;
            for (int i = 0; i < sdata.nodes.Count; i++)
            {
                motion.nodename.Add(sdata.nodes[i].nodeName);
                motion.node_transform_r.Add(sdata.nodes[i].unityTransform.localEulerAngles);
            }
            saveMotionData(motion, savename[save_num]);
        }
        
    }
    public void saveMotionData(Motion motion,string name)
    {
        StreamWriter writer;

        string jsonstr = JsonUtility.ToJson(motion);

        writer = new StreamWriter(Application.dataPath + "/motionfiles/"+name+ sdata.chains[0].dataSide + ".json", false);
        writer.Write(jsonstr);
        writer.Flush();
        writer.Close();
        Debug.Log("Saved");
    }

    public Motion loadMotionData(string name)
    {
        string datastr = "";
        StreamReader reader;
        reader = new StreamReader(Application.dataPath + "/motionfiles/"+name+ sdata.chains[0].dataSide + ".json");
        datastr = reader.ReadToEnd();
        reader.Close();
        Debug.Log("Loaded");
        return JsonUtility.FromJson<Motion>(datastr);
    }
}
