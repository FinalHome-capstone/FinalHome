using UnityEngine;

namespace MiningAnimation
{
public class MiningAnimationTileHandler : MonoBehaviour
{
    
    //The whole idea is that we slowly modulate a shape to 1.0. This is compatible to the Tile mining method.

    private float minedPercentage = 0.0f;

    private Vector2 initialSize = Vector2.zero;
    private Vector2 finalTargetSize = Vector2.zero;

    private void Start()
    {
        transform.localScale = new Vector2(transform.localScale.x, 0);
        initialSize = transform.localScale;
        finalTargetSize = new Vector2(transform.localScale.x,1);
    }

    public void Mine(int mineStrength)
    {
        minedPercentage += mineStrength * 0.01f;

            //Modulate the shape here. Could be a progress bar.
            transform.localScale = new Vector2(initialSize.x, initialSize.y + minedPercentage);

    }

    public double GetMinedPercentage() { return minedPercentage; }    

    public float GetYScale()
        {
            return transform.localScale.y;
        }

    public void ResetMine()
        {
            transform.localScale = new Vector2(initialSize.x, initialSize.y);
        }

}


}
