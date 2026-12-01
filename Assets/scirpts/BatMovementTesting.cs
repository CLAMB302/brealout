using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class BatMovementTesting : MonoBehaviour
{
    
    float speed = 5f;
    private Rigidbody2D rb;
    
    bool canGoRight = true;
    bool canGoLeft = true; 

    
    public TextMeshProUGUI scoreText;

     int score = 0;
    
    
    
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }    





    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow) && gameObject.name == "Bat" && canGoRight)
        {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;
            } 
            
            else if (Input.GetKey(KeyCode.LeftArrow) && gameObject.name == "Bat" && canGoLeft) 
            
            {
                transform.localPosition += Vector3.left * speed * Time.deltaTime;
            }
    }

    /*void OnTriggerStay2D(Collider2D collision)
    {

        ColliderDistance2D distance = collision.Distance(gameObject.GetComponent<BoxCollider2D>());
        Vector2 pos = rb.position;
        pos.x -= (distance.normal.x * distance.distance);

        rb.position = (pos);


    }*/

    public void IncreaseScore() {
        // Increase the score + display the new score on the TextMeshPro
        score += 10;
        scoreText.text = score.ToString("00000");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        switch (collision.gameObject.name) {
            case "Wall_Left":
                canGoLeft = false;
                break;
            case "Wall_Right":
                canGoRight = false;
                break;
        }
    }

    
    void OnTriggerExit2D(Collider2D collision)
    {
        switch (collision.gameObject.name) {
            case "Wall_Left":
                canGoLeft = true;
                break;
            case "Wall_Right":
                canGoRight = true;
                break;
        }
    }



















}