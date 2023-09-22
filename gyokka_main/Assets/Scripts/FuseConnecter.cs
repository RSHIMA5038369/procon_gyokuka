using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuseConnecter : MonoBehaviour
{
    LineRenderer LR;
    public GameObject FuseLine;
    FuseSelecter FS;
    // Start is called before the first frame update
    void Start()
    {
        FS = GameObject.Find("fuse_positions").GetComponent<FuseSelecter>();
        LR = this.gameObject.GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        OnConnectedFuse();
    }
    public void OnConnectedFuse()
    {
        List<Vector3> positions=new List<Vector3>();
        int index = 0;
        for (int i = 0; i < FuseLine.transform.childCount + 1; i++, index++)
        {
            if (i == 1)
            {
                positions.Add(this.transform.position);
                index--;
            }
            else
            {
                positions.Add(FuseLine.transform.GetChild(index).position);
            }
        }
        index = 0;
        for(int i=0;i<FS.fuses.Length;i++)
        {
            if(this.gameObject==FS.fuses[i])
            {
                var obj=FS.SS.transform.GetChild(i).GetComponent<PlaceAssistant>().place_obj;
                if(obj!=null)
                {
                    var fuse_obj = obj.transform.Find("line_positions");
                    for (int k = FuseLine.transform.childCount + 1; index < fuse_obj.transform.childCount; k++, index++)
                    {
                        positions.Add(fuse_obj.transform.GetChild(index).position);
                    }
                }
                LR.positionCount = positions.Count;
                Debug.Log("pos_count:" + positions.Count);
                LR.SetPositions(positions.ToArray());
                return;
            }
        }
        LR.positionCount = positions.Count;
        LR.SetPositions(positions.ToArray());

    }
}
