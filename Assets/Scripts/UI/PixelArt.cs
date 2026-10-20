using System.Collections.Generic;
using UnityEngine;

// trying art using code - so far so good 
public static class PixelArt
{
    public static Texture2D FromRows(string[] rows, IDictionary<char, Color32> palette)
    {
        int height = rows.Length;
        int width = rows[0].Length;
        var pixels = new Color32[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (palette.TryGetValue(rows[y][x], out var color))
                    pixels[(height - 1 - y) * width + x] = color;
            }
        }

        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };

        texture.SetPixels32(pixels);
        texture.Apply();

        return texture;
    }
}
