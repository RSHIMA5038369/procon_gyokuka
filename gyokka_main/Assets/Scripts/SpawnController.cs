using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnController : MonoBehaviour
{
    public GameObject spawnobj;
    private float time=0;
    private float maxtime = 0.3f;

    private void FixedUpdate()
    {
        
        if(IsInclination()&&time==0)
        {
            Instantiate(spawnobj, this.transform.position, Quaternion.identity);
            time += Time.deltaTime;
        }
        else if (IsInclination())
        {
            time += Time.deltaTime;
            if (time > maxtime)
                time = 0;
        }
        else
        {
            time = 0;
        }

        
    }
    public GameObject GenerateObject(Vector3 centerpos)
    {
        return Instantiate(spawnobj, centerpos, Quaternion.identity);
    }

    public bool IsInclination()
    {
        var angle = Vector3.Dot(this.transform.forward, -Vector3.up);
        if(angle>0)
        {
            return true;
        }
        return false;
    }
}
