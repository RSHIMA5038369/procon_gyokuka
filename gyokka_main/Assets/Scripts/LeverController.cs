using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverController : MonoBehaviour
{
    public GameObject kiln;
    public float anglethreshold = 35;
    public bool is_rotating = false;
    private GameEventController GEC;
    private bool GEC_flag = false;
    // Start is called before the first frame update
    void Start()
    {
        kiln = GameObject.FindGameObjectWithTag("kiln");
        GEC = GameObject.Find("GameEventController").GetComponent<GameEventController>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(this.transform.rotation.eulerAngles.x>anglethreshold)
        {
            kiln.transform.Rotate(0, 2.0f, 0, Space.Self);
            is_rotating = true;
            if(GEC_flag== false&&GEC != null)
            {
                GEC_flag = true;
                GEC.PhaseChange();
            }
        }
        else
        {
            is_rotating = false;
        }
    }
}
