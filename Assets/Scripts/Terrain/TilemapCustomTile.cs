using ToolTypes;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TilemapCustomTile", menuName = "FinalHomeCustom/TilemapCustomTile")]
public class TilemapCustomTile : TileBase
{

    //public BLOCK_TYPE currBlockType = BLOCK_TYPE.GRASS;

    public Sprite sprite;
    
    //Dark amb light
    public double dark_amb = 0.0;

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);

        tileData.sprite = sprite;
        //collider setup
        tileData.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.Grid;
    }

    public void highlight()
    {
        
    }
    
}
