using UnityEngine;
using UnityEngine.InputSystem;

public class moveTank : MonoBehaviour
{
    public float s;//speed
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 p = transform.position;//curent location
        Vector2 c = Camera.main.WorldToScreenPoint(p);//change location to screen point so can compare to screen.width

        if (Keyboard.current.rightArrowKey.isPressed == true && c.x<Screen.width) //when rightArrowKey isPressed,and also didn't hit the screen right edge
        {
            p.x += s * Time.deltaTime; //move the tank to right
            transform.position = p;
        }
        else if(Keyboard.current.leftArrowKey.isPressed==true && c.x>0) //leftArrowKey isPressed, && didn't hit left screen edge
        {
            p.x -= s * Time.deltaTime; //move the tank to left
            transform.position = p;
        }
    }
}
