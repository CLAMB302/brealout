using UnityEngine;

public class BatMovementTesting : MonoBehaviour
{
    
    float speed = 5f;
    
    
    
    
    void Start()
    {


    }    





    void Update()
    {
        if ((Input.GetKey(KeyCode.RightArrow) && gameObject.name == "Bat"))
        {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;
            } 
            
            else if ((Input.GetKey(KeyCode.LeftArrow) && gameObject.name == "Bat")) 
            
            {
                transform.localPosition += Vector3.left * speed * Time.deltaTime;
            }
    }



















}