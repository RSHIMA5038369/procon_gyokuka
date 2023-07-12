using System.Collections.Generic;

using Manus.Haptics;
using Manus.Utility;
using Manus.Skeletons;

using UnityEngine;

public class GrabController : MonoBehaviour
{
    [SerializeField]
    GameObject rightHand;
    [SerializeField]
    Skeleton leftHand;
    // Start is called before the first frame update
    void Start()
    {
        foreach (var t_Chain in leftHand.skeletonData.chains)
            Debug.Log(leftHand.skeletonData.GetNodeWithId(t_Chain.nodeIds[0]).name);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
