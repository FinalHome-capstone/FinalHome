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

    PerlinNoiseAdditions perlinNoiseAdditions;
        Noise.PerlinNoise perlinNoise;

    const int MAPSIZE_X = 900;
    const int MAPSIZE_Y = MAX_HEIGHT+50;

    const int MAX_HEIGHT = 50;
    const int SEED = 5424;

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

        GenerateTiles();
        GenerateChunk();
        ShowChunk();
        //printTiles();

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

    void GenerateTiles()
    {
        {
            for (int x = 0; x < MAPSIZE_X; x++)
            {
                    //Level 0 = "bedrock"
                    //double val_y = Mathf.PerlinNoise(x*0.01f, 0);
                    float val_y = (perlinNoiseAdditions.FractalBrownMotionPerlinNoise(x,12,SEED));
                    float ogVal = val_y;
                    
                    //Issue: jumping values even without ramp adjustments

                    val_y += 1.0f;
                    val_y /= 2.0f;

                    //print("Value y: "+val_y + "with og value: ogVal: "+ ogVal);

                    heightValues[x] = Mathf.FloorToInt(val_y*MAX_HEIGHT);


                for (int atHeight = 0; atHeight < heightValues[x]; atHeight++)
                {
                    sourceTiles[atHeight][x] = new Tile.Tile(x*32,atHeight*32); 
                }

            }
        } 

    }

    void GenerateChunk()
    {
        chunk = new Chunk.Chunk(MAPSIZE_X, MAPSIZE_Y);

        for(int y = 0; y < chunk.getChunkSizeY(); y++)
        {
           for(int x = 0; x < chunk.getChunkSizeX(); x++)
            {
                    if (sourceTiles[y][x] != null)
                    {
                    chunk.addTile(sourceTiles[y][x]);
                    }

            } 
        }

    }


    void ShowChunk()
        {

        Vector3Int grassTilemapPos = new Vector3Int(0, 0, 0);
        for(int y = 0; y < chunk.getChunkSizeY(); y++)
        {
           for(int x = 0; x < chunk.getChunkSizeX(); x++)
            {
                    //chunk.addTile(grassTiles[y][x]);
                    if (sourceTiles[y][x] == null)
                    {
                        //print("NULL GRASS TILE DURING 'showChunk()'");
                    } else
                    {
                        //print(sourceTiles[y][x]);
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

