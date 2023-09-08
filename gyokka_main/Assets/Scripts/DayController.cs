using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DayController : MonoBehaviour
{
    public float night_angle = -10;
    public float noon_angle = 50;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ChangeNight();
        }
    }

    public void ChangeNight()
    {
        var r = this.transform.rotation.eulerAngles;
        r.x = night_angle;
        this.transform.rotation = Quaternion.Euler(r);
    }
    public void ChangeNoon()
    {
        var r = this.transform.rotation.eulerAngles;
        r.x = noon_angle;
        this.transform.rotation = Quaternion.Euler(r);
    }
}
