using UnityEngine;


namespace Tile
{
public class Tile
{

    private int X = 0;
    private int Y = 0;

    bool destroyed = false;

    private double minedPercentage = 0.0;
    private double mineSoftness = 0.0;

    public enum TYPE
        {
            GRASS,
            DIRT,
            STONE,
            STEEL,
            ALUMINUM,
            ZINC,
            COPPER,
            IRON_ORE,
            LITHIUM
        }
    
       public TYPE currType = TYPE.GRASS; 
    public Tile(int x, int y)
        {
            this.X = x;
            this.Y = y;

       }

    public Tile(int x, int y, TYPE type)
        {
            this.X = x;
            this.Y = y;
            this.currType = type;

        }

    public Tile(Tile other)
        {
            this.X = other.X;
            this.Y = other.Y;
            this.currType = other.currType;
        }

    public override string ToString()
        {
            return $"Tile(x={this.X}, y={this.Y})";
        }

    public int GetX() { return X; }
    public int GetY() { return Y; }
    public double GetMinedPercentage() { return minedPercentage; }    
    public void Mine(double mineStrength)
        {
            minedPercentage += mineStrength;
        }


    public void ResetMine()
        {
            minedPercentage = 0;
        }

    public void SetMineSoftness(double mineSoftness)
        {
            this.mineSoftness = mineSoftness;
        }


}


}
