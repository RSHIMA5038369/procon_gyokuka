using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetOff_Demo : MonoBehaviour
{
    private DayController DC;
    public float delay_time=3;
    public GameObject fire_sphere;
    // Start is called before the first frame update
    void Start()
    {
        DC = GameObject.Find("Directional Light").GetComponent<DayController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            DC.ChangeNight();
            StartCoroutine(SetOff_Willow());
        }
        
    }
    IEnumerator SetOff_Willow()
    {
        for(int i = 0; i < 100; i++)
        {
            var obj = Instantiate(fire_sphere, this.gameObject.transform.position, Quaternion.identity);
            var rb = obj.GetComponent<Rigidbody>();
            Vector3 force = new Vector3(0, 85, 0);
            rb.isKinematic = false;
            rb.AddForce(force, ForceMode.Impulse);
            obj.GetComponent<display>().Burn();
            yield return new WaitForSeconds(delay_time);
        }
        
    }
}
