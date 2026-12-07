using UnityEngine;
using UnityEngine.SceneManagement;

public class BallMovementTesting : MonoBehaviour
{
    
    public BatMovementTesting score;
    public GameLife gamelife;
    // Vector2 forwardDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float size = 1.0f;
    private Rigidbody2D rb;

    //[SerializeField] private int lives = 4;
    public float minY = -5.5f;
    public float maxVelocity = 15f;

    private AudioSource audioSource;
    public GameObject[] GameOverPanel;
    public AudioClip squeek;

    

    float speed = 5f;
    //int score = 0;
    Vector3 direction;
    bool isPlaying = true;
    Vector2 forwardDirection;

    void Start()
    {
        // TODO: Very very slow 
        gamelife = FindObjectsOfType<GameLife>()[0];

      //direction = Vector3.up;
      float launchAngle = UnityEngine.Random.Range(-20f, 20f); // degrees
      Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * Vector3.up;
      rb.AddForce(initialDirection.normalized, ForceMode2D.Impulse);
      audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (transform.position.y < minY)
        {

            {
                transform.position = Vector3.zero;
                rb.linearVelocity = Vector3.zero;

            }

            if (rb.linearVelocity.magnitude > maxVelocity)
            {
                rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxVelocity);
            }
            

        }
    }



    private void StopBall()
    {
        isPlaying = false;
        rb.linearVelocity = Vector3.zero;
        gamelife.TakeLife();
        Destroy(gameObject);
        // lives = lives - 1;
        // Debug.Log("Lives:"  + lives);
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

          switch (collision.gameObject.name)
            {
                case "Bat":
                    ContactPoint2D contact = collision.GetContact(0);

                    float offset = contact.point.x - collision.transform.position.x;
                    float batWidth = collision.collider.bounds.size.x / 2f;
                    float normalizedOffset = offset / batWidth;
                    float xDir = (collision.gameObject.name == "Bat") ? 1f : -1f;

                    Vector2 newDir = new Vector2(normalizedOffset, xDir).normalized;

                    rb.linearVelocity = newDir * speed;
                    speed += 1f; 
                    break;

                case "Brick(Clone)":
                    //speed += 1f;
                    audioSource.PlayOneShot(squeek);
                    Destroy(collision.gameObject);
                    score.IncreaseScore();
                    break;

                case "Wall_Top":
                    speed += 0.5f;
                    break;

                
                case "Wall_Left":
                    speed += 0.5f;
                    break;
                
                case "Wall_Right":
                    speed += 0.5f;
                    Debug.Log(collision.gameObject);
                    break;
                    
                case "Wall_Bottom":
                    StopBall();
                    break;
            } 
       
    }

    void ChangeDirection()
    {

    }
    

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger ball!");
        //ColliderDistance2D distance = collision.Distance(gameObject.GetComponent<CircleCollider2D>());
        //forwardDirection = Vector2.Reflect(forwardDirection, distance.normal);

        float launchAngle = UnityEngine.Random.Range(-20f, 20f); // degrees
        Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * Vector3.up;
        rb.AddForce(initialDirection * 2f, ForceMode2D.Impulse);
    }


    //    void restart()
    // {
    //     Time.timeScale = 1;
    //     SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    // }
    
}






