using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InjectionStar : MonoBehaviour
{
    public GameObject ageyaku;
    public float combution_heat;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StarMine()
    {
        var f=ageyaku.GetComponent<Rigidbody>().mass*combution_heat;
    }

    public Vector3 gravity()
    {
        Vector3 g=Vector3.zero;
        return g;
    }
    public Vector3 FloatingPower()
    {
        Vector3 fp = Vector3.zero;
        return fp;
    }
    public Vector3 WindPower()
    {
        Vector3 wp= Vector3.zero;
        return wp;
    }
    public Vector3 MagnusPower()
    {
        Vector3 mp = Vector3.zero;
        float cl = 1.6f;
        float density=0;
        float diameter=0;
        Vector3 ur=Vector3.zero;
        var fl = -cl * density * Mathf.PI * Mathf.Pow(diameter, 3) / 16 * ur;
        return mp;
    }

}
