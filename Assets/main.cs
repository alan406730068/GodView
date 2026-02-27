using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class main : MonoBehaviour
{
    private static main Instance = null;
    public static main instance() { return Instance; } 
    public godviewcam godviewcam; //被主程式呼叫的城式(property)
    private void Awake()
    {
        Instance = this;
    }
}
