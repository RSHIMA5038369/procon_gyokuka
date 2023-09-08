using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DayController : MonoBehaviour
{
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
        r.x = -10;
        this.transform.rotation = Quaternion.Euler(r);
    }
    public void ChangeNoon()
    {

    }
}
