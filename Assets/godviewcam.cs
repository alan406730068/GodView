using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class godviewcam : MonoBehaviour
{
    public Transform followTarget;
    public float followDistance;
    private float scrollsped = 3;
    Vector3 followVectoe;
    private void Start()
    {
        followVectoe = transform.position - followTarget.position;
        followDistance = followVectoe.magnitude; // 可以調鏡頭的遠近
        followVectoe.Normalize();
    }

    // Update is called once per frame

    //void LateUpdate()
    //{
    //    transform.position = followTarget.position + followVectoe * followDistance;
    //}
    public void moveCam() 
    {
        Vector2 scroll = UnityEngine.Input.mouseScrollDelta;
        followDistance += scroll.y * scrollsped;
        if(followDistance < 5)
            followDistance = 5;
        else if(followDistance > 30)
            followDistance = 30;
        transform.position = followTarget.position + followVectoe * followDistance;
    }
}
