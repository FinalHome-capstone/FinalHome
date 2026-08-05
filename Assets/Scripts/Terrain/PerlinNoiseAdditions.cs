using UnityEngine;
using Noise;
using UnityEngine.Rendering;

namespace NoiseAdditions
{
public class PerlinNoiseAdditions : MonoBehaviour
{

    private PerlinNoise perlinNoise = new PerlinNoise();

    public float FractalBrownMotionPerlinNoise1D(float x, int numOctaves,int seed)
    {
        float result = 0.0f;
        float amplitude = 1.0f;
        float freq = 0.005f;

        for(int octave = 0; octave < numOctaves; octave++)
        {
            float n = amplitude * Mathf.PerlinNoise((x * freq) + seed, seed);

            result += n; 
            amplitude *= 0.5f;
            freq *= 2.0f;

        }

        return result;
    }

    public float FractalBrownMotionPerlinNoise2D(float x, float y,int numOctaves,int seed)
    {
        float result = 0.0f;
        float amplitude = 1.0f;
        float freq = 0.005f;

        for(int octave = 0; octave < numOctaves; octave++)
        {
            float n = amplitude * Mathf.PerlinNoise((x * freq) + seed, (y*freq) + seed);

            result += n; 
            amplitude *= 0.5f;
            freq *= 2.0f;

        }

        return result;
    }
}
}

