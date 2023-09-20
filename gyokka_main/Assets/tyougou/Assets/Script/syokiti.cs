using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class syokiti : MonoBehaviour
{

    private Vector3 firstPos;

    // Start is called before the first frame update
    void Start()
    {
        firstPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space)) {
            gameObject.transform.position = firstPos;
        }
    }
}
