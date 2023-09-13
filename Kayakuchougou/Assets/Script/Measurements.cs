using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Measurements : MonoBehaviour
{
    float weight=0;
    [SerializeField]
    private GameObject memori;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(memori.transform.eulerAngles);
        Rigidbody rb = memori.AddComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnParticleCollision(GameObject obj)
    {
        weight++;
        Debug.Log(weight);
        memori.transform.localEulerAngles = new Vector3(0.0f,0.0f,weight/5);
        //memori.transform.rotation = Quaternion.Euler(0.0f, 0.0f, -weight);
        //memori.transform.Rotate(new Vector3(0, 0,1),weight);
        Debug.Log(memori.transform.eulerAngles);
    }
}
