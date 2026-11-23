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

    public void Highlight(Color highlightColor)
    {
        float tileWidth = sprite.textureRect.width;
        float tileHeight = sprite.textureRect.height;

        Texture2D texture = (sprite.texture as Texture2D);
    
        //Bottom line
        for (int x = 0; x < tileWidth; x++)
           {
               Color color = new Color(highlightColor.r, highlightColor.g, highlightColor.b);
               texture.SetPixel(x, 0, color); 
           }
        
        //Top line
        for (int x = 0; x < tileWidth; x++)
           {
               Color color = new Color(highlightColor.r, highlightColor.g, highlightColor.b);
               texture.SetPixel(x, (int)tileHeight-1, color); 
           }

        //Left side
        for (int y = 0; y < tileHeight; y++)
        {
            Color color = new Color(highlightColor.r, highlightColor.g, highlightColor.b);
            texture.SetPixel(0, y, color);
        }

        //Right side
        for (int y = 0; y < tileHeight; y++)
        {
            Color color = new Color(highlightColor.r, highlightColor.g, highlightColor.b);
            texture.SetPixel((int)tileWidth-1, y, color);
        }


    }

    public void Darken(float perc)
    {
        float tileWidth = sprite.textureRect.width;
        float tileHeight = sprite.textureRect.height;

        Texture2D texture = (sprite.texture as Texture2D);

        if(perc > 1.0)
        {
            perc = 1.0f;
        }

        for(int y = 0; y < tileHeight; y++)
        {
            for(int x = 0; x < tileWidth; x++)
            {
                Color color = new Color(texture.GetPixel(x, y).r * perc, texture.GetPixel(x, y).g * perc, texture.GetPixel(x, y).b * perc);
                texture.SetPixel(x, y,color);
            }
        }

    }
    
}
