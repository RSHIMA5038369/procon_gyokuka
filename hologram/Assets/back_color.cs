using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class back_color : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<UnityEngine.Camera>().backgroundColor = Color.black;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
