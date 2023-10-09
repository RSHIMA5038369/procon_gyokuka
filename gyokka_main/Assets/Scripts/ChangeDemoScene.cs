using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeDemoScene : MonoBehaviour
{
    public GameObject[] inactives;
    public GameObject[] actives;

    private void OnEnable()
    {
        for(int i=0;i<inactives.Length;i++)
        {
            inactives[i].SetActive(false);
        }
        for (int i = 0; i < actives.Length; i++)
        {
            actives[i].SetActive(true);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
