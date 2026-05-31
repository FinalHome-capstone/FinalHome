using ToolTypes;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TilemapCustomTile", menuName = "FinalHomeCustom/TilemapCustomTile")]
public class TilemapCustomTile : TileBase
{

    public enum BLOCK_TYPE
    {
        GRASS = 0,
        STONE = 1
    };

    public BLOCK_TYPE currBlockType = BLOCK_TYPE.GRASS;

    public Sprite grassSprite;

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);

        if(currBlockType == BLOCK_TYPE.GRASS)
        {
        tileData.sprite = grassSprite;
        } 
        else if(currBlockType == BLOCK_TYPE.STONE)
        {
           //tileData.sprite = ...
        }

    }

    public void highlight()
    {
        
    }
    
}
