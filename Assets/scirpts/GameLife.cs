using UnityEngine;

public class GameLife : MonoBehaviour
{
    public GameObject[] livesImage;

    public int lives = 4;

    public void TakeLife()
    {
        lives -= 1;

        if (lives <= 0)
        {
            GameOver();
            
        }

        livesImage[lives].SetActive(false);

    }



    void GameOver()
    {
        Debug.Log("Game Over");
        

    }
    
}
