using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scop : MonoBehaviour
{

    private Vector3 defaultPos;

    // Start is called before the first frame update
    void Start()
    {
        defaultPos = transform.position;
    }

    //　ドラッグされた時
    private void OnMouseDrag() {
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        transform.position = ray.GetPoint(10f);
    }

}
