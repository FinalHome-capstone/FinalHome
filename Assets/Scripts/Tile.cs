using UnityEngine;


namespace Tile
{
public class Tile
{

    private int X = 0;
    private int Y = 0;

    bool destroyed = false;
    
        
    public Tile(int x, int y)
        {
            this.X = x;
            this.Y = y;
       }


    public override string ToString()
        {
            return $"Tile(x={this.X}, y={this.Y})";
        }

    public int getX() { return X; }
    public int getY() { return Y; }
}


}
