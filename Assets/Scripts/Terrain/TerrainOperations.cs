using UnityEngine;
using Tile;
using TerrainGeneration;
using System.Runtime.InteropServices;
using MiningAnimation;
using UnityEngine.Tilemaps;

public class TerrainOperations  
{

    private TerrainGeneration.TerrainGenerator terrain;
    private MiningAnimationTileHandler miningAnimationTileHandler = null;

    private Tilemap tileMap;

    private Vector2Int lastPos;
    private Tile.Tile prevTile;

    public Tile.Tile MineTile(int x, int y, float mineStrength)
    {

        if(terrain == null)
        {
            Debug.Log("Can't mine tile! Terrain is not set!");
            return null;
        }

        Tile.Tile tile = terrain.getChunk().getTileAtChunk(x, y);

        if(tile != null )
        {

            if(lastPos.x != x || lastPos.y != y)
            {
                Debug.Log("Different tile");
                ResetMineAnimation();
                if(prevTile != null)
                    prevTile.ResetMine();
                lastPos.x = x;
                lastPos.y = y;
            }

            prevTile = tile;

            tile.Mine(mineStrength);
            if(miningAnimationTileHandler != null)
            {
                //Debug.Log((float)tile.GetMinedPercentage());
                miningAnimationTileHandler.SetMiningAnimationScaleY((float)tile.GetMinedPercentage());
                //Debug.Log(miningAnimationTileHandler.GetYScale());
                miningAnimationTileHandler.PositionAtTile(x, y);
            }
            if(tile.GetMinedPercentage() >= 1)
            {
            terrain.getChunk().removeTileAtChunk(x, y);
            Vector3Int tilePos = new Vector3Int(x, y, 0);
            tileMap.SetTile(tilePos, null);

            //miningAnimationTileHandler.PositionAtTile(-1000, -1000);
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
        return miningAnimationTileHandler.GetYScale() >= 1;
    }

    public void SetTerrain(GameObject terrainGenPrefab)
    {
        terrain = terrainGenPrefab.GetComponent<TerrainGenerator>();
    }


    public void SetMiningAnimationHandler(MiningAnimationTileHandler miningAnimationTileHandler)
    {
        this.miningAnimationTileHandler = miningAnimationTileHandler;
    }


    public void HighlightTile(int x, int y)
    {
        (tileMap.GetTile(new Vector3Int(x, y, 0)) as TilemapCustomTile).Highlight(Color.white);
    }

    public void SetTerrainTilemap(Tilemap tilemap)
    {
        this.tileMap = tilemap;
    }


}
