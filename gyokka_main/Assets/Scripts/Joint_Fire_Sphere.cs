using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

public class Joint_Fire_Sphere : MonoBehaviour
{
    public GameObject[] fire_spheres;
    public float joint_threshold=0.3f;
    private Vector3 diff;
    public int step=0;
    public int stepmax = 250;

    // Update is called once per frame
    private void FixedUpdate()
    {
        diff = fire_spheres[0].transform.root.position - fire_spheres[1].transform.root.position;
        if(Vector3.Dot(diff,diff)<joint_threshold)
        {
            for(int i=0;i<2;i++)
            {
                foreach(var rb in fire_spheres[i].GetComponentsInChildren<Rigidbody>())
                {
                    Destroy(rb);
                }
            }
            fire_spheres[0].transform.LookAt(fire_spheres[1].transform);
            fire_spheres[1].transform.LookAt(fire_spheres[0].transform);
            fire_spheres[0].transform.root.position = Vector3.Lerp(fire_spheres[0].transform.root.position,fire_spheres[1].transform.root.position,(float)step/stepmax);
            if(stepmax<=step)
            {

                fire_spheres[0].transform.SetParent(fire_spheres[1].transform);
                this.enabled = false;
                DirectoryInfo dir = new DirectoryInfo(Application.dataPath + "/Prefabs/FireSpheres");
                FileInfo[] info = dir.GetFiles(fire_spheres[0].name+"*.prefab");
                string name = fire_spheres[0].name + info.Length;
                //PrefabUtility.SaveAsPrefabAsset(fire_spheres[0].transform.root.gameObject, "Assets/Prefabs/FireSpheres/"+name+".prefab"); 

            }
            step++;

        }
    }

}
