using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseMove : MonoBehaviour
{
    // 中心点
    [SerializeField] private Vector3 _center;

    // 回転軸
    [SerializeField] private Vector3 _axis = Vector3.up;

    bool rot = true;

    public float speed = 1f;

    // Start is called before the first frame update
    void Start()
    {
        _center = GameObject.Find("CenterPos").transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        //if (Input.GetKeyDown(KeyCode.D) && rot == true) {
        //    rot = false;
        //    StartCoroutine(rt1());
        //}

        //if (Input.GetKeyDown(KeyCode.A) && rot == true) {
        //    rot = false;
        //    StartCoroutine(rt2());
        //}


    }
        // 中心点centerの周りを、軸axisで円運動
        // Dキー（右回転）
    IEnumerator rt1()
    {
        int i = 0;
        while (i < 90/speed)
        {
            i++;
            transform.RotateAround(_center, _axis, speed);
            yield return null;
        }
        rot = true;
    }

    // Aキー（左回転）
    IEnumerator rt2()
    {
        int i = 0;
        while (i < 90/speed)
        {
            i++;
            transform.RotateAround(_center, _axis, -1 * speed);
            yield return null;
        }
        rot = true;
    }
    public void panelrotation(int num)
    {
        if (rot == false)
            return;
        rot = false;
        if (num == 1)
            StartCoroutine(rt1());
        else
            StartCoroutine(rt2());
    }
}
