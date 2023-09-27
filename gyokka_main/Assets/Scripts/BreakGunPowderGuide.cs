using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakGunPowderGuide : MonoBehaviour
{
    public GameObject break_gun_powder;
    private bool flag = false;
    // Start is called before the first frame update
    void Start()
    {
        break_gun_powder.SetActive(false);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(this.gameObject.transform.root.tag!="inside_sphere"&&break_gun_powder.activeSelf==false&&flag==false)
        {
            flag = true;
            break_gun_powder.SetActive(true);
        }
    }
}
