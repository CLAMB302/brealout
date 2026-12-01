using UnityEngine;
using UnityEngine.SceneManagement;

public class Ball_Spawner : MonoBehaviour
{
    public BallMovementTesting Ball;
    BallMovementTesting[] ballClones;
    
    void Start()
    {
        ballClones = new BallMovementTesting[5];
        SpawnBall();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("level 1");
        } else if (Input.GetKeyDown(KeyCode.Space))
        {
            for (int i = 0; i < ballClones.Length; i++)
            {
                if (ballClones[i] != null)
                    Destroy(ballClones[i].gameObject);
            }
            SpawnBall();
        } 
    }

    void SpawnBall()
    {
        for (int i = 0; i < ballClones.Length; i++)
        {
            if (ballClones[i] == null)
            {
                ballClones[i] = Instantiate(Ball);
                ballClones[i].transform.position = transform.position;
                ballClones[i].gameObject.SetActive(true);
                return;
            }
        }
        Debug.Log("Array is full! No more balls.");
    }
}