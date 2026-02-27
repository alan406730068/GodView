using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gidview : MonoBehaviour
{
    public LayerMask mask;
    private Camera cam;
    private float speed = 5.0f;
    private void Start()
    {
        cam = Camera.main;
    }
    private void forward(Vector3 dir) 
    {
        dir.y = 0;
        transform.forward = dir;
        Vector3 movetarget = transform.position + dir * speed * Time.deltaTime;
        movetarget.y += 1;
        RaycastHit rh2;
        if(Physics.Raycast(movetarget, -Vector3.up,out rh2, 1.2f, mask)) 
        {
            if (transform.position.y - rh2.point.y > 0.8f) { }
            else { transform.position = rh2.point; }
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Vector3 mPos = Input.mousePosition;
            Ray ray = cam.ScreenPointToRay(mPos);
            RaycastHit RH;
            if (Physics.Raycast(ray, out RH,1000.0f, mask))
            {
                Vector3 moveDir = RH.point - transform.position;

                Debug.Log(RH.collider.name);
                float moveAmount = speed * Time.deltaTime;
                if (moveDir.magnitude < moveAmount) 
                {
                    transform.position =RH.point;
                }
                else 
                {
                    moveDir.Normalize(); //記得要移動的向量NORMALIZED，避免移動過快
                    forward(moveDir);
                }
            }
        }
        main.instance().godviewcam.moveCam();
    }
}
