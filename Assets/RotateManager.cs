using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateManager : MonoBehaviour
{
    public RotateObject ob;

    // Start is called before the first frame update
    void Start()
    {
        ob.SetIsRotating(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
