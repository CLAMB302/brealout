using UnityEngine;

public class BatMovementTesting : MonoBehaviour
{
    
    float speed = 5f;
    private Rigidbody2D rb;
    
    
    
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

    void OnTriggerStay2D(Collider2D collision){

        ColliderDistance2D distance = collision.Distance(gameObject.GetComponent<BoxCollider2D>());
        Vector2 pos = rb.position;
        pos.x -= (distance.normal.x * distance.distance);

        rb.position = (pos);
    }



















}