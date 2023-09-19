using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventController : MonoBehaviour
{
    public int phase = 0;
    public List<List<GameObject>> phaselist=new List<List<GameObject>>();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PhaseChange()
    {
        phase++;
    }
}
