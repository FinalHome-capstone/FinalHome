using UnityEngine;
using NoiseAdditions;
using Tile;
using Chunk;
using UnityEngine.Tilemaps;
using System;

namespace TerrainGeneration
{
public class TerrainGenerator : MonoBehaviour
{

    public Tilemap tilemap;

    [SerializeField]
    private TileBase grassTile;

    [SerializeField]
    private TileBase dirtTile;

    [SerializeField]
    private TileBase stoneTile;

    [SerializeField]
    private TileBase steelTile;

    [SerializeField]
    private TileBase aluminumTile;

    [SerializeField]
    private TileBase zincTile;

    [SerializeField]
    private TileBase copperTile;

    [SerializeField]
    private TileBase ironTile;

    [SerializeField]
    private TileBase sandTile;

    [SerializeField]
    private TileBase mushroomTile;

    [SerializeField]
    private TileBase treeLeaveTile;
    
    [SerializeField]
    private TileBase treeBarkTile;

    [SerializeField]
    private TileBase flowerTile1;

    [SerializeField]
    private TileBase flowerTile2;

    [SerializeField]
    private TileBase silliconTile;

    [SerializeField]
    private TileBase lithiumTile;

    [SerializeField]
    private TileBase goldTile;

    [SerializeField]
    private TileBase leadTile;


    private Tile.Tile[][] sourceTiles; //Going to be a byte file in the future with RLE(Run Length Encoding)

    private int[] heightValues;
    private int[] emptyTileHeightValues;

    PerlinNoiseAdditions perlinNoiseAdditions;
    Noise.PerlinNoise perlinNoise;

    const int MAX_HEIGHT = 600;

    const float PLAYER_SPAWN_Y = MAX_HEIGHT + 0.2f;

    const int MAPSIZE_X = 600;
    const int MAPSIZE_Y = MAX_HEIGHT+50;


    const int MAX_CAVE_HEIGHT = 50;

    const int SEED = 5200;

    const int TILE_SIZE = 8;

        int currChunkX = 0;
        int currChunkY = 0;

        private Chunk.Chunk primaryChunk; //Right now we are using 1 chunk. Later on, we will use a 4x4 array of chunks.


        const int MAX_IRON_WIDTH = 10;
        const int MAX_IRON_HEIGHT = 10;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

           GenerateTerrain();

            if(tilemap != null)
            {
                ShowChunk();
                PlacePlayerOnSurface();
                SetSortingOrder(0);
            }

    }

    const float PLAYER_SPAWN_CLEARANCE = 0.05f;

