using System.Collections;
using System.Collections.Generic;
using Manus.Skeletons;
using Manus.Haptics;
using UnityEngine;
using System.IO;
using Manus;
using UnityEngine.SceneManagement;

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
    public string[] savename = { "touch" ,"release","thumbs_up","reset","pseudo_grab"};
    public GameObject[] detectfingers;  //モーションファイルと見比べるオブジェクトの指定
    public GameObject[] grabfingers; //0は親指
    public float grabthreshold = 1;
    public float fingerthreshold = 30;
    public string motiontype = "null";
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
    private int CatchableLayer;
    private int selectmask;
    private Ray camera_ray;
    private GameObject FirstPos;
    private bool slide_flag = false;
    private bool putting_scene = false;
    private float d_threshold=0.001f;
    [System.Serializable]
    public class Motion
    {
        public List<string> nodename = new List<string>();
        public List<Vector3> node_transform_r = new List<Vector3>();
    }
    Motion[] detectmotions;
    // Start is called before the first frame update
    private void Awake()
    {
        FirstPos = GameObject.Find("FirstPos");
        if (SceneManager.GetActiveScene().name == "Scene_Putting")
        {
            putting_scene = true;
        }
    }
    void Start()
    {
        detectmotions = new Motion[savename.Length];
        layermask =1<<LayerMask.NameToLayer("Thlidable");
        lineRenderer = this.gameObject.GetComponent<LineRenderer>();  //add linerenderer
        sdata = skeleton.skeletonData;    //スケルトンデータの取得
        for(int i=0;i<savename.Length;i++)  //motion load
        {
            detectmotions[i] = loadMotionData(savename[i]);
        }
        grabthreshold *= grabfingers[0].transform.root.lossyScale.x;    //つかみの閾値の調整
        FH = this.gameObject.GetComponentsInChildren<FingerHaptics>();
        if(skeleton.enableHaptics==true&&FH==null)
        {
            Invoke("GetComponent_FH",3);
            
        }
        Invoke("FirstCalibration", 0.5f);
        CenterEye = GameObject.Find("CenterEyeAnchor");
        var dif = this.gameObject.transform.position - ORObject.transform.position;
        ORObject.transform.parent.transform.position += dif;
        CatchableLayer = 1<<LayerMask.NameToLayer("Catchable") | 1 << LayerMask.NameToLayer("Spawn");
        selectmask = 1<<LayerMask.NameToLayer("Selectable");
        scene_changer = GameObject.Find("SceneManager").GetComponent<SceneChanger>();
        //SaveMotionFunction();
    }
    void FirstCalibration()
    {
        //skeleton.onDataApplied();
        var dif = this.gameObject.transform.position - ORObject.transform.position;
        ORObject.transform.parent.transform.position += dif;
        //var targetPose = Quaternion.LookRotation(Vector3.forward, Vector3.up);
        //for (int i = 0; i < offset.Length; i++)
        //{
        //    targetPose *= Quaternion.Euler(offset[i]);
        //}
        //var rotationDiff = Quaternion.Inverse(ORObject.transform.rotation) * this.transform.rotation;
        //this.transform.rotation = targetPose * rotationDiff;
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
        
        camera_ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        keybordInput();
        CameraFunction();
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

        HandFunction();

        for (int i = 0; i < FH.Length; i++)
        {
            //Debug.Log(FH[i].t_Collisions.Length);
            foreach (var coll in FH[i].t_Collisions)
            {
                //Debug.Log(coll.gameObject.name);
                if (coll.gameObject.tag == "selectable")
                {
                    StarSelecter SC = GameObject.FindGameObjectWithTag("star_controller").GetComponent<StarSelecter>();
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
        //Debug.Log("move");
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
            //skeleton.onDataApplied();
            var dif = this.gameObject.transform.position - ORObject.transform.position;
            ORObject.transform.parent.transform.position += dif;
            var targetPose = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            for(int i=0;i<offset.Length;i++)
            {
                targetPose *= Quaternion.Euler(offset[i]);
            }
            var rotationDiff = Quaternion.Inverse(ORObject.transform.rotation) * this.transform.rotation;
            this.transform.rotation = targetPose * rotationDiff;
            ////var look_rotation = Quaternion.LookRotation(ORObject.transform.forward, Vector3.up);//正面,左、頭上,下 //lateupdateでlocalを上書きしたい
            //var look_rotation = Quaternion.FromToRotation(ORObject.transform.forward, Vector3.forward);//正面,左、頭上,下 //lateupdateでlocalを上書きしたい
            //Debug.Log("look:" + Quaternion.ToEulerAngles(look_rotation));
            ////var dif_r = Quaternion.Inverse(look_rotation) * ORObject.transform.rotation;
            //ORObject.transform.rotation *= look_rotation;
        }
        if (Input.GetKey(KeyCode.A))
            this.gameObject.GetComponent<Skeleton>().enabled = true;
        if (Input.GetKey(KeyCode.P))
        {
            //debug
        }
    }

    private void CameraFunction()
    {
        //Debug.Log("func");
        RaycastHit hit;
        if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, selectmask))
        {
            if (grabObj == null)
            {
                if (hit.collider.gameObject.tag == "Untagged" && hit.collider.gameObject.TryGetComponent<InactiveByMoving>(out var IBM))
                {
                    if (IBM.skip_thumbs_up == true)
                    {
                        Camera.main.GetComponent<MoveCamera>().OnThumbsUp(hit.collider.gameObject);
                        IBM.skip_thumbs_up = false;
                    }
                }
                return;
            }
                
            if (hit.collider.gameObject.tag == "select_shadow" &&(grabObj.name=="tutu"|| grabObj.tag == "fire_sphere"||grabObj.tag=="gun_powder"))
            {
                if(hit.collider.gameObject.transform.root.GetComponent<ShadowSelecter>().CheckHit(hit.collider.gameObject))
                {
                    Camera.main.GetComponent<MoveCamera>().OnThumbsUp(hit.collider.gameObject.transform.root.gameObject,true);
                    if(FirstPos.TryGetComponent<InactiveByMoving>(out var IBM))
                    {
                        IBM.skip_thumbs_up = true;
                    }
                }
                
            }
            else if (hit.collider.gameObject.tag == "select_fuse" && grabObj.tag == "fuse")
            {
                if (hit.collider.gameObject.transform.root.GetComponent<FuseSelecter>().CheckHit(hit.collider.gameObject))
                {
                    hit.collider.gameObject.transform.root.GetComponent<FuseSelecter>().SetFuse(grabObj);
                    hit.collider.gameObject.transform.root.GetComponent<FuseSelecter>().Reset();
                }

            }
            
            //Debug.Log("hit:" + hit.collider.gameObject.name);
        }
    }

    private void HandFunction()
    {
        if(grabObj==null&&putting_scene==true)
        {
            var thum_to_index = grabfingers[0].transform.position - grabfingers[grabfingers.Length - 1].transform.position;
            var center_pos = grabfingers[grabfingers.Length - 1].transform.position + thum_to_index / 2;
            var distance = Vector3.Dot(thum_to_index, thum_to_index);
            //Debug.Log("distance:" + distance);
            if (distance <= d_threshold)
            {
                var min = Mathf.Infinity;
                foreach (var g in GameObject.FindGameObjectsWithTag("gun_powder"))
                {
                    var d = center_pos - g.transform.position;
                    if(min>Vector3.Dot(d,d)&& Vector3.Dot(d, d) <= d_threshold&&g.transform.root.tag!="fire_sphere")
                    {
                        //Debug.Log("grab_update");
                        grabObj = g;
                        min = Vector3.Dot(d, d);
                    }
                }
                if (grabObj != null)
                {
                    grabObj.transform.position = center_pos;
                    var TTG = grabObj.AddComponent<TrackToObject>();
                    TTG.RegisterParent(ORObject.transform);
                    if (grabObj.tag == "fire_sphere")
                    {
                        foreach (var rb in grabObj.GetComponentsInChildren<Rigidbody>())
                            rb.isKinematic = true;

                    }
                    else if (grabObj.GetComponent<Rigidbody>() != null && grabObj.tag != "tuka")
                    {
                        grabObj.GetComponent<Rigidbody>().isKinematic = true;
                    }
                }
            }
        }
        if (motiontype == "release" && grabObj != null)
        {
            
            if (grabObj.layer != LayerMask.NameToLayer("Catchable"))
            {
                //Debug.Log("layer_grab:" + grabObj.layer);
                //Debug.Log("layer:" + (LayerMask.NameToLayer("Catchable")));
                return;
            }
            if (!grabObj.TryGetComponent<TrackToObject>(out var PBR))
            {
                grabObj = null;
                return;
            }
            if(grabObj.TryGetComponent<ResetByRelease>(out var RBR))
            {
                Destroy(grabObj.GetComponent<TrackToObject>());
                grabObj = null;
                RBR.MoveToFirst();
                return;
            }
            Debug.Log("unpair");
            if (grabObj.tag == "fire_sphere" || grabObj.tag == "inside_sphere")
            {

                foreach (var rb in grabObj?.GetComponentsInChildren<Rigidbody>())
                    rb.isKinematic = false;
            }
            else if (grabObj.GetComponent<Rigidbody>() != null)
            {
                grabObj.GetComponent<Rigidbody>().isKinematic = false;
            }


            Destroy(grabObj.GetComponent<TrackToObject>());
            if (grabObj.GetComponent<fakerigidbody>() != null)
            {
                //Debug.Log("fake");
                grabObj.GetComponent<fakerigidbody>().ToGround();
            }
            if(grabObj.tag=="tuka")
            {
                var DO = grabObj.GetComponent<DragObject>();
                grabObj.transform.position = DO.firstPosition;
                grabObj.transform.rotation = DO.firstRotation;
            }
            else if (grabObj.tag == "bouru")
            {
                grabObj.GetComponent<Measurements>().ResetPos();
            }
            grabObj = null;
        }


        if (grabObj != null && motiontype == "grabBydot" && premotion != "grabBydot")
        {
            Debug.Log(grabObj.name);
            var TTG = grabObj.AddComponent<TrackToObject>();
            TTG.RegisterParent(ORObject.transform);
            if (grabObj.tag == "fire_sphere")
            {
                foreach (var rb in grabObj.GetComponentsInChildren<Rigidbody>())
                    rb.isKinematic = true;
                
            }
            else if (grabObj.GetComponent<Rigidbody>() != null&&grabObj.tag!="tuka")
            {
                grabObj.GetComponent<Rigidbody>().isKinematic = true;
            }

        }
        if (motiontype=="reset" && premotion != "reset")
        {
            Debug.Log("reset");
            //skeleton.onDataApplied();
            var dif = this.gameObject.transform.position - ORObject.transform.position;
            ORObject.transform.parent.transform.position += dif;

            var targetPose = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            for (int i = 0; i < offset.Length; i++)
            {
                targetPose *= Quaternion.Euler(offset[i]);
            }
            var rotationDiff = Quaternion.Inverse(ORObject.transform.rotation) * this.transform.rotation;
            this.transform.rotation = targetPose * rotationDiff;
            //var rotationMatrix = this.transform.rotation * Quaternion.Inverse(ORObject.transform.rotation);

        }
        if(motiontype=="thumbs_up"&&premotion!="thumbs_up")
        {
            Debug.Log("thumbs_up func");
            RaycastHit hit;
            if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, selectmask))
            {
                if (hit.collider.gameObject.tag == "button")
                {
                    scene_changer.Change_Scene(hit.collider.gameObject.name);
                }
                else if (hit.collider.gameObject.tag == "select_shadow"|| hit.collider.gameObject.tag == "select_fuse")
                {
                    if(hit.collider.gameObject.tag=="select_shadow")
                    {
                        var SS = hit.collider.gameObject.transform.root.GetComponent<ShadowSelecter>();
                        if (!SS.CheckHit(hit.collider.gameObject))
                        {
                            SS.Reset();
                            SS.Selected(hit.collider.gameObject);
                        }
                        else
                        {
                            SS.Reset();
                        }
                    }
                    else if (hit.collider.gameObject.tag == "select_fuse")
                    {
                        var SS = hit.collider.gameObject.transform.root.GetComponent<FuseSelecter>();
                        if (!SS.CheckHit(hit.collider.gameObject))
                        {
                            SS.Reset();
                            SS.Selected(hit.collider.gameObject);
                        }
                        else
                        {
                            SS.Reset();
                        }
                    }



                }
                else if (hit.collider.gameObject.tag == "executor")
                {
                    hit.collider.gameObject.GetComponent<ExecutePreparation>().Execute();
                }
                else if(hit.collider.gameObject.tag=="dry")
                {
                    hit.collider.gameObject.GetComponent<DryFunction>().Dry();
                }
                else if (hit.collider.gameObject.tag == "Untagged") 
                {
                    Camera.main.GetComponent<MoveCamera>().OnThumbsUp(hit.collider.gameObject);
                }
            }
            if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, layermask))
            {
                Debug.Log("scene:" + hit.collider.gameObject.name);
                if (hit.collider.gameObject.tag == "button")
                {
                    scene_changer.Change_Scene(hit.collider.gameObject.name);
                }
            }
        }
        if (motiontype == "touch" && premotion != "touch")
        {
            //RaycastHit hit;
            //if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, layermask))
            //{
            //    Debug.Log("scene:" + hit.collider.gameObject.name);
            //    if (hit.collider.gameObject.tag == "button")
            //    {
            //        scene_changer.Change_Scene(hit.collider.gameObject.name);
            //    }
            //}
            //if (Physics.Raycast(camera_ray, out hit, Mathf.Infinity, selectmask))
            //{
            //    Debug.Log("scene:" + hit.collider.gameObject.name);
            //    if (hit.collider.gameObject.tag == "button")
            //    {
            //        scene_changer.Change_Scene(hit.collider.gameObject.name);
            //    }
            //}
        }
        if (motiontype=="pseudo_grab")
        {

        }
        //RaycastHit chit;
        //if (Physics.Raycast(camera_ray, out chit, Mathf.Infinity, layermask))
        //{
        //    Debug.Log("scene:" + chit.collider.gameObject.name);
        //}
    }

    


    private void slidefunction()
    {
        Ray ray = new Ray(ORObject.transform.position, -ORObject.transform.right * length); // Rayを生成;
        if (motiontype == "touch")
        {
            lineRenderer.enabled = true;
            lineRenderer.startWidth = 0.01f;
            lineRenderer.endWidth = 0.01f;
            lineRenderer.SetPosition(0, ORObject.transform.position);
            lineRenderer.SetPosition(1, ORObject.transform.position - ORObject.transform.right * length);
        }
        else
        {
            lineRenderer.enabled = false;
            slide_flag = false;
        }


        RaycastHit hit;
        if (motiontype == "touch")//変位でスライド検出
        {
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layermask)) // もしRayを投射して何らかのコライダーに衝突したら
            {
                if (slide_flag == false)
                {
                    //Debug.Log(hit.collider.gameObject.name);
                    if (hit.collider.gameObject.tag == "scroll_panel")
                    {
                        if (prehitpos == Vector3.zero)
                        {
                            prehitpos = hit.point;
                        }
                        var dif = hit.point - prehitpos;
                        float difx = Vector3.Dot(dif, -hit.collider.gameObject.transform.forward);


                        if (Mathf.Abs(difx) > threshold)
                        {
                            var CM = hit.collider.gameObject.transform.parent.GetComponent<ChooseMove>();
                            CM?.SlideDetection((int)Mathf.Sign(difx));
                            prehitpos = Vector3.zero;

                            vibration(strength, 0.3f);
                            slide_flag = true;
                        }
                        prehitpos = hit.point;
                    }
                    else
                    {
                        if (prehitpos == Vector3.zero)
                        {
                            prehitpos = hit.point;
                        }
                        var dif = hit.point - prehitpos;
                        float difx = Vector3.Dot(dif, -hit.collider.gameObject.transform.forward);


                        if (Mathf.Abs(difx) > threshold)
                        {
                            var CM = hit.collider.gameObject.transform.root.GetComponent<ChooseMove>();
                            CM?.SlideDetection((int)Mathf.Sign(difx));
                            prehitpos = Vector3.zero;

                            vibration(strength, 0.3f);
                            if (CM?.IsAction == true)
                            {
                                slide_flag = true;
                                CM.IsAction = false;
                            }
                                
                        }
                        prehitpos = hit.point;
                    }
                }


            }
        }
        else
        {
            prehitpos = Vector3.zero;
            slide_flag = false;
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
        for(int i=0;i<savename.Length;i++)
        {
            if(IsDetectMotion(detectmotions[i]))
            {
                return savename[i];
            }
        }
        //if (IsTouchMotion())
        //    return "touch";
        //if (IsReleaseMotion())
        //    return "release";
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
            if (true)
            {
                //Debug.DrawRay(g_ray.origin, g_ray.direction, Color.red, 1f);
                //Debug.Log("transform:" + -grabfingers[i].transform.up * grabray_length);
            }
            

            RaycastHit g_hit;
            if (Physics.Raycast(g_ray, out g_hit, Mathf.Infinity,CatchableLayer))
            {
                //Debug.Log("finger:" + grabfingers[i] + " hit:" + g_hit.collider.gameObject.name);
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
                    float dot_d = Vector3.Dot(-d.Key.transform.up, -check.Key.transform.up);
                    //Debug.Log("dot_d:"+dot_d);
                    if (dot_d < anglethreshold&&grabObj==null)
                    {
                        if (grabObj != null)
                            return true;
                        if ((d.Value.tag == "grabbable"||(d.Value.tag=="gun_powder")&&d.Value.transform.root.tag!="Player")||d.Value.tag=="fuse")
                            grabObj = d.Value;
                        else if (d.Value.transform.root.tag == "shovel"|| d.Value.transform.root.tag=="fire_sphere"|| d.Value.transform.root.tag=="inside_sphere"||d.Value.transform.root.tag=="grabbable"||d.Value.transform.root.tag=="tuka"||d.Value.transform.root.tag=="bouru")
                            grabObj = d.Value.transform.root.gameObject;
                        if(d.Value.tag=="SpawnObj")
                        {
                            Debug.Log("spawn:"+ (d.Key.transform.position+(d.Key.transform.position - check.Key.transform.position) / 2));
                            grabObj=d.Value.GetComponent<SpawnController>().GenerateObject(d.Key.transform.position+(d.Key.transform.position-check.Key.transform.position)/2);
                            grabObj.GetComponent<Rigidbody>().isKinematic = true;
                        }
                        Debug.Log("root_name:"+d.Value.transform.root.name);
                        return true;
                    }
                        
                }
            }
        }
        dic.Clear();
        return false;
    }

    public bool IsDetectMotion(Motion d_motion)
    {
        bool adjustflag = false;
        for (int i = 0; i < d_motion.nodename.Count; i++)
        {
            if (!IsDetect(d_motion.nodename[i]))
            {
                continue;
            }
            adjustflag = true;
            if (Mathf.Abs(r_e(sdata.GetNodeWithName(d_motion.nodename[i]).unityTransform.localEulerAngles.z) - r_e(d_motion.node_transform_r[i].z)) > fingerthreshold)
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

    

    public Motion loadMotionData(string name)
    {
        string datastr = "";
        StreamReader reader;
        reader = new StreamReader(Application.dataPath + "/motionfiles/" + name + "data" + sdata.chains[0].dataSide + ".json");
        datastr = reader.ReadToEnd();
        reader.Close();
        Debug.Log("Loaded");
        return JsonUtility.FromJson<Motion>(datastr);
    }
}
