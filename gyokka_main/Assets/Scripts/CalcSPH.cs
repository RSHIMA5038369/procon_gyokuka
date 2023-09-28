using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalcSPH : MonoBehaviour
{
    float h = 0.5f; //âeãøîºåa
    public float particleMass = 0.0002f; //ó±éqÇÃéøó 
    public float densityCoef; //ñßìxåvéZÇ≈égÇ§ÉÑÉc
    public Collider[] particles;
    float pressureStiffness = 200f; //à≥óÕåWêî
    float restDensity = 1000f; //ê√é~ñßìx
    public float p_Coef;
    public float pressure = 0;
    public float density = 0;
    public float viscosityCoef = 0.1f;
    public Vector3 prev_pos;
    public Vector3 prev_a=Vector3.zero;
    public Vector3 normal;
    public float ks=1; //ÇŒÇÀåWêî
    public float kd = 1;//É_ÉìÉpåWêî
    public Vector3 g = new Vector3(0,0,0);
    public LayerMask layerMask = ~0;
    //public Vector3 g = new Vector3(0,-9.8f,0);

    // Start is called before the first frame update
    void Start()
    {
        densityCoef= particleMass * 315f / (64f * Mathf.PI * Mathf.Pow(h, 9));
        p_Coef = particleMass * 45f / (Mathf.PI * Mathf.Pow(h, 6));
        prev_pos = this.gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        particles=Physics.OverlapSphere(this.gameObject.transform.position, h, layerMask);
        CalcDensity();
        CalcPressure();
    }

    private void LateUpdate()
    {
        //Debug.Log("pressure"+PressureExpr());
        //Debug.Log("viscosity"+viscosityExpr());
        //Debug.Log("disturbance"+CalcDisturbance());
        var a = PressureExpr() + viscosityExpr() + CalcDisturbance() + g;

        
        Vector3 v = (this.gameObject.transform.position-prev_pos) + 0.5f * (prev_a + a) * Time.deltaTime;
        Vector3 pos = this.gameObject.transform.position + v * Time.deltaTime + 0.5f * a * Time.deltaTime * Time.deltaTime;
        prev_pos = this.gameObject.transform.position;
        prev_a = a;
        this.gameObject.transform.position = pos;
        
    }

    public void CalcDensity()
    {
        float h2 = h * h; //éñëOÇ…hÇÃìÒèÊÇåvéZÇµÇƒÇ®Ç≠
        float sum = 0; //ë´ÇµçáÇÌÇπÇÈïœêî
        Transform nowParticle = this.gameObject.transform;
        for (int i = 0; i < particles.Length; i++) //ëºÇÃó±éqëSÇƒÇ…Ç¬Ç¢Çƒ
        {
            if (particles[i].gameObject.tag != "gun_powder" || particles[i]==this.gameObject.GetComponent<Collider>())
                continue;
            Transform nearParticle = particles[i].transform;
            
            var diff = nearParticle.position - nowParticle.position; //ó±éqãóó£
            float r2 = Vector3.Dot(diff, diff); //ó±éqãóó£ÇÃÇQèÊ
            Debug.Log("diff:" + diff);
            float c = h2 - r2;
            if (c < 0)
                continue;
            sum += Mathf.Pow(c, 3); //(h2-r2)ÇÃÇRèÊ
        }

        density = sum * densityCoef; //ñßìxÇ™ãÅÇ‹Ç¡ÇΩ
    }
	
    

    //ó±éqÇÃà≥óÕåvéZ
    private void CalcPressure()
    {
        pressure = pressureStiffness * (density - restDensity);

        
    }
    private Vector3 PressureExpr()
    {
        Vector3 sum=Vector3.zero; //ë´ÇµçáÇÌÇπÇÈïœêî
        Transform nowParticle = this.gameObject.transform;
        for (int i = 0; i < particles.Length; i++) //ëºÇÃó±éqëSÇƒÇ…Ç¬Ç¢Çƒ
        {
            if (particles[i].gameObject.tag != "gun_powder"|| particles[i] == this.gameObject.GetComponent<Collider>())
                continue;
            Transform nearParticle = particles[i].transform;

            float difp=particles[i].gameObject.GetComponent<CalcSPH>().pressure-pressure;

            var diff = nearParticle.position - nowParticle.position; //ó±éqãóó£
            float r2 = Vector3.Dot(diff, diff); //ó±éqãóó£ÇÃÇQèÊ
            float c = h - Mathf.Sqrt(r2);
            sum += nearParticle.gameObject.GetComponent<CalcSPH>().particleMass*difp / (2* nearParticle.gameObject.GetComponent<CalcSPH>().density)*Mathf.Pow(c, 2)*diff/Mathf.Sqrt(r2); //(h2-r2)ÇÃÇRèÊ
        }
        //Debug.Log(sum);
        var d = (-1f/density)*sum * p_Coef;
        if(float.IsNaN(d.x))
            d=Vector3.zero;
        return d;
    }

    private Vector3 viscosityExpr()
    {
        Vector3 viscosity = Vector3.zero;
        Vector3 sum = Vector3.zero;
        Transform nowParticle = this.gameObject.transform;
        for (int i = 0; i < particles.Length; i++) //ëºÇÃó±éqëSÇƒÇ…Ç¬Ç¢Çƒ
        {
            if (particles[i].gameObject.tag != "gun_powder" || particles[i] == this.gameObject.GetComponent<Collider>())
                continue;
            Transform nearParticle = particles[i].transform;
            Vector3 velocity = (nowParticle.position - prev_pos) / Time.deltaTime;
            Vector3 difv = nearParticle.position-nearParticle.GetComponent<CalcSPH>().prev_pos- velocity ;

            Vector3 diff = nearParticle.position - nowParticle.position; //ó±éqãóó£
            float r2 = Vector3.Dot(diff, diff); //ó±éqãóó£ÇÃÇQèÊ
            float c = h - Mathf.Sqrt(r2);
            sum += nearParticle.gameObject.GetComponent<CalcSPH>().particleMass * difv / (nearParticle.gameObject.GetComponent<CalcSPH>().density) * c; //(h2-r2)ÇÃÇRèÊ
        }
        viscosity = viscosityCoef * sum * p_Coef;
        if (float.IsNaN(viscosity.x))
            viscosity = Vector3.zero;
        return viscosity;
    }

    private Vector3 CalcDisturbance()
    {
        Vector3 disturbance = Vector3.zero;
        //disturbance = normal*(ks * h + kd * (Vector3.Dot((this.gameObject.transform.position - prev_pos) / Time.deltaTime,normal)));
        return disturbance;
    }

    //private void OnTriggerStay(Collider other)
    //{
    //    Debug.Log("a");
    //    if (other.gameObject.tag == "gun_powder")
    //        particles.Add(other.gameObject);
    //}
    //private void OnCollisionStay(Collision collision)
    //{
    //    Debug.Log("b");
    //    if (collision.gameObject.tag != "gun_powder")
    //        normal=collision.contacts[0].normal;
    //}
    //private void OnCollisionExit(Collision collision)
    //{
    //    normal = Vector3.zero;
    //}
}
