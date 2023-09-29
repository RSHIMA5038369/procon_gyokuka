using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateParticles : MonoBehaviour
{
    public int p_num = 10;
    public GameObject origin_object;
    public Vector3 displacement=new Vector3(0,0,0);
    public string starnum = "0";
    public Vector3 minimumScale = new Vector3(0.03f, 0.03f, 0.03f);
    // Start is called before the first frame update
    void Start()
    {
        //Generate_Objects();
        Invoke("Generate", 1);
    }
    void Generate()
    {
        
        for (int i = 0; i < p_num; i++)
        {
            var obj=Instantiate(origin_object, this.gameObject.transform.position, Quaternion.identity);
            obj.transform.SetParent(this.gameObject.transform,false);
            //var obj = Instantiate(origin_object, this.gameObject.transform.transform,false);
            Debug.Log("scale:" + obj.transform.lossyScale);
            if (obj.transform.lossyScale.x==0)
            {
                obj.transform.localScale = minimumScale;
                Debug.Log("scale:" + obj.transform.lossyScale); //¬‚³‚·‚¬‚é‚Æ0‚É‚È‚Á‚Ä‚µ‚Ü‚¤ ¢ŠE‚ÌƒXƒP[ƒ‹‚ð10”{‚É‚·‚éH
            }
                
            
            
            //obj.transform.SetParent(this.gameObject.transform,false);
            obj.transform.localPosition = Vector3.zero + i * displacement;
            obj.name = starnum;
            Debug.Log("localscale:" + obj.transform.localScale);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.C))
        {
            var obj = Instantiate(origin_object, this.gameObject.transform.position, Quaternion.identity);
            obj.transform.SetParent(this.gameObject.transform);
            obj.name = starnum;
        }
    }
    public void Generate_Objects()
    {
        var obj = Instantiate(origin_object, this.gameObject.transform.position, Quaternion.identity);
        obj.name = origin_object.name;
    }
}