    void PlacePlayerOnSurface()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player == null)
                return;

            RebuildGroundCollider();

            Rigidbody2D body = player.GetComponent<Rigidbody2D>();

            Vector3 position = new Vector3(player.transform.position.x, PLAYER_SPAWN_Y, player.transform.position.z);
            MovePlayer(player, body, position);

            if (TryGetPlayerFeet(player, out float feetBottom, out float feetLeft, out float feetRight)
                && TryGetSurfaceY(feetLeft, feetRight, out float surfaceY))
            {
                position.y += surfaceY + PLAYER_SPAWN_CLEARANCE - feetBottom;
                MovePlayer(player, body, position);
            }
        }

    void RebuildGroundCollider()
        {
            TilemapCollider2D tilemapCollider = tilemap.GetComponent<TilemapCollider2D>();
            if (tilemapCollider != null)
                tilemapCollider.ProcessTilemapChanges();

            CompositeCollider2D composite = tilemap.GetComponent<CompositeCollider2D>();
            if (composite != null)
                composite.GenerateGeometry();

            Physics2D.SyncTransforms();
        }

    static void MovePlayer(GameObject player, Rigidbody2D body, Vector3 position)
        {
            player.transform.position = position;

            if (body != null)
            {
                body.position = position;
                body.linearVelocity = Vector2.zero;
            }

            Physics2D.SyncTransforms();
        }

    static bool TryGetPlayerFeet(GameObject player, out float bottom, out float left, out float right)
        {
            bottom = float.MaxValue;
            left = float.MaxValue;
            right = float.MinValue;

            foreach (Collider2D collider in player.GetComponentsInChildren<Collider2D>())
            {
                if (!collider.enabled || collider.isTrigger)
                    continue;

                Bounds bounds = collider.bounds;
                bottom = Mathf.Min(bottom, bounds.min.y);
                left = Mathf.Min(left, bounds.min.x);
                right = Mathf.Max(right, bounds.max.x);
            }

            return bottom != float.MaxValue;
        }

    bool TryGetSurfaceY(float left, float right, out float surfaceY)
        {
            surfaceY = float.MinValue;

            int firstColumn = tilemap.WorldToCell(new Vector3(left, 0f, 0f)).x;
            int lastColumn = tilemap.WorldToCell(new Vector3(right, 0f, 0f)).x;
            BoundsInt cells = tilemap.cellBounds;

            for (int x = firstColumn; x <= lastColumn; x++)
            {
                for (int y = cells.yMax - 1; y >= cells.yMin; y--)
                {
                    if (!tilemap.HasTile(new Vector3Int(x, y, 0)))
                        continue;

                    float top = tilemap.CellToWorld(new Vector3Int(x, y + 1, 0)).y;
                    surfaceY = Mathf.Max(surfaceY, top);
                    break;
                }
            }

            return surfaceY != float.MinValue;
        }

    public Chunk.Chunk getChunk()
        {
            return primaryChunk;
        }


    public void GenerateTerrain()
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
        GenerateOresAndOtherTilesRandomScatter();
        CellularAutomateTheRandomlyScatteredOresAndTiles();
        GenerateCaveEmptyTiles(50);
        CarveWormFlood(50000,200,15,150);
        GenerateChunk();
        //CarveWorm(500, 250, 200);
        }


    public bool IsTileNull(int x, int y)
        {
            if (primaryChunk.getTileAtChunk(x,y) == null)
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

                    //sourceTiles[atHeight][x].SetMineSoftness(0.8f);

                     if(atHeight < MAX_HEIGHT*0.99f)
                        {
                            sourceTiles[atHeight][x].currType = Tile.Tile.TYPE.DIRT;
                        }

                }

            }
        }

    }


    void GenerateOresAndOtherTilesRandomScatter()
        {
           //Use cellular automaton for all the tiles 
            
            for (uint y = 0; y < MAPSIZE_Y; y++)
            {
                for (uint x = 0; x < MAPSIZE_X; x++)
                {

                    if(y < MAX_HEIGHT * 0.98)
                    {
                    uint hash = Hash(x, y, (uint)SEED);
                    float max_val = hash / (float)uint.MaxValue;

                    if(max_val < 0.2f)
                    {
                            //Generate stone
                          if (sourceTiles[y][x] != null)
                            sourceTiles[y][x].currType = Tile.Tile.TYPE.STONE;

                        //sourceTiles[y][x].SetMineSoftness(0.5f);
                    }
                    
                    if(y < MAX_HEIGHT * 0.95f)
                        {
                            if(max_val < 0.05f)
                            {
                            //Generate IRON
                            if (sourceTiles[y][x] != null)
                                sourceTiles[y][x].currType = Tile.Tile.TYPE.IRON_ORE;

                            }

                            if(max_val < 0.02f)
                            {
                                //Generate copper
                            if (sourceTiles[y][x] != null)
                                sourceTiles[y][x].currType = Tile.Tile.TYPE.COPPER;
                            }


                            if(y < MAX_HEIGHT * 0.90f)
                            {
                                 //Generate alluminum

                                if(max_val < 0.019f)
                                {
                                if (sourceTiles[y][x] != null)
                                    sourceTiles[y][x].currType = Tile.Tile.TYPE.ALUMINUM;
                                }

                                //Generate Zinc
                                if(max_val < 0.018f)
                                {
                                if (sourceTiles[y][x] != null)
                                    sourceTiles[y][x].currType = Tile.Tile.TYPE.ZINC;
                                
                                }


                                //Generate Lithium
                                if(max_val < 0.015f)
                                {
                                if (sourceTiles[y][x] != null)
                                    sourceTiles[y][x].currType = Tile.Tile.TYPE.LITHIUM;
                                }

                                 
                            }


                        }

                    }

                }
            }

        }


    void CellularAutomateTheRandomlyScatteredOresAndTiles()
        {
            for (int y = 0; y < MAPSIZE_Y; y++)
            {
                for(int x = 0; x < MAPSIZE_X; x++)
                {

                    //Stone 
                    if(y <  MAX_HEIGHT*0.95)
                    {
                    if(CountNeighbors(x,y,Tile.Tile.TYPE.STONE) >= 4)
                    {

                        if(sourceTiles[y][x] != null)
                            sourceTiles[y][x].currType = Tile.Tile.TYPE.STONE;
                    }
                    } 

                    //Iron ore
                    if (CountNeighbors(x, y, Tile.Tile.TYPE.IRON_ORE) >= 3)
                    {

                        if (sourceTiles[y][x] != null)
                            sourceTiles[y][x].currType = Tile.Tile.TYPE.IRON_ORE;
                    }


                    //Copper ore
                    if (CountNeighbors(x, y, Tile.Tile.TYPE.COPPER) >= 3)
                    {

                        if (sourceTiles[y][x] != null)
                            sourceTiles[y][x].currType = Tile.Tile.TYPE.COPPER;
                    }
                
                    
                    //Alluminum 
                    if (CountNeighbors(x, y, Tile.Tile.TYPE.ALUMINUM) >= 3)
                    {

                        if (sourceTiles[y][x] != null)
                            sourceTiles[y][x].currType = Tile.Tile.TYPE.ALUMINUM;
                    }

                    
                    //Zinc
                    if (CountNeighbors(x, y, Tile.Tile.TYPE.ZINC) >= 3)
                    {

                        if (sourceTiles[y][x] != null)
                            sourceTiles[y][x].currType = Tile.Tile.TYPE.ZINC;
                    }


                    //Lithium
                    if (CountNeighbors(x, y, Tile.Tile.TYPE.LITHIUM) >= 3)
                    {

                        if (sourceTiles[y][x] != null)
                            sourceTiles[y][x].currType = Tile.Tile.TYPE.LITHIUM;
                    }

                }
            }
        }


        static uint Hash(uint x, uint y, uint seed)
        {
            uint h = seed;

            h ^= x * 0x9E3779B9u;
            h = (h ^ (h >> 16)) * 0x85EBCA6Bu;

            h ^= y * 0xC2B2AE35u;
            h = (h ^ (h >> 13)) * 0x85EBCA6Bu;

            h ^= h >> 16;

            return h;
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



    int CountNeighbors(int x, int y, Tile.Tile.TYPE tileType)
        {
            int count = 0; 

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0)
                    {
                        continue;
                    }
                    
                    if(dy+y >= 0 && dy+y < MAPSIZE_Y && dx+x >= 0 && dx+x < MAPSIZE_X)
                    {
                    if (sourceTiles[dy + y][x + dx] != null)
                    {
                            if (sourceTiles[dy + y][dx + x].currType == tileType)
                            {
                                count++;
                            }

                    }
                    }


                }
            }

            return count;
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

    public void SetSortingOrder(int n)
        {
            TilemapRenderer tilemapRenderer = tilemap.GetComponent<TilemapRenderer>();
            tilemapRenderer.sortingOrder = n;
        }

    void ShowChunk()
        {


         if(primaryChunk == null)
            {
                print("Chunk is null! Cant show it in 'ShowChunk()'!");
            }

        //Vector3Int grassTilemapPos = new Vector3Int(0, 0, 0);
        for(int y = 0; y < primaryChunk.getChunkSizeY(); y++)
        {
           for(int x = 0; x < primaryChunk.getChunkSizeX(); x++)
            {
                    if (sourceTiles[y][x] != null)
                    {
                        //print(sourceTiles[y][x]);
                        //print("Tile Found");


                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.DIRT)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), dirtTile);
                        }

                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.STONE)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), stoneTile);
                        }

                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.GRASS)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), grassTile);
                        }

                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.STEEL)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), steelTile);
                        }

                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.COPPER)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), copperTile);
                        }

                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.ZINC)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), zincTile);
                        }

                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.IRON_ORE)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), ironTile);
                        }

                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.ALUMINUM)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), aluminumTile);
                        }
                    
                        /*
                        if (sourceTiles[y][x].currType == Tile.Tile.TYPE.LITHIUM)
                        {
                            tilemap.SetTile(new Vector3Int(x, y, 0), lithiumTile);
                        }
                        */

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

