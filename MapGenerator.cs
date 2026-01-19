using System;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public enum DrawMode {NoiseMap, ColorMap};
    public DrawMode drawMode;

    public int mapWidth;
    public int mapHeight;
    [Range(1, 40)]
    public int resolution;
    public int scale;
    public int octaves;
    public int seed;

    [Range(0f, 1f)]
    public float persistance;
    public float lacunarity;

    public static float[,] noiseMap;

    public bool autoUpdate;

    public Vector2 offset;

    private void Awake()
    {
        noiseMap = Noise.GenerateNoiseMap(mapWidth, mapHeight, resolution, seed, scale, octaves, persistance, lacunarity, offset);
    }

    public void GenerateMap()
    {
        noiseMap = Noise.GenerateNoiseMap(mapWidth, mapHeight, resolution, seed, scale, octaves, persistance, lacunarity, offset);

        Color32[] colorMap = new Color32[mapWidth * mapHeight * (int)Math.Pow(resolution, 2)];

        for (int y = 0; y < mapHeight * resolution; y++)
        {
            for (int x = 0; x < mapWidth * resolution; x++)
            {
                float currentHeight = noiseMap[x, y];
                for (int i = 0; i < TerrainTypes.biomes.Length; i++)
                {
                    if (currentHeight <= TerrainTypes.biomes[i].height)
                    {                       
                        colorMap[y * mapWidth * resolution + x] = TerrainTypes.biomes[i].color;
                        break;
                    }
                }
            }
        }

        MapDisplay display = FindFirstObjectByType<MapDisplay>();
        if (drawMode == DrawMode.ColorMap)
        {
            display.DrawMap(TextureGenerator.TextureFromColorMap(colorMap, mapWidth * resolution, mapHeight * resolution), resolution);
        }
        else if (drawMode == DrawMode.NoiseMap)
        {
            display.DrawMap(TextureGenerator.TextureFromHeightMap(noiseMap), resolution);
        }
    }

    private void OnValidate()
    {
        if (mapWidth < 1) mapWidth = 1;
        if (mapHeight < 1) mapHeight = 1;
        if (lacunarity < 1) lacunarity = 1;
        if (octaves < 0) octaves = 0;
    }
}
