using UnityEngine;
using Tile;
using TerrainGeneration;
using System.Runtime.InteropServices;

public class TerrainOperations  
{

   private TerrainGeneration.TerrainGenerator terrain;

    public Tile.Tile MineTile(int x, int y, int mineStrength)
    {


        if(terrain == null)
        {
            Debug.Log("Can't mine tile! Terrain is not set!");
            return null;
        }

        Tile.Tile tile = terrain.getChunk().getTileAtChunk(x, y);

        if(tile != null )
        {
            tile.Mine(mineStrength);
            if(tile.GetMinedPercentage() >= 1)
            {
            terrain.getChunk().removeTileAtChunk(x, y);
            return tile;
            }

            return null;

        } 
        else
        {
            return null;
        }

    }

    public void SetTerrain(GameObject terrainGenPrefab)
    {
        terrain = terrainGenPrefab.GetComponent<TerrainGenerator>();
    }



}
