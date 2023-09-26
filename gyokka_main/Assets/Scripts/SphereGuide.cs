using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereGuide : MonoBehaviour
{
    List<GameObject> guide = new List<GameObject>();
    public GameObject prefab;
    private float theta;
    public float theta_angle;
    private float phi;
    public float phi_angle;
    public GameObject[] guide_balls;
    public GameObject inside_guide_semisphere;
    public float[] add_angles;
    public int stair_num=0;
    private int pre_stair_num = 0;
    Dictionary<int, List<GameObject>> guide_ball_dic = new Dictionary<int, List<GameObject>>();

    //x^2+y^2=r1^2
    //(x-a)^2+(y-b)^2=r2^2
    //-2ax+a^2-2by+b^2-r1^2+r2^2=0

    // Start is called before the first frame update
    void Start()
    {
        for(int i=0;i<guide_balls.Length;i++)
        {
            List<GameObject> gb = new List<GameObject>();
            gb.Add(guide_balls[i]);
            if (i != 0)
            {
                guide_balls[i].GetComponent<MeshRenderer>().enabled = false;
                guide_balls[i].GetComponent<SphereCollider>().enabled = false;
            }
            for(theta=add_angles[i];theta<360;theta+=add_angles[i])
            {
                var guide_object = Instantiate(prefab, guide_balls[i].transform.position, Quaternion.identity);
                guide_object.transform.localScale = guide_balls[i].transform.lossyScale;
                guide_object.transform.RotateAround(new Vector3(this.transform.position.x,guide_balls[i].transform.position.y,this.transform.position.z), Vector3.up, theta);
                guide_object.transform.SetParent(guide_balls[i].transform.parent.transform);
                if(i!=0)
                {
                    guide_object.GetComponent<MeshRenderer>().enabled = false;
                    guide_object.GetComponent<SphereCollider>().enabled = false;
                }
                gb.Add(guide_object);
            }
            guide_ball_dic.Add(i, gb);
        }
        if (inside_guide_semisphere != null)
            inside_guide_semisphere.SetActive(false);
        //GameObject.FindGameObjectsWithTag("")
        //for(theta=0;theta<85;theta+=theta_angle)
        //{  
        //    for(phi=0;phi<360;phi+=phi_angle)
        //    {
        //        var guide_object = Instantiate(prefab, this.transform.position+new Vector3(0,-this.transform.localScale.x,0), Quaternion.identity);
        //        guide_object.transform.RotateAround(this.gameObject.transform.position, Vector3.forward, theta);
        //        guide_object.transform.RotateAround(this.gameObject.transform.position, Vector3.up, phi);
                
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        bool flag = true;
        if (guide_ball_dic.TryGetValue(stair_num, out var dic))
        {
            foreach (var guide in dic)
            {
                if (guide.TryGetComponent<Guide_Script>(out var gs))
                {
                    if(gs.on_ball==false)
                    {
                        flag = false;
                        break;
                    }
                }
            }
        }
        
        if (flag == true)
        {
            stair_num++;
            
        }
        if(stair_num!=pre_stair_num)
        {
            pre_stair_num = stair_num;
            if (stair_num >= guide_balls.Length)
            {
                if (inside_guide_semisphere != null)
                    inside_guide_semisphere.SetActive(true);
                this.enabled = false;
            }
            else
                DisplayNextGuide();
        }
        
    }
    void DisplayNextGuide()
    {
        foreach (var guide in guide_ball_dic[stair_num])
        {
            guide.GetComponent<MeshRenderer>().enabled = true;
            guide.GetComponent<SphereCollider>().enabled = true;
        }
    }
}
