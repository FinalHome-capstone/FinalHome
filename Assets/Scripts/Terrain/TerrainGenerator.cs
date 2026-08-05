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

    const int SEED = 5200;

    const int TILE_SIZE = 8;

        int currChunkX = 0;
        int currChunkY = 0;

        private Chunk.Chunk primaryChunk; //Right now we are using 1 chunk. Later on, we will use a 4x4 array of chunks.

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

           generateTerrain();

            if(tilemap != null)
                ShowChunk();

    }

    public Chunk.Chunk getChunk()
        {
            return primaryChunk;
        }


    public void generateTerrain()
        {
        perlinNoiseAdditions = new PerlinNoiseAdditions();
        perlinNoise 
                = new Noise.PerlinNoise();

        heightValues = new int[MAPSIZE_X];
        sourceTiles = new Tile.Tile[MAPSIZE_Y][];

        for(var i = 0; i < MAPSIZE_Y; i++)
        {
            sourceTiles[i] = new Tile.Tile[MAPSIZE_X];   //Right now we are making a grass tile
        }

        GenerateHeightTerrain();
        GenerateCaveEmptyTiles(50);
        CarveWormFlood(50000,200,15,150);
        GenerateChunk();
        //CarveWorm(500, 250, 200);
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
                     if(atHeight < 40)
                        {
                            //sourceTiles[atHeight][x] = new Tile.Tile(...,...)
                        }
                    sourceTiles[atHeight][x] = new Tile.Tile(x*32,atHeight*32); 
                }

            }
        }

    }

    void CarveWormFlood(int worm_length,int iterations,int step,int y_limit)
        {
            for(int y = 0; y < iterations; y+=step)
            {
                for(int x = 0; x < iterations; x+=step)
                {
                    float rand_x = (Mathf.PerlinNoise1D(x*0.01f + SEED));
                    float rand_y = (Mathf.PerlinNoise1D(y*0.01f + SEED));


                    int x_start = Mathf.FloorToInt(rand_x*(MAPSIZE_X-1)); 
                    int y_start = Mathf.FloorToInt(rand_y*(MAPSIZE_Y-y_limit-1));
        
                    //TODO: Fix xstart and y start sticking to the same values
                    //print($"X START: {x_start}, Y START: {y_start}");

                    CarveWorm(x_start, y_start, worm_length);

                }
            }
        }

        //TODO: Fix worming
    void CarveWorm(int startX, int startY, int run_length)
        {
            //float pi = 6.28318f;
            
            int x = startX;
            int y = startY;

            float xWatch = 0;
            float yWatch = 0;



            
            for(int i = 0; i < run_length; i++)
            {

                float rand_angle = Mathf.PerlinNoise(x*0.1f+SEED, y*0.1f+SEED) * Mathf.PI * 2f;
                //float rand_angle = Random.Range(0f, Mathf.PI * 2);

                if (x >= MAPSIZE_X || y >= MAPSIZE_Y || x < 0 || y < 0)
                {
                    break;
                } 
            
                //TODO:Replace with circle cutting
                if (sourceTiles[y][x] != null)
                {
                    //sourceTiles[y][x] = null;
                    CarveCircle(x, y, 4);
                }

                xWatch += Mathf.Cos(rand_angle);
                yWatch += Mathf.Sin(rand_angle);

                //print($"X:{x} Y:{y}");

                if(xWatch >= 1)
                {
                    x += 1;
                    xWatch -= 1;
                }

                else if(xWatch <= -1)
                {
                    x -= 1;
                    xWatch += 1;
                } 

                if(yWatch >= 1)
                {
                    y += 1;
                    yWatch -= 1;
                }

                else if(yWatch <= -1)
                {
                    y -= 1;
                    yWatch += 1;
                }


            }

        }


       void CarveCircle(int x_start, int y_start, int radius) { 
            for(int y = y_start - radius; y <= y_start + radius; y ++)
            {
                for(int x = x_start - radius; x <=  x_start + radius; x ++)
                {
                    int dx = x - x_start;
                    int dy = y - y_start;

                    int x_dis_squared = dx * dx;
                    int y_dis_squared = dy * dy;

                    if(x_dis_squared + y_dis_squared < radius * radius)
                    {
                        if (y < MAPSIZE_Y && x < MAPSIZE_X && x >= 0 && y >= 0)
                        {
                            //Debug.Log("X:"+x);
                            //Debug.Log("Y:"+y);
                            sourceTiles[y][x] = null; 
                        }

                    }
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
   
    void GenerateChunk()
        {
            primaryChunk = new Chunk.Chunk(MAPSIZE_X, MAPSIZE_Y);

            for(int y = 0; y < primaryChunk.getChunkSizeY(); y++)
            {
                for(int x = 0; x < primaryChunk.getChunkSizeX(); x++)
                {
                    primaryChunk.addTile(sourceTiles[y][x]);
                }
            }
        }        

    void ShowChunk()
        {


         if(primaryChunk == null)
            {
                print("Chunk is null! Cant show it in 'ShowChunk()'!");
            }

        Vector3Int grassTilemapPos = new Vector3Int(0, 0, 0);
        for(int y = 0; y < primaryChunk.getChunkSizeY(); y++)
        {
           for(int x = 0; x < primaryChunk.getChunkSizeX(); x++)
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

