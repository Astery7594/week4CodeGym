using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float s; //speed
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 r = transform.eulerAngles; // set eulerAngle 
        r.z -= s* Time.deltaTime; // adding curent angle with speed to make it rotate
        transform.eulerAngles = r; //make object move
    }
}
