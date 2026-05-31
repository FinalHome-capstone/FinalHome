using UnityEngine;
using TerrainGeneration;


public class Player : MonoBehaviour
{

    const int SIZE_X = 32;
    const int SIZE_Y = 32;

    float pos_x = 0.0f;
    float pos_y = 0.0f;

    public TerrainGeneration.TerrainGenerator terrainGenerator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void checkTerrainCollisions()
    {
        int tileWidth = 32;
        int tileHeight = 32;

        int player_left = Mathf.FloorToInt(0 + pos_x) / tileWidth;
        int player_right = Mathf.FloorToInt(SIZE_X +  pos_x) / tileWidth;

        int player_up = Mathf.FloorToInt(SIZE_Y + pos_y) / tileHeight;
        int player_down = Mathf.FloorToInt(pos_y) / tileHeight;

        for(int y = 0; y <= player_up; y++)
        {
            for(int x = 0; x < player_right; x++)
            {
                if(terrainGenerator.IsTileNull(x,y) == false)
                {
                    //Handle collisions
                }
                {

                }
            }
        }        

    }


}
