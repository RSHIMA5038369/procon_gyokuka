using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class DebugDisplay : MonoBehaviour
{

    public GameObject originstar;
    public float explosion_power = 3;
    public int star_num = 10;
    public float explosion_time = 1;
    public List<GameObject> gb = new List<GameObject>();
    public float time = 0;
    float Cd = 0.47f;
    float Cl = 1.6f;
    float density_air = 1.293f;
    float density_sphere = 10;
    float S;
    float k1;
    float k2;
    Vector3 velocity = Vector3.zero;
    Vector3 wind_velocity = Vector3.zero;
    Vector3 omega = Vector3.zero;
    public bool from_file = false;


    [System.Serializable]
    public class FireSphere
    {
        public Vector3[] localPos;
        public string[] starfile;
        //public string[] parent_obj;
    }
    FireSphere f = new FireSphere();
    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(0, 85, 0), ForceMode.Impulse);
        Burn();
        f = LoadSphereData("fire_sphere5");
        S = Mathf.PI * (Mathf.Pow(this.transform.lossyScale.x / 2, 2));
        k1 = (3 * density_air * Cd) / (4 * density_sphere * this.transform.lossyScale.x);
        k2 = (3 * density_air * Cl) / (8 * density_sphere);
    }

    public void Burn()
    {
        //StartCoroutine(OrbitCalc());
        Invoke("calc_explosion", explosion_time);
    }

    void calc_explosion()
    {
        if (from_file)
        {
            Debug.Log("calc_pos");
            Transform transform = this.GetComponent<Transform>();
            for (int i = 0; i < f.localPos.Length; i++)
            {
                gb.Add(Instantiate(originstar, f.localPos[i] + transform.position, Quaternion.identity));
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
        else
        {
            Transform transform = this.GetComponent<Transform>();
            for (int i = 0; i < star_num; i++)
            {
                gb.Add(Instantiate(originstar, Random.insideUnitSphere + transform.position, Quaternion.Euler(Random.Range(-180f, 180f), Random.Range(-180f, 180f), Random.Range(-180f, 180f))));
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

    }

    IEnumerator OrbitCalc()
    {
        Vector3 new_velocity = Vector3.zero;
        while (true)
        {
            float lx1, lx2, lx3, lx4;
            float ly1, ly2, ly3, ly4;
            float lz1, lz2, lz3, lz4;
            lx1 = answer_x(Time.deltaTime, velocity);
            lx2 = answer_x(Time.deltaTime + Time.deltaTime / 2, velocity + Vector3.one * lx1 / 2);
            lx3 = answer_x(Time.deltaTime + Time.deltaTime / 2, velocity + Vector3.one * lx2 / 2);
            lx4 = answer_x(Time.deltaTime + Time.deltaTime, velocity + Vector3.one * lx3);
            ly1 = answer_y(Time.deltaTime, velocity);
            ly2 = answer_y(Time.deltaTime + Time.deltaTime / 2, velocity + Vector3.one * ly1 / 2);
            ly3 = answer_y(Time.deltaTime + Time.deltaTime / 2, velocity + Vector3.one * ly2 / 2);
            ly4 = answer_y(Time.deltaTime + Time.deltaTime, velocity + Vector3.one * ly3);
            lz1 = answer_z(Time.deltaTime, velocity);
            lz2 = answer_z(Time.deltaTime + Time.deltaTime / 2, velocity + Vector3.one * lz1 / 2);
            lz3 = answer_z(Time.deltaTime + Time.deltaTime / 2, velocity + Vector3.one * lz2 / 2);
            lz4 = answer_z(Time.deltaTime + Time.deltaTime, velocity + Vector3.one * lz3);
            new_velocity.x = velocity.x + (Time.deltaTime * lx1 + 2 * Time.deltaTime * lx2 + 2 * Time.deltaTime * lx3 + Time.deltaTime * lx4) / 6;
            new_velocity.z = velocity.y + (Time.deltaTime * ly1 + 2 * Time.deltaTime * ly2 + 2 * Time.deltaTime * ly3 + Time.deltaTime * ly4) / 6;
            new_velocity.y = velocity.z + (Time.deltaTime * lz1 + 2 * Time.deltaTime * lz2 + 2 * Time.deltaTime * lz3 + Time.deltaTime * lz4) / 6;
            velocity = new_velocity;
            this.transform.position = velocity * Time.deltaTime;
            yield return null;
        }

    }

    private float answer_x(float time, Vector3 velocity)
    {
        float answer = 0;
        answer = -k1 * Mathf.Sqrt(Vector3.Dot(velocity - wind_velocity, velocity - wind_velocity)) * (velocity.x - wind_velocity.x) - k2 * ((velocity.y - wind_velocity.y) * omega.z - (velocity.z - wind_velocity.z) * omega.y);
        return answer;
    }
    private float answer_y(float time, Vector3 velocity)
    {
        float answer = 0;
        answer = -k1 * Mathf.Sqrt(Vector3.Dot(velocity - wind_velocity, velocity - wind_velocity)) * (velocity.y - wind_velocity.y) - k2 * ((velocity.z - wind_velocity.z) * omega.x - (velocity.x - wind_velocity.x) * omega.z);
        return answer;
    }
    private float answer_z(float time, Vector3 velocity)
    {
        float answer = 0;
        answer = -k1 * Mathf.Sqrt(Vector3.Dot(velocity - wind_velocity, velocity - wind_velocity)) * (velocity.z - wind_velocity.z) - k2 * ((velocity.x - wind_velocity.x) * omega.y - (velocity.y - wind_velocity.y) * omega.x);
        return answer;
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
    public FireSphere LoadSphereData(string name)
    {
        string datastr = "";
        StreamReader reader;
        reader = new StreamReader(Application.dataPath + "/FireSpheres/" + name + ".json");
        datastr = reader.ReadToEnd();
        reader.Close();
        Debug.Log("Loaded");
        return JsonUtility.FromJson<FireSphere>(datastr);
    }
}
