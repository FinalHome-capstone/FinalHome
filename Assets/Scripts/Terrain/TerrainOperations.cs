using UnityEngine;
using Tile;
using TerrainGeneration;
using System.Runtime.InteropServices;
using MiningAnimation;

public class TerrainOperations  
{

   private TerrainGeneration.TerrainGenerator terrain;
    private MiningAnimationTileHandler miningAnimationTileHandler = null;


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
            if(miningAnimationTileHandler != null)
            {
                miningAnimationTileHandler.SetMiningAnimationScaleY((float)tile.GetMinedPercentage());
                miningAnimationTileHandler.PositionAtTile(x, y);
            }
            if(tile.GetMinedPercentage() >= 1)
            {
            terrain.getChunk().removeTileAtChunk(x, y);
            miningAnimationTileHandler.PositionAtTile(-1000, -1000);
            return tile;
            }

            return null;

        } 
        else
        {
            return null;
        }

    }


    public void ResetMineAnimation()
    {
        miningAnimationTileHandler.ResetMine();
    }

    public int GetMiningAnimationXPos()
    {
        return miningAnimationTileHandler.GetX();
    }

    public int GetMiningAnimationYPos()
    {
        return miningAnimationTileHandler.GetY();
    }

    public bool IsMiningAnimationFinished()
    {
        return miningAnimationTileHandler.GetYScale() <= 0;
    }

    public void SetTerrain(GameObject terrainGenPrefab)
    {
        terrain = terrainGenPrefab.GetComponent<TerrainGenerator>();
    }


    public void SetMiningAnimationHandler(MiningAnimationTileHandler miningAnimationTileHandler)
    {
        this.miningAnimationTileHandler = miningAnimationTileHandler;
    }



}
