using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class quantity : MonoBehaviour
{
    Vector3 latestPos;
    Vector3 speed;

    [SerializeField]
    private TextMeshProUGUI quantityText;
    private GameObject Object;

    

    int g = 100;

    void Start() {
        quantityText.SetText("{0}",g);
    }

    void Update() {
        
    }

}
