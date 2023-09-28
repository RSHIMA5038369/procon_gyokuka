using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class display : MonoBehaviour
{
    
    public GameObject originstar;
    public float explosion_power = 3;
    public int star_num = 10;
    public float explosion_time=1;
    public List<GameObject> gb = new List<GameObject>();
    public float time = 0;
    // Start is called before the first frame update
    void Start()
    {
        

    }

    public void Burn()
    {
        Invoke("calc_explosion", explosion_time);
    }

    void calc_explosion()
    {
        Transform transform = this.GetComponent<Transform>();
        for (int i = 0; i < star_num; i++)
        {
            gb.Add(Instantiate(originstar, Random.insideUnitSphere + transform.position, Quaternion.identity));
        }
        for (int i = 0; i < gb.Count; i++)
        {
            Vector3 force = gb[i].GetComponent<Transform>().position - transform.position;
            force = explosion_power * force;
            Rigidbody rb = gb[i].GetComponent<Rigidbody>();
            rb.AddForce(force, ForceMode.Impulse);
        }
        gb.Clear();
        Destroy(this.gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        //time += Time.deltaTime;
        //if(time>3)
        //{
            
        //    time = 0;
        //}
        
    }
}
