using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Measurements : MonoBehaviour
{
    private Vector3 mOffset;
    private float mZCoord;
    public float weight=0;
    [SerializeField]
    private GameObject memori;
    public GameObject b1;
    public GameObject bouru;
   // private Color newcolor;
    private Vector3 startps;
    private Vector3 startrt;
    private Vector3 startwg;
    private Vector3 nowwg;
    private float cr = 0;
    public  float totalweight = 0;
    private string tags;
    [SerializeField]
    private List<ParticleSystem> effectList = new List<ParticleSystem>();
    DragObject DO;
    GameObject clickedGameObject;
    private float limitweight=0;
    public List<Material> PMList = new List<Material>();
    bool flag = false;
    public float angle_threshold=0.7f;
    public float[] kayakuamount = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    public List<int> kayaku_order=new List<int>();
    public int kayaku_index = -1;
    private int pre_kayaku_index = -1;

    private void Awake()
    {
        foreach (ParticleSystem pl in effectList)
        {
            pl.Stop();
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        //Debug.Log(memori.transform.eulerAngles);
        Rigidbody rb = memori.AddComponent<Rigidbody>();
        startps = this.transform.position;
        startrt = this.transform.localEulerAngles;
        //startwg = memori.transform.localEulerAngles;
        startrt = this.transform.eulerAngles;

    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {

            clickedGameObject = null;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit = new RaycastHit();

            if (Physics.Raycast(ray, out hit))
            {
                clickedGameObject = hit.collider.gameObject;
            }

            
        }
        movert();
        memori.transform.localEulerAngles = new Vector3(0.0f, 0.0f, weight / 5);
        //Debug.Log(this.transform.localEulerAngles);
        
        //if(this.transform.localEulerAngles.x ==)

        if(weight == 0)
        {
            b1.SetActive(false);
        }
    }

    void OnParticleCollision(GameObject obj)
    {
        
        if(limitweight >= weight)
        {
            weight=limitweight;
            Debug.Log("wight++:" + weight);
        }
            

        Debug.Log("wight="+weight);
        Debug.Log("limitwight =" + limitweight);
        //Debug.Log("tag=" + obj.gameObject.name);
        
        
        //nowwg = memori.transform.localEulerAngles;
        b1.SetActive(true);

        switch(obj.gameObject.name)
        {
            case "white":
            case "siro":
                //newcolor = new Vector4(0.1f, 0.1f, 0.1f, 0.1f);
                b1.GetComponent<Renderer>().material.color = Color.white;
                tags = "siro";
                break;
            case "black1":
            case "black2":
            case "kuro":
            case "kuro2":
                //newcolor = new Vector4(-0.1f, -0.1f, -0.1f, 0.1f);
                b1.GetComponent<Renderer>().material.color = Color.black;
                tags = "kuro";
                break;
            case "pink":
            case "pi":
                //newcolor = new Vector4(0.1f, 0, 0.1f, 0.1f);
                b1.GetComponent<Renderer>().material.color = Color.gray;
                tags = "pink";
                break;
            case "yellow":
            case "yellow2":
            case "ki":
            case "siro2":
               //newcolor = new Vector4(0.1f, 0.092f, 00.016f, 0.1f);
                b1.GetComponent<Renderer>().material.color = Color.yellow;
                tags = "ki";
                break;
            case "green":
            case "midori":
                //newcolor = new Vector4(0, 0 ,0.1f,0.1f);
                b1.GetComponent<Renderer>().material.color = Color.green;
                tags = "midori";
                break;
        }

            

        
        //memori.transform.rotation = Quaternion.Euler(0.0f, 0.0f, -weight);
        //memori.transform.Rotate(new Vector3(0, 0,1),weight);
        //Debug.Log(memori.transform.eulerAngles);
    }

    void OnMouseDown()
    {
        mZCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        mOffset = gameObject.transform.position - GetMouseWorldPos();
        //memori.transform.eulerAngles = startwg;
    }

    void movert()
    {
        if (Vector3.Dot(Vector3.down, this.transform.forward) > angle_threshold && weight > 0)
        {
            if(pre_kayaku_index!=kayaku_index)
            {
                kayaku_order.Add(kayaku_index);
            }
            //bouru.transform.rotation = Quaternion.Euler(90, 90, 45);
            //effectList[0].Play();
            switch (tags)
            {
                case "siro":
                    effectList[0].Play();
                    break;
                case "kuro":
                    effectList[1].Play();
                    break;
                case "pink":
                    effectList[2].Play();
                    break;
                case "ki":
                    effectList[3].Play();
                    break;
                case "midori":
                    effectList[4].Play();
                    break;
            }
            Debug.Log("limit_weight_Me:" + limitweight+",weight:"+weight);
            kayakuamount[kayaku_index]++;
            totalweight++;
            weight--;
            limitweight--;

            if (weight == 0)
            {
                foreach (ParticleSystem pl in effectList)
                {
                    pl.Stop();
                    limitweight=0;
                }

            }

            if (limitweight < 0)
                limitweight = 0;


        }
        //else if (Vector3.Dot(Vector3.down, this.transform.forward) <= angle_threshold)
        //{
        //    foreach (ParticleSystem pl in effectList)
        //    {
        //        pl.Stop();
        //    }

        //}
    }
    

    public void ResetPos()
    {
        this.transform.position = startps;
        this.transform.eulerAngles = startrt;


    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = mZCoord;

        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDrag()
    {
        transform.position = GetMouseWorldPos() + mOffset;
    }

    public void weightup(string name)
    {
        if (name == "100g")
            limitweight += 100;
        if (name == "50g")
            limitweight += 50;
        if (name == "10g")
            limitweight += 10;

        flag = true;
    }

    public void weightdown(string name)
    {
        if (limitweight > 0 && weight > 0 && flag)
        {
            if (name == "100g")
            {
                limitweight -= 100;
                weight -= 100;
            }
            if (name == "50g")
            {
                limitweight -= 50;
                weight -= 50;
            }
            if (name == "10g")
            {
                limitweight -= 10;
                weight -= 10;
            }
            flag = false;
        }
        
        else
        {
            limitweight = 0;
            weight = 0;
        }
           
    }

}


