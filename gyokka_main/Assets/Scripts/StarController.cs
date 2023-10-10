using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarController : MonoBehaviour
{
    // Start is called before the first frame update
    public List<float> change_time = new List<float>();
    public List<Color> color_changes = new List<Color>();
    private TrailRenderer TR;
    private float time=0;
    public int phase=0;
    void Start()
    {
        GetComponent<MeshRenderer>().material.color = color_changes[phase];
        //TR = this.GetComponent<TrailRenderer>();
        //TR.material.color= color_changes[phase];
    }
    private void FixedUpdate()
    {
        time += Time.deltaTime;
        if(change_time[phase]<=time)
        {
            phase++;
            if(phase>=change_time.Count)
            {
                foreach(var c_t in this.GetComponentsInChildren<Transform>())
                {
                    c_t.parent = null;
                }
                Destroy(this.gameObject);
            }
            else
            {
                GetComponent<Renderer>().material.color = color_changes[phase];
                time = 0;
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
