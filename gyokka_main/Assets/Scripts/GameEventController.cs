using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventController : MonoBehaviour
{
    public int phase = 0;
    public GameObject[] objects; //フェーズにかかわるオブジェクト
    public int[] object_phase; //フェーズによりコライダーをなくすオブジェクトを配列からフェーズ順にそれまでの番号で選ぶ 0番目は0
    // Start is called before the first frame update
    void Start()
    {
        for(int i=object_phase[1];i<object_phase.Length;i++)
        {
            foreach(var col in objects[i].GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PhaseChange()
    {
        for (int i = object_phase[phase];i<object_phase[phase+1] ; i++)
        {
            foreach (var col in objects[i].GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }
        }
        phase++;
        for (int i = object_phase[phase]; i < object_phase[phase + 1]; i++)
        {
            foreach (var col in objects[i].GetComponentsInChildren<Collider>())
            {
                col.enabled = true;
            }
        }
    }
}
