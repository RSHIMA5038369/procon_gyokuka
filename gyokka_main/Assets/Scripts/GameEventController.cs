using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventController : MonoBehaviour
{
    public int phase = 0;
    private int pre_phase = 0;
    public GameObject[] objects; //フェーズにかかわるオブジェクト
    public int[] object_phase; //フェーズによりコライダーをなくすオブジェクトを配列からフェーズ順にそれまでの番号で選ぶ 0番目は0
    public bool[] invisible_objects;
    // Start is called before the first frame update
    void Start()
    {
        for(int i=object_phase[1];i<object_phase.Length;i++)
        {
            if (invisible_objects[i])
            {
                objects[i].SetActive(false);
            }
            foreach (var col in objects[i].GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(pre_phase!=phase)
        {
            for (int i = object_phase[pre_phase]; i < object_phase[pre_phase + 1]; i++)
            {
                if (invisible_objects[i])
                {
                    objects[i].SetActive(false);
                }
                else
                {
                    foreach (var col in objects[i].GetComponentsInChildren<Collider>())
                    {
                        col.enabled = false;
                    }
                }
                
            }
            for (int i = object_phase[phase]; i < object_phase[phase + 1]; i++)
            {
                if (invisible_objects[i])
                {
                    objects[i].SetActive(true);
                }
                else
                {
                    foreach (var col in objects[i].GetComponentsInChildren<Collider>())
                    {
                        col.enabled = true;
                    }
                }
                
            }
            pre_phase =phase;
        }
        
    }
    public void PhaseChange()
    {
        phase++;
    }
}
