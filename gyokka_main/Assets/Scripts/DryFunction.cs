using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DryFunction : MonoBehaviour
{
    public GameObject D_Light;
    public int rotation_angle=3;
    public GameObject pseudo_powder;
    public OtamaController OC;
    public void Dry()
    {
        if (OC.require_dry == false)
            return;
        Debug.Log("dry");
        pseudo_powder.SetActive(true);
        StartCoroutine(Day_Change());
    }
    public void DrySphere()
    {
        Debug.Log("dry");
        pseudo_powder.SetActive(true);
        StartCoroutine(Day_Change());
    }
    IEnumerator Day_Change()
    {
        for(int i=0;i<360;i+=rotation_angle)
        {
            D_Light.transform.Rotate(new Vector3(rotation_angle, 0f, 0f));
            yield return new WaitForSeconds(0.01f);
        }
        pseudo_powder.SetActive(false);
        if(OC!=null)
            OC.require_dry = false;
        yield return null;
    }
}
