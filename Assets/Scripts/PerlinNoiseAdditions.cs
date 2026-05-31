using UnityEngine;
using Noise;
using UnityEngine.Rendering;

namespace NoiseAdditions
{
public class PerlinNoiseAdditions : MonoBehaviour
{

    private PerlinNoise perlinNoise = new PerlinNoise();

    public float FractalBrownMotionPerlinNoise(float x, int numOctaves,int seed)
    {
        float result = 0.0f;
        float amplitude = 1.0f;
        float freq = 0.005f;

        for(int octave = 0; octave < numOctaves; octave++)
        {
            float n = amplitude * Mathf.PerlinNoise((float)(x * freq), seed);

            result += n; 
            amplitude *= 0.5f;
            freq *= 2.0f;

        }

        return result;
    }
}
}

