using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UV : MonoBehaviour
{

    private Mesh myMesh;

    // Start is called before the first frame update
    void Start()
    {
        myMesh = gameObject.GetComponent<MeshFilter>().mesh;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2[] nUV = myMesh.uv;
        for (int i=0; i < myMesh.uv.Length; i++)
        {
            nUV[i].x *= 0.99f;
            nUV[i].y *= 0.99f;
            Debug.Log(nUV[i].x);
        }
        myMesh.uv = nUV;
        
    }
}
