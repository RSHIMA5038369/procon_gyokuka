/*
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
    public int k=0;
    public float scale=0.0f;
    

    void Start()
    {
        otama=GameObject.FindGameObjectWithTag("otama");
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
        for(int i=0;i<gb.Count;i++)
        {
            gb[i].transform.localScale=
        }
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
            transform.Rotate(0, 0, 2.0f, Space.Self);
            //Debug.Log(scale);
            //this.gameObject.transform.localScale+=new Vector3(0.000001f,0.000001f,0.000001f);
            /*
            if(scale>this.gameObject.transform.localScale.x)
            {
                this.gameObject.transform.localScale+=new Vector3(0.000001f,0.000001f,0.000001f);
            }
            
            if(scale>this.gameObject.transform.localScale.x&&isTrue==true)
            {
                this.gameObject.transform.localScale+=new Vector3(0.000001f,0.000001f,0.000001f);
            }
            
        }
        if(Input.GetKey("z"))
        {
            isTrue=false;
        }

        if(Input.GetKey("t"))
        {
            Debug.Log(scale);
            Debug.Log(this.gameObject.transform.localScale.x);
        }

        
        /*
        if(Input.GetKeyUp(KeyCode.Return))
        {
            var rb = GetComponent<Rigidbody>();
            if(rb!=null)
            {
                rb.isKinematic=false;
                this.transform.parent=null;
                Vector3 a=otama.transform.rotation.eulerAngles;
                Debug.Log(a);
            }
            
        }
        
        Vector3 rotate_otama=otama.transform.rotation.eulerAngles;
        
        if(rotate_otama.x>=0&&rotate_otama.x<=90)
        {
            var rb = GetComponent<Rigidbody>();
            if(rb!=null)
            {
                rb.isKinematic=false;
                this.transform.parent=null;
            }
            
        }

        if(rotate_otama.x>=320)
        {
            var rb = GetComponent<Rigidbody>();
            if(rb!=null)
            {
                rb.isKinematic=false;
                this.transform.parent=null;
            }
           
        }
           
    }
    public void Add_sphere()

    {
        
        for(int i=1;i<=50;i++)
        {
            /*
            float rand = Random.Range(-0.05f, 0.05f);
            Vector3 pos = new Vector3(1.357f+rand, 0.681f+rand,0.618f+rand);
            gb.Add(Instantiate(Sphere, pos, Quaternion.identity));
            gb[gb.Count-1].transform.SetParent(otama.transform);
            Debug.Log(gb[gb.Count-1].transform.parent);
            
            float randx = Random.Range(-0.05f, 0.05f);
            float randy = Random.Range(-0.02f, 0.02f);
            float randz = Random.Range(-0.05f, 0.05f);
            Vector3 a=otama.transform.position;
            Vector3 pos = new Vector3(a.x+randx, a.y+randy,a.z+randz);
            gb.Add(Instantiate(Sphere, pos, Quaternion.identity));
            gb[gb.Count-1].transform.SetParent(otama.transform);
            Debug.Log(gb[gb.Count-1].transform.parent);
            

        }
                
    
    }

    void  OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name=="Sphere 1(Clone)")
        {
            //this.gameObject.transform.localScale+=new Vector3(0.0001f,0.0001f,0.0001f);
            k++;
            Invoke("Delete",3);
            
        }
    }

    void Delete()
    {
        Destroy(GameObject.Find("Sphere 1(Clone)"));
        k=0;
    }

    void UpZouhuku()
    {
        scale=this.gameObject.transform.localScale.x+(float)k/1000;
    }
}
*/