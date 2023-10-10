using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragObject : MonoBehaviour {
    private Vector3 mOffset;
    private float mZCoord;
    private Vector3 velocity;
    float speed;
    private Vector3 _prevPosition;
    public Vector3 firstPosition;
    public Quaternion firstRotation;
    public GameObject showobj;
    public Vector3 angle;
    public Vector3 startrt;
    private float threshold = 0;
    int amount = 0;
    int sc = 0;
    float wh = 0;
    public float limitweight = 0;
    bool act;
    string tags;
    int ei;
    [SerializeField]
    private GameObject Mcamera;
    [SerializeField]
    private List<ParticleSystem> powderList = new List<ParticleSystem>();
    [SerializeField]
    List<Material> materialList = new List<Material>();
    List<string> tagList = new List<string>();
    List<float> amountList = new List<float>();
    float[] kayakuamount = { 0,0,0,0,0,0,0,0,0,0,0,0};
    public int plus_amount = 100;
    Measurements ME;
    string weihttag;
    public float x = 0, y = 0, z = 0;
    public float exeangle = 270;
    



    private void Awake()
    {
        foreach(ParticleSystem pl in powderList)
        {
            pl.Stop();
        }
        startrt = this.transform.eulerAngles;

        
    }

    private void Start() {
        // 初期位置を保持
        tagList.Add("kariumu");
        tagList.Add("magunariumu");
        tagList.Add("pori");
        tagList.Add("gomu");
        tagList.Add("rejinn");
        tagList.Add("sutorontiumu");
        tagList.Add("natoriumu");
        tagList.Add("bariumu");
        tagList.Add("dou");
        tagList.Add("pink");
        tagList.Add("yellow");
        tagList.Add("green");
        tagList.Add("bouru");
        _prevPosition = transform.position;
        firstPosition = transform.position;
        firstRotation = transform.rotation;
        ME = GameObject.FindWithTag("bouru").GetComponent<Measurements>();
        //powder.gameObject.SetActive(false);

    }

    private void Update() {



        // deltaTimeが0の場合は何もしない
        if (Mathf.Approximately(Time.deltaTime, 0))
            return;

        // 現在位置取得
        var position = transform.position;

        // 現在速度計算
        velocity = (position - _prevPosition) / Time.deltaTime;

        // 現在速度をログ出力
        //print($"velocity = {velocity}");

        // 前フレーム位置を更新
        _prevPosition = position;

        speed = (velocity.x * velocity.x + velocity.y * velocity.y + velocity.z * velocity.z) / 10;
        //Debug.Log(speed);

        //ChangeAngle();
        //movecamera();

        ////角度の取得
        angle = transform.eulerAngles;

        //Debug.Log(angle);


        if (Vector3.Dot(this.transform.forward,Vector3.down)>threshold&&amount>0)
        {
            switch(tags)
            {
                case "kariumu":
                    powderList[1].Play();
                    kayakuamount[0] += plus_amount;
                    ME.kayaku_index = 0;
                   
                    break;
                case "pori":
                    powderList[1].Play();
                    kayakuamount[2] += plus_amount;
                    ME.kayaku_index = 2;

                    break;
                case "sutorontiumu":
                    powderList[1].Play();
                    kayakuamount[5] += plus_amount;
                    ME.kayaku_index = 5;

                    break;
                case "natoriumu":
                    powderList[1].Play();
                    kayakuamount[6] += plus_amount;
                    ME.kayaku_index = 3;

                    break;
                case "bariumu":
                    powderList[1].Play();
                    kayakuamount[7] += plus_amount;
                    ME.kayaku_index = 7;

                    break;
                case "gomu":
                    powderList[2].Play();
                    kayakuamount[3] += plus_amount;
                    ME.kayaku_index = 3;

                    break;
                case "rejinn":
                    powderList[2].Play();
                    kayakuamount[4] += plus_amount;
                    ME.kayaku_index = 4;

                    break;
                case "dou":
                    powderList[3].Play();
                    kayakuamount[8] += plus_amount;
                    ME.kayaku_index = 8;

                    break;
                case "pink":
                    powderList[4].Play();
                    kayakuamount[9] += plus_amount;
                    ME.kayaku_index = 9;

                    break;
                case "yellow":
                    powderList[5].Play();
                    kayakuamount[9] += plus_amount;
                    ME.kayaku_index = 9;

                    break;
                case "green":
                    powderList[6].Play();
                    kayakuamount[9] += plus_amount;
                    ME.kayaku_index = 9;

                    break;
                case "magunariumu":
                    powderList[7].Play();
                    kayakuamount[1] += plus_amount;
                    ME.kayaku_index = 1;

                    break;
            }
            tags = "untagged";

            //Debug.Log(this.gameObject.name);
           

            amount=0;
            ME.weightup(this.gameObject.name);


        }
        else if (Vector3.Dot(this.transform.forward, Vector3.down) > threshold || amount == 0)
        {
            switch (tags)
            {
                case "kariumu":
                case "pori":
                case "sutorontiumu":
                case "natoriumu":
                case "bariumu":
                    
                    powderList[1].Stop();
                    break;
                case "gomu":
                case "rejinn":
                    powderList[2].Stop();
                    break;
                case "dou":
                    powderList[3].Stop();
                    break;
                case "pink":
                    powderList[4].Stop();
                    break;
                case "yellow":
                    powderList[5].Stop();
                    break;
                case "green":
                    powderList[6].Stop();
                    break;
                case "magunariumu":
                    powderList[7].Stop();
                    break;
            }
        }        
           
       
        

        //if (showobj.activeSelf == true) {
        //    if (speed > 250 && amount>0) {
        //        switch (tags)
        //        {
        //            case "kariumu":
        //                powderList[8].Play();
        //                kayakuamount[0]++;
        //                ei = 8;
        //                break;
        //            case "pori":
        //                powderList[8].Play();
        //                kayakuamount[1]++;
        //                ei = 8;
        //                break;
        //            case "sutorontiumu":
        //                powderList[8].Play();
        //                kayakuamount[2]++;
        //                ei = 8;
        //                break;
        //            case "natoriumu":
        //                powderList[8].Play();
        //                kayakuamount[3]++;
        //                ei = 8;
        //                break;
        //            case "bariumu":
        //                powderList[8].Play();
        //                kayakuamount[4]++;
        //                ei = 8;
        //                break;
        //            case "gomu":
        //                powderList[9].Play();
        //                kayakuamount[5]++;
        //                ei = 9;
        //                break;
        //            case "rejinn":
        //                powderList[9].Play();
        //                kayakuamount[6]++;
        //                ei = 9;
        //                break;
        //            case "dou":
        //                powderList[10].Play();
        //                kayakuamount[7]++;
        //                ei = 10;
        //                break;
        //            case "pink":
        //                powderList[11].Play();
        //                kayakuamount[8]++;
        //                ei = 11;
        //                break;
        //            case "yellow":
        //                powderList[12].Play();
        //                kayakuamount[9]++;
        //                ei = 12;
        //                break;
        //            case "green":
        //                powderList[13].Play();
        //                kayakuamount[10]++;
        //                ei = 13;
        //                break;
        //            case "magunariumu":
        //                powderList[14].Play();
        //                kayakuamount[11]++;
        //                ei = 14;
        //                break;
        //        }
        //        amount--;
        //        limitweight++;
        //    }
        //    powderList[ei].Stop();
        //}

        //Debug.Log("amount="+amount);


        if (amount < 0)
            amount = 0;

        if (amount == 0)
        {
            showobj.SetActive(false);
        }
    }

    void OnMouseDown() {
        mZCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        mOffset = gameObject.transform.position - GetMouseWorldPos();
    }

    private Vector3 GetMouseWorldPos() {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = mZCoord;

        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDrag() {
        transform.position = GetMouseWorldPos() + mOffset;
    }


    void movecamera()
    {
        if (Input.GetKey(KeyCode.W))
            Mcamera.transform.position -= new Vector3(0, 0, 1) * Time.deltaTime;
        if (Input.GetKey(KeyCode.A))
            Mcamera.transform.position += new Vector3(1, 0, 0) * Time.deltaTime;
        if (Input.GetKey(KeyCode.D))
            Mcamera.transform.position -= new Vector3(1, 0, 0) * Time.deltaTime;
        if (Input.GetKey(KeyCode.S))
            Mcamera.transform.position += new Vector3(0, 0, 1) * Time.deltaTime;

    }
    

    void OnCollisionEnter(Collision collision) {
        // 衝突した相手にKayakuタグが付いているとき
        int i=0;

        foreach(string tl in tagList)
        {
           // Debug.Log(collision.gameObject.name + "=" + tl);
            if(collision.gameObject.tag == tl)
            {
                showobj.SetActive(true);
                switch (tags)
                {
                    case "kariumu":
                    case "pori":
                    case "sutorontiumu":
                    case "natoriumu":
                    case "bariumu":
                        i = 0;
                        break;
                    case "gomu":
                    case "rejinn":
                        i = 1;
                        break;
                    case "dou":
                        i = 2;
                        break;
                    case "pink":
                        i = 4; 
                        break;
                    case "yellow":
                        i = 3;
                        break;
                    case "green":
                        i = 5;
                        break;
                    case "magunariumu":
                        i = 6;
                        break;
                    case "bouru":
                        ME.weightdown(this.gameObject.name);
                        break;
                }
                
                showobj.gameObject.GetComponent<Renderer>().material = materialList[i];
                amount = plus_amount;
                tags = tl;
                break;
            }
            
           
        }


        
    }

    void ChangeAngle()
    {
       

        if (Input.GetKey(KeyCode.Q))
        {

            this.transform.eulerAngles = new Vector3(-110, -90, 90);

        }

        if (Input.GetKeyUp(KeyCode.Q))
        {
            this.transform.eulerAngles = startrt;
        }
    }

    
}