using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bouru : MonoBehaviour
{
    public GameObject amountobj;
    Measurements ME;
    Color gray;
    // Start is called before the first frame update
    void Start()
    {
        ME = GameObject.FindWithTag("bouru").GetComponent<Measurements>();
    }

    // Update is called once per frame
    void Update()
    {
        if(amountobj.transform.localScale.x <= 0.3f)
            amountobj.transform.localScale = new Vector3(ME.totalweight/1000, ME.totalweight/1000, ME.totalweight/1000);
        if(amountobj.transform.localPosition.z <= 0.025)
            amountobj.transform.localPosition = new Vector3(-0f, -0f,-0.25f+ME.totalweight / 2200);
        amountobj.GetComponent<Renderer>().material.color = new Color(1-ME.totalweight / 1000, 1-ME.totalweight / 1000, 1-ME.totalweight / 1000, 1-ME.totalweight / 1000);
    }
    //scale all 0.3  position xy -0.004 z0.025

   
}
