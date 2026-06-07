using UnityEngine;
using NoiseAdditions;
using Tile;
using Chunk;
using UnityEngine.Tilemaps;


namespace TerrainGeneration
{
public class TerrainGenerator : MonoBehaviour
{

    public Tilemap tilemap;

    public TileBase grassTile;

    private Tile.Tile[][] sourceTiles; //Going to be a byte file in the future with RLE(Run Length Encoding)

    private int[] heightValues;
    private int[] emptyTileHeightValues;

    PerlinNoiseAdditions perlinNoiseAdditions;
        Noise.PerlinNoise perlinNoise;

    const int MAX_HEIGHT = 500;

    const int MAPSIZE_X = 900;
    const int MAPSIZE_Y = MAX_HEIGHT+50;


    const int MAX_CAVE_HEIGHT = 50;

    const int SEED = 5400;

    const int TILE_SIZE = 8;

        int currChunkX = 0;
        int currChunkY = 0;

        private Chunk.Chunk chunk;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        perlinNoiseAdditions = new PerlinNoiseAdditions();
        perlinNoise = new Noise.PerlinNoise();

        heightValues = new int[MAPSIZE_X];
        sourceTiles = new Tile.Tile[MAPSIZE_Y][];

        for(var i = 0; i < MAPSIZE_Y; i++)
        {
            sourceTiles[i] = new Tile.Tile[MAPSIZE_X];  
        }

        GenerateHeightTerrain();
        //GenerateCaveEmptyTiles(50);
        //CarveWormFlood(200);
        ShowChunk();

    }


    void PrintTiles()
    {
        for(var y = 0; y < MAPSIZE_Y; y++)
        {
            for(var x = 0; x < MAPSIZE_X; x++)
            {
                print(sourceTiles[y][x]);  

            }
        }
    }

    public bool IsTileNull(int x, int y)
        {
            if (sourceTiles[y][x] == null)
            {
                return true;
            } else
            {
                return false;
            }
        }


    void GenerateHeightTerrain()
    {
        {
            for (int x = 0; x < MAPSIZE_X; x++)
            {
                    //Level 0 = "bedrock"
                    float val_y = (perlinNoiseAdditions.FractalBrownMotionPerlinNoise1D(x,4,SEED));
                    
                    val_y += 1.0f;
                    val_y /= 2.0f;

                    heightValues[x] = Mathf.Clamp(
                        Mathf.FloorToInt(val_y*MAX_HEIGHT),0,MAX_HEIGHT);


                for (int atHeight = 0; atHeight < heightValues[x]; atHeight++)
                {
                    sourceTiles[atHeight][x] = new Tile.Tile(x*32,atHeight*32); 
                }

            }
        }

    }

    void CarveWormFlood(int worm_length)
        {
            for(int y = 0; y < 10; y++)
            {
                for(int x = 0; x < 10; x++)
                {
                    int rand_x = Mathf.FloorToInt(Mathf.Clamp(Mathf.PerlinNoise1D(x + SEED), 0, MAPSIZE_X));
                    int rand_y = Mathf.FloorToInt(Mathf.Clamp(Mathf.PerlinNoise1D(y + SEED), 0, MAPSIZE_Y));
                    
                    CarveWorm(rand_x, rand_y, worm_length);

                }
            }
        }

        //TODO: Fix worming
    void CarveWorm(int startX, int startY, int length)
        {
            float pi = 6.28318f;

            float x = startX;
            float y = startY;
            
            for(int i = 0; i < length; i++)
            {
                float rand_angle = Mathf.PerlinNoise(x+SEED, y+SEED) * pi;

                float int_x = Mathf.Clamp(x, 0, MAPSIZE_X-1);
                float int_y = Mathf.Clamp(y, 0, MAPSIZE_Y-1);

                
                if (sourceTiles[(int)int_y][(int)int_x] != null)
                {
                    sourceTiles[(int)int_y][(int)int_x] = null;
                }

                x += Mathf.Abs(Mathf.Cos(rand_angle));
                y += Mathf.Abs(Mathf.Sin(rand_angle));

                if(x >= MAPSIZE_X || y >= MAPSIZE_Y)
                {
                    break;
                } 

            }

        }

    void GenerateCaveEmptyTiles(int y_limit)
        {

           for (int y = 0; y < MAPSIZE_Y-y_limit; y++)
            {
               for (int x = 0; x < MAPSIZE_X; x++)
                {
                    float n = perlinNoiseAdditions.FractalBrownMotionPerlinNoise2D(x,y,8, SEED);

                    float threshold = 0.75f;

                    if (n < threshold)
                    {
                        sourceTiles[y][x] = null;
                    }
                } 
            } 
        }


    void ShowChunk()
        {

        chunk = new Chunk.Chunk(MAPSIZE_X, MAPSIZE_Y);

        Vector3Int grassTilemapPos = new Vector3Int(0, 0, 0);
        for(int y = 0; y < chunk.getChunkSizeY(); y++)
        {
           for(int x = 0; x < chunk.getChunkSizeX(); x++)
            {
                    if (sourceTiles[y][x] != null)
                    {
                        //print(sourceTiles[y][x]);
                        //print("Tile Found");
                       tilemap.SetTile(new Vector3Int(x, y, 0), grassTile);
                    }

           }

            } 
        }


    // Update is called once per frame
    void Update()
    {
        
    }

}
}

