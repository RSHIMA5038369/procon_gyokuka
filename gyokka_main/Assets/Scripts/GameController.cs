using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private GameObject[] gb;
    private Vector3[] prepos=new Vector3[2];
    private float[] dif = new float[2];
    private GameObject vrcamera;
    public float walkthreathold=0.5f;
    // Start is called before the first frame update
    void Start()
    {
        gb = GameObject.FindGameObjectsWithTag("Player");
        vrcamera = GameObject.Find("OVRCameraRig");
        for(int i=0;i<prepos.Length;i++)
        {
            prepos[i] = gb[i].transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (IsWalk())
        {
            Debug.Log("camera:" + Camera.main.gameObject.name);
            vrcamera.transform.Translate(Camera.main.transform.forward);
        }
    }

    private bool IsWalk()
    {
        bool walkflag = true;
        float sign = 1;
        for (int i = 0; i < gb.Length; i++)
        {
            dif[i] = gb[i].transform.position.y - prepos[i].y;
            if (Mathf.Abs(dif[i]) < walkthreathold)
                return false;
            sign *= dif[i];
        }
        if (sign > 0)
            walkflag = false;
        return walkflag;
    }
}
