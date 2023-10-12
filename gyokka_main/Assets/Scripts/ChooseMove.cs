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

    public int explanation_panel_num=0;
    public GameObject[] UI_panels;
    public bool IsAction=false;

    private void Start()
    {
        if (UI_panels.Length > 0)
        {
            if(UI_panels[explanation_panel_num].activeSelf==false)
            {
                for(int i = 0; i < UI_panels.Length; i++)
                {
                    if(UI_panels[i].activeSelf==true)
                    {
                        explanation_panel_num = i;
                        return;
                    }
                }
            }
        }   
    }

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
        Debug.Log("slide_dete");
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
        IsAction = true;
    }

    public void panelslide()
    {
        var SC = this.GetComponent<StarSelecter>();
        if (slidenum > 0)
        {
            SC.index--;
        }

        else
            SC.index++;
        SC.DisplayStars();
        IsAction = true;
    }

    public void explanationpanelslide()
    {

        if (slidenum > 0&& 0 < explanation_panel_num)
        {
            UI_panels[explanation_panel_num].SetActive(false);
            explanation_panel_num--;
            IsAction = true;
        }

        else if(slidenum < 0&&UI_panels.Length-1>explanation_panel_num)
        {
            UI_panels[explanation_panel_num].SetActive(false);
            explanation_panel_num++;
            IsAction = true;
        }
        //else if (slidenum < 0 && UI_panels.Length - 1 <= explanation_panel_num)
        //{
        //    UI_panels[explanation_panel_num].transform.parent.gameObject.SetActive(false);
        //}
        Debug.Log("slide:"+UI_panels.Length);
        UI_panels[explanation_panel_num].SetActive(true);
    }
}
