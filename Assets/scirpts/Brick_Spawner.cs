using UnityEngine;

public class Brick_Spawner : MonoBehaviour
{
    float width = 10;
    float height = 4;
    public GameObject brickPrefab;
    //GameObject brickSpawner;

    void Start(){
        CreateBricks();
    }

    void update(){





    }



    void CreateBricks(){

        for(int x = 0; x < width; x++)
        {
            float posX = gameObject.transform.position.x + x + 2;

            for(int y = 0; y < height; y++)
            {
                float posY = gameObject.transform.position.y + y + 2;

                Debug.Log(posX + "  " + posY);

                 GameObject g0 = Instantiate(brickPrefab);
                 g0.transform.position = new Vector3(posX, posY);
                 g0.SetActive(true);

            }


        }




    }











}
