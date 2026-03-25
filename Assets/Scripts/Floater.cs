using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Floater : MonoBehaviour
{
    public Rigidbody rb;
    public float depthBeforeSubmerged = 1f;
    public float displacementAmount = 3f;
    public float pos = 3f;
    int num;
    private void Start()
    {
        num = Random.Range(0, 2);
        rb = GetComponent<Rigidbody>();
    }
    private void FixedUpdate()
    {
       if(transform.position.y < pos)
         {
            float displacementMultiplier = Mathf.Clamp01(-transform.position.y / depthBeforeSubmerged) * displacementAmount ;
            rb.AddForce(new Vector3(0f,Mathf.Abs(Physics.gravity.y)* displacementMultiplier,0f) ,ForceMode.Acceleration);
         } 
    }

    private void OnMouseDown()
    {
        if(num == 0)
        Destroy(this);
    }

    private void OnMouseDrag()
    {
        if (num == 1)
            transform.position = Vector3.Lerp(transform.position, Camera.main.ScreenToWorldPoint(Input.mousePosition), Time.deltaTime * 10f);

    }
}
