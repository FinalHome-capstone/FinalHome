using UnityEngine;

namespace MiningAnimation
{
    public class MiningAnimationTileHandler : MonoBehaviour
    {

        //The whole idea is that we slowly modulate a shape to 1.0. This is compatible to the Tile mining method.
        private float minedPercentage = 0.0f;
        private Vector2 initialSize = Vector2.zero;
        private Vector2 finalTargetSize = Vector2.zero;
        [SerializeField] private bool showWorking = false;
        [SerializeField] private int testMineValue = 20;
        //private int size = 8;
        //private int heightLimit = 8;
        public float tileScale = 0.25f;
        private int tileX, tileY;

        private void Start()
        {
            transform.localScale = new Vector2(1, 0);
            initialSize = transform.localScale;
            finalTargetSize = new Vector2(transform.localScale.x, 1);

            if (showWorking)
            {
                SetMiningAnimationScaleY(testMineValue);
            }
        }

        //public void Mine(int mineStrength)
        //{
        //    minedPercentage += mineStrength * 0.01f;

        //        //Modulate the shape here. Could be a progress bar.
        //            transform.localScale = new Vector2(initialSize.x, initialSize.y + minedPercentage);
        //            transform.position = new Vector2(transform.localPosition.x, initialSize.y + (minedPercentage/2f));

        //        if(transform.localScale.y > 1)
        //        {
        //            transform.localScale = new Vector2(1,1);
        //        }

        //}

        /*
        public void Mine(int mineStrength)
        {
            minedPercentage += mineStrength * 0.01f;
            transform.localScale = new Vector2(initialSize.x, Mathf.Min(initialSize.y + minedPercentage, 1f));
            UpdatePosition();
        }
        */

        public void SetMiningAnimationScaleY(float y)
        {
            if(y <= 1)
                transform.localScale = new Vector2(initialSize.x, y);
            else
                transform.localScale = new Vector2(initialSize.x, 1);

        }

        public int GetX() { return tileX; }
        public int GetY() { return tileY; }

        public void PositionAtTile(int x, int y)
        {
            tileX = x;
            tileY = y;
            UpdatePosition();
        }

        private void UpdatePosition()
        {
            float height = transform.localScale.y * tileScale;
            transform.position = new Vector2((tileX + 0.5f),
                                             tileY + height + 0.3f);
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
