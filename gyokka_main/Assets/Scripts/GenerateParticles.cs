using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateParticles : MonoBehaviour
{
    public int p_num = 10;
    public GameObject origin_object;
    public Vector3 displacement=new Vector3(0,0,0);
    public string starnum = "0";
    // Start is called before the first frame update
    void Start()
    {
        for(int i=0;i<p_num;i++)
        {
            var obj=Instantiate(origin_object, this.gameObject.transform.position+i*displacement, Quaternion.identity);
            obj.transform.SetParent(this.gameObject.transform);
            obj.name = starnum;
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
}
