using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public class ChooseMove : MonoBehaviour
{
    // 中心点
    [SerializeField] private Transform _center;

    // 回転軸
    [SerializeField] private Vector3 _axis = Vector3.up;

    public UnityEvent slideEvent;

    bool rot = true;

    public float speed = 1f;
    Text text;
    int slidenum=0;

    IEnumerator rt1()
    {
        int i = 0;
        while (i < 90/speed)
        {
            i++;
            transform.RotateAround(_center.position, _axis, speed);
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
            transform.RotateAround(_center.position, _axis, -1 * speed);
            yield return null;
        }
        rot = true;
    }

    public void SlideDetection(int num)
    {
        slidenum = num;
        slideEvent.Invoke();
    }


    public void panelrotation()
    {
        if (rot == false)
            return;
        rot = false;
        if (slidenum > 0)
            StartCoroutine(rt1());
        else
            StartCoroutine(rt2());
    }

    public void panelslide()
    {
        var SC = this.GetComponent<StarController>();
        if (slidenum > 0)
        {
            SC.index--;
        }

        else
            SC.index++;
        SC.DisplayStars();
    }
}
