using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UV : MonoBehaviour
{

    private Mesh myMesh;
    //public Texture2D tex;

    // Start is called before the first frame update
    void Start()
    {
        myMesh = gameObject.GetComponent<MeshFilter>().mesh;
        //tex = this.GetComponent<MeshRenderer>().material.mainTexture as Texture2D;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2[] nUV = myMesh.uv;
        for (int i = 0; i < myMesh.uv.Length; i++)
        {
            //Debug.Log(GetPixels(Mathf.FloorToInt(nUV[i].x * tex.width), Mathf.FloorToInt(nUV[i].y * tex.height), 1, 1));
            //Debug.Log("x:" + nUV[i].x);
            //Debug.Log("y:" + nUV[i].x);
        }

    }
}
