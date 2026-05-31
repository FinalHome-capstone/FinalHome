using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace Noise
{
public class PerlinNoise : MonoBehaviour
{

    List<int> permutationArray = new List<int>(); 

    public PerlinNoise()
        {

        for(var i = 0; i < 256; i++)
        {
            permutationArray.Add(i);
        }

        shuffleTable(permutationArray);

        for(var i = 0; i < 256; i++)
            {
                permutationArray.Add(permutationArray[i]);
            }


        }

    public float perlinNoise(float x, float y,int seed)
    {
        int X = Mathf.FloorToInt(x) & 255;
        int Y = Mathf.FloorToInt(y) & 255;

        float xf = x - Mathf.Floor(x);
        float yf = y - Mathf.Floor(y);

        xf = Mathf.Min(xf, 0.999999f);
        yf = Mathf.Min(yf, 0.999999f);

        Vector2 tpRight = new Vector2((xf - 1.0f), (yf - 1.0f));
        Vector2 tpLeft = new Vector2((xf), (yf - 1.0f));
        Vector2 btmLeft = new Vector2((xf - 1.0f), yf);
        Vector2 btmRight = new Vector2(xf, yf);

        
        //Grid cell (0,0) = value from index (perm(1)+(1))
        var valueTpRight = permutationArray[permutationArray[X + 1] + Y + 1];
        //Grid cell (1,0) = value from index (perm(1)+1)
        var valueTpLeft = permutationArray[permutationArray[X] + Y + 1];

        //Grid cell (0,0) = value from index (perm(1),0)
        var valueBtmRight = permutationArray[permutationArray[X + 1] + Y];
        //Grid cell (1,0) = value from index (perm(1),0)
        var valueBtmLeft = permutationArray[permutationArray[X] + Y];


        float dotTopRight = Vector2.Dot(tpRight, GetConstantVector(valueTpRight));
        float dotTopLeft = Vector2.Dot(tpLeft, GetConstantVector(valueTpLeft));
        float dotBtmRight = Vector2.Dot(btmRight, GetConstantVector(valueBtmRight));
        float dotBtmLeft = Vector2.Dot(btmLeft, GetConstantVector(valueBtmLeft));

            //print($"TL={dotTopLeft}, TR={dotTopRight}, BL={dotBtmLeft}, BR={dotBtmRight}");

            float u = Fade(xf);
        float v = Fade(yf);

        return Lerp(u, 
            
            Lerp(v, dotBtmLeft, dotTopLeft),
            Lerp(v,dotBtmRight,dotTopRight) 

            );

    }


    public float Lerp(float t, float a1, float a2)
    {
        return a1 + t*(a2 - a1);
    }


    public float Fade(float t)
    {
        return 6 * t * t * t * t * t - 15 * t * t * t * t + 10 * t * t * t;
    }


    public Vector2 GetConstantVector(int v)
    {
        int h = v & 3;

        if(h == 0)
        {
            return new Vector2((float)1.0, (float)1.0);
        } 
        else if(h == 1)
        {
            return new Vector2(-(float)1.0, (float)1.0);
        } 
        else if(h == 2)
        {
            return new Vector2(-(float)1.0, -(float)1.0);
        } 
        else
        {
            return new Vector2((float)1.0, -(float)1.0);
        }
    }

    public void shuffleTable(List<int> permutationArr)
    {
        for(var e = permutationArr.Count-1; e > 0; e--)
        {
            int index = UnityEngine.Random.Range(0, e+1);
            int temp = permutationArr[e];

            permutationArr[e] = permutationArr[index];
            permutationArr[index] = temp;
        }
    }
    
}
}

