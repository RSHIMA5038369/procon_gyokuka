using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabWithController : MonoBehaviour
{
    [SerializeField]
    GameObject rightController;
    [SerializeField]
    GameObject leftController;
    [SerializeField]
    LineRenderer rightrayObject;
    [SerializeField]
    LineRenderer leftrayObject;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rightrayObject.SetVertexCount(2); //頂点数を2個に設定（始点と終点）
        rightrayObject.SetPosition(0, rightController.transform.position);
        rightrayObject.SetPosition(1, rightController.transform.position + rightController.transform.forward * 100.0f);

        rightrayObject.SetWidth(0.01f, 0.01f); //線の太さを0.01mに設定

        leftrayObject.SetVertexCount(2); //頂点数を2個に設定（始点と終点）
        leftrayObject.SetPosition(0, leftController.transform.position);
        leftrayObject.SetPosition(1, leftController.transform.position + leftController.transform.forward * 100.0f);

        leftrayObject.SetWidth(0.01f, 0.01f); //線の太さを0.01mに設定
        //物体をつかむ処理
        if (OVRInput.GetDown(OVRInput.RawButton.A))
        {
            RaycastHit[] hits;
            hits = Physics.SphereCastAll(rightController.transform.position, 0.01f, Vector3.forward);
            foreach (var hit in hits)
            {
                if (hit.collider.tag == "Grasp")
                {
                    hit.collider.transform.parent = rightController.transform;
                    break;
                }
            }
        }
        //物体を離す処理
        if (OVRInput.GetUp(OVRInput.RawButton.A))
        {
            for (int i = 0; i < rightController.transform.childCount; i++)
            {
                var child = rightController.transform.GetChild(i);
                if (child.tag == "Grasp")
                {
                    child.parent = null;
                }
            }
        }
        if (OVRInput.GetDown(OVRInput.RawButton.X))
        {
            RaycastHit[] hits;
            hits = Physics.SphereCastAll(leftController.transform.position, 0.01f, Vector3.forward);
            foreach (var hit in hits)
            {
                if (hit.collider.tag == "Grasp")
                {
                    hit.collider.transform.parent = leftController.transform;
                    break;
                }
            }
        }
        //物体を離す処理
        if (OVRInput.GetUp(OVRInput.RawButton.X))
        {
            for (int i = 0; i < leftController.transform.childCount; i++)
            {
                var child = leftController.transform.GetChild(i);
                if (child.tag == "Grasp")
                {
                    child.parent = null;
                }
            }
        }
    }

}
