using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class godview2 : MonoBehaviour
{
    public LayerMask mask;
    private Camera cam;
    private float speed = 5.0f;
    float jumpVelocity = 0;
    private CharacterController cc;
    private void Start()
    {
        cam = Camera.main;
        cc = GetComponent<CharacterController>();
    }
    private void forward(Vector3 dir)
    {
        cc.SimpleMove(dir * speed);
        //cc.Move(dir * speed*Time.deltaTime);
        //dir.y = 0;
        //transform.forward = dir;
        //Vector3 movetarget = transform.position + dir * speed * Time.deltaTime;
        //movetarget.y += 1;
        //RaycastHit rh2;
        //if (Physics.Raycast(movetarget, -Vector3.up, out rh2, 1.2f, mask))
        //{
        //    if (transform.position.y - rh2.point.y > 0.8f) { }
        //    else { transform.position = rh2.point; }
        //}

    }
    // Update is called once per frame
    void Update()
    {
        Vector3 vector = Vector3.zero;
        Vector3 foot = transform.position;
        Vector3 jumpDir = Vector3.up;
        foot.y -= 0.1f;
        //if (Physics.Linecast(transform.position, foot, mask) == false)
        //{
        //    Debug.Log(vector + "NO");
        //    vector += Physics.gravity * Time.deltaTime;
        //}


        if (Input.GetMouseButton(0))
        {
            Vector3 mPos = Input.mousePosition;
            Ray ray = cam.ScreenPointToRay(mPos);
            RaycastHit RH;
            if (Physics.Raycast(ray, out RH, 1000.0f, mask))
            {
                Vector3 moveDir = RH.point - transform.position;

                Debug.Log(RH.collider.name);
                float moveAmount = speed * Time.deltaTime;
                if (moveDir.magnitude < moveAmount)
                {
                    transform.position = RH.point;
                }
                else
                {
                    moveDir.Normalize(); //記得要移動的向量NORMALIZED，避免移動過快
                    vector = moveDir * speed * Time.deltaTime; 
                    //forward(moveDir);
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpVelocity = 200.0f * Time.deltaTime;
        }
        else 
        {
            Vector3 foot1 = transform.position;
            Vector3 foot0 = transform.position;
            foot0.y += 0.01f;
            foot1.y -= 0.2f;
            if (jumpVelocity < 0 && Physics.Linecast(foot0, foot1, mask) == true)
            {
                Debug.Log("yes");
                jumpVelocity = 0f;
            }
            jumpVelocity += Physics.gravity.y * Time.deltaTime; // v=v0+at  跳躍的速度也會受到重力影響
        }
        vector.y += jumpVelocity;
        Debug.Log(jumpVelocity);
        cc.Move(vector);
        main.instance().godviewcam.moveCam();
    }
    private void OnDrawGizmos()
    {
        Vector3 foot = transform.position;
        foot.y -= 0.1f;
        Debug.DrawLine(transform.position, foot);
    }
}
