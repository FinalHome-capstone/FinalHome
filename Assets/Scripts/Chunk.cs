using UnityEngine;
using Tile;
using UnityEngine.Rendering;

namespace Chunk
{
public class Chunk : MonoBehaviour
{

    private int chunkX;
    private int chunkY;

    private int chunkSizeX;
    private int chunkSizeY;
    
    private Tile.Tile[][] tileData; //Going to be a byte file in the future with RLE(Run Length Encoding)

    public Chunk(int sizeX, int sizeY)
    {
        //grassTiles = new Tile.Tile[sizeX,sizeY];
            this.chunkSizeX = sizeX;
            this.chunkSizeY = sizeY;

        tileData = new Tile.Tile[sizeY][];

        for(var i = 0; i < sizeY; i++)
        {
            tileData[i] = new Tile.Tile[sizeX];  
        }




    }

    public int getChunkSizeX()
        {
            return chunkSizeX;
        }

    public int getChunkSizeY()
        {
            return chunkSizeY;
        }
  
    public bool tileAtChunkExists(int x,int y)
        {
            return tileData[y][x] != null;
        }        

    //Logic flaw: if you already have a large array of Tiles of type "Tile", then why are you adding it again to the chunk?
    public void addTile(Tile.Tile tile)
    {
            int tileSize = 32;
            //print(tile.getX());
            if(tile != null)
            {
            tileData[tile.getY()/tileSize][tile.getX()/tileSize] = new Tile.Tile(tile.getX(),tile.getY());
            }

    }

    //Chunk pulls data from 

}
}

