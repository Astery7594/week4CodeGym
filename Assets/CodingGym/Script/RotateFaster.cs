using UnityEngine;

public class RotateFaster : MonoBehaviour
{
    public Rotate s; //use script Rotate 's public variable s (speed)
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 r = transform.eulerAngles; // set eulerAngle 
        r.z -= s.s*12 * Time.deltaTime; // adding curent angle with 12 times faster than h 's speed to make it rotate
        transform.eulerAngles = r; //make object move
    }
}
