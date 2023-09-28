using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoPenetration : MonoBehaviour
{
    [SerializeField] private Transform _controller;
    private bool _isTouch;
    private Rigidbody _rigidbody;
    private FixedJoint _joint;
    private Vector3 prepos;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _joint = _controller.GetComponent<FixedJoint>();
    }

    private void Update()
    {
        //// ‰ñ“]‚Íí‚É’Ç]
        //transform.rotation = _controller.rotation;

        // G‚ê‚Ä‚¢‚é‚Æ‚«‚ÍƒRƒ“ƒgƒ[ƒ‰[‚ğ’Ç]‚µ‚È‚¢
        if (_isTouch)
        {
            transform.position = prepos;
        }
    }

    private void OnCollisionStay(Collision other)
    {
        prepos = _controller.position;
        _isTouch = true;
        _joint.connectedBody = _rigidbody;   // FixedJoint‚ÉÚ‘±
    }

    private void OnCollisionExit(Collision other)
    {
        _isTouch = false;
        _joint.connectedBody = null;    // FixedJoint‚©‚çØ’f
    }
}
