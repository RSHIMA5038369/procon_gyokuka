using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OtamaController : MonoBehaviour
{
    private float inclination_threshold = 0.3f;
    public GameObject carryobj;
    public GameObject kilnparent;
    private bool inside_kiln = false;
    public LeverController LC;
    private GameEventController GEC;
    private bool GEC_flag = false;
    public ParticleSystem PS;
    private float time_max = 1f;
    public bool is_coroutine = false;
    public float density=1.6f; //g/cm^3
    public bool require_dry = false;
    public bool skip_dry = false;

    private void Awake()
    {
        PS.Stop();
    }
    // Start is called before the first frame update
    void Start()
    {
        //carryobj = GameObject.Find("carryobj");
        GameObject.Find("GameEventController")?.TryGetComponent<GameEventController>(out GEC);
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Dot(this.transform.up, Vector3.down) > inclination_threshold)
        {
            if (carryobj.activeSelf == false)
                return;
            is_coroutine = true;
            StartCoroutine(particle_controller());
            if (inside_kiln == true&&carryobj.activeSelf==true&&LC.is_rotating==true)
            {
                if (require_dry == true)
                {
                    carryobj.SetActive(false);
                    return;
                }
                    
                //if(GEC_flag==false&&GEC!=null)
                //{
                //    GEC_flag = true;
                //    GEC.PhaseChange();
                //}
                for (int i = 0; i < kilnparent.transform.childCount; i++)
                {
                    kilnparent.transform.GetChild(i).transform.localScale += 0.01f * Vector3.one;
                }
                if(skip_dry==false)
                    require_dry = true;
                
            }
            
            
            
            
        }
    }

    private void ResetRequireGram(float pre_scale)
    {
        CalcRequireGram(pre_scale, pre_scale + 0.01f);
    }

    float CalcRequireGram(float r1,float r2) //r1,r1(cm) ”¼Œa
    {
        return (3.0f / 4) * Mathf.PI * (Mathf.Pow(r1, 3) - Mathf.Pow(r2, 3))*density;
    }

    float CalcStarScale(float pre)
    {
        return (CalcRequireGram(pre,pre+0.01f) / density) * (4.0f / 3) * Mathf.PI + Mathf.Pow(pre, 3);
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("hit:" + other.gameObject.name);
        if(other.gameObject.tag=="liquid_powder")
        {
            Debug.Log("trigger");
            carryobj.SetActive(true);
        }
        if (other.gameObject.tag == "kiln")
            inside_kiln=true;
        

    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "kiln")
            inside_kiln = false;
    }

    //void OnParticleCollision(GameObject obj)
    //{
    //    Debug.Log("par:" + obj.name);
    //}

    IEnumerator particle_controller()
    {
        
        PS.Play();
        yield return new WaitForSeconds(time_max);
        //while (time<time_max)
        //{
        //    time += Time.deltaTime;
        //    yield return null;
        //}
        //carryobj.SetActive(false);
        PS.Stop();
        is_coroutine = false;
        //yield return null;
    }
}
