/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aaa : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Fukusei : MonoBehaviour
{
    // プレハブ格納用
    public GameObject Sphere;
    private Animator anim;
    private List<GameObject> gb =new List<GameObject>();
    public int particle_num=30;

    public float sx,sy,sz=0.0001f;
    public bool isOriginal=true;
    // Start is called before the first frame update

    public bool isTrue=false;
    public GameObject otama;
    

    void Start()
    {

        if(isOriginal)
        {
                for(int i=1;i<=particle_num;i++)
                {
                    float rand = Random.Range(-0.05f, 0.05f);
                    // 生成位置
                    Vector3 pos = new Vector3(0.032f+rand, 0.597f+rand,0.24f+rand);
                    // プレハブを指定位置に生成
                    gb.Add(Instantiate(Sphere, pos, Quaternion.identity));
                }
        }
        
    }

    void Update()
    {
        var rb = GetComponent<Rigidbody>();
        /*
       if (Input.GetKey("a"))
       {
            this.gameObject.transform.localScale+=new Vector3(0.000001f,0.000001f,0.000001f);
       }
        /*
        isTrue=true;
        if (Input.GetKey("a"))
        {
            
            while(isTrue==true)
            {
                
                this.gameObject.transform.localScale+=new Vector3(0.000001f,0.000001f,0.000001f);
                
                if(Input.GetKey("z"))
                {
                    isTrue=false;
                }
            
            }
        }
        */
    

    /*
        void Start()
        {
            anim = Sphere.GetComponent<Animator>();
            for(int i=1;i<=particle_num;i++)
            {
                // 生成位置
                Vector3 pos = new Vector3(2.7f, 189.6f, 53.9f);
                // プレハブを指定位置に生成
                gb.Add(Instantiate(Sphere, pos, Quaternion.identity));
            }

            
        }
    
        // Update is called once per frame
        void Update()
        {
            
            if (Input.GetKey(KeyCode.Space))
            {
                foreach(var anim in gb)
                    anim.GetComponent<Animator>().SetBool("bool_Scale", true);
            }

            if(Input.GetKey("b"))
            {
                foreach(var anim in gb)
                    anim.GetComponent<Animator>().SetBool("bool_stop", true);
            }
            

            
        } 
        
        
        if(Input.GetKey("a"))
        {
            isTrue=true;
        }
        if(isTrue==true)
        {
            transform.Rotate(0, 0, 2.0f, Space.Self);this.gameObject.transform.localScale+=new Vector3(0.000001f,0.000001f,0.000001f);
        }
        if(Input.GetKey("z"))
        {
            isTrue=false;
        }
        
        if(Input.GetKeyUp(KeyCode.Return))
        {
            rb.isKinematic=false;
            this.transform.parent=null;
        }   
    }
    public void Add_sphere()
    {
        
        for(int i=1;i<=10;i++)
        {
            
            float rand = Random.Range(-0.05f, 0.05f);
                 // 生成位置
            Vector3 pos = new Vector3(1.357f+rand, 0.681f+rand,0.618f+rand);
                    // プレハブを指定位置に生成
            gb.Add(Instantiate(Sphere, pos, Quaternion.identity));
            gb[gb.Count-1].transform.SetParent(otama.transform);
            Debug.Log(gb[gb.Count-1].transform.parent);
            

        }
                
    
    }

    
}
*/