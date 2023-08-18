using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class click : MonoBehaviour
{

    public void OnClick() {
        Debug.Log("OnClick");
    }

    public void Choose() {
        gameObject.transform.position = new Vector3(Camera.main.transform.position.x+3, Camera.main.transform.position.y-5, Camera.main.transform.position.z+11);
    }
}
