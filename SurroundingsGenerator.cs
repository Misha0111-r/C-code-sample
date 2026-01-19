using JetBrains.Annotations;
using System;
using System.Data;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class SurroundingsGenerator : MonoBehaviour
{
    public int seed;
    public int octaves;

    [Range(0f, 1f)]
    public float persistance;
    public float lacunarity;
    public float scale;
    [Range(0f, 1f)]
    public float randomOffsetRange;

    public Vector2 offset;

    public SpriteRenderer plane;

    public Transform treesParent;

    public SurroundingType[] surroundingTypes;

    public void GenerateSurroundings()
    {
        MapGenerator mapGenerator = FindFirstObjectByType<MapGenerator>();
        float[,] noiseMap = Noise.GenerateNoiseMap(mapGenerator.mapWidth, mapGenerator.mapHeight, mapGenerator.resolution, seed, scale, octaves, persistance, lacunarity, offset);
        int pixelAmountX = mapGenerator.mapWidth * mapGenerator.resolution;
        int pixelAmountY = mapGenerator.mapHeight * mapGenerator.resolution;
        bool[,] isOccupied = new bool[pixelAmountX, pixelAmountY];
        float pixelSize = plane.bounds.size.x/pixelAmountX;

        DestroyAllSurroundings();

        for (int y = 0; y < pixelAmountY; y++)
        {
            for (int x = 0; x < pixelAmountX; x++)
            {
                if (isOccupied[x, y] == true) continue;

                for (int i = 0; i < surroundingTypes.Length; i++)
                {
                    try
                    {
                        if (noiseMap[x, y] < surroundingTypes[i].maxNoise && MapGenerator.noiseMap[x, y] > surroundingTypes[i].minHeight && MapGenerator.noiseMap[x, y] < surroundingTypes[i].maxHeight && UnityEngine.Random.Range(0f, 1f) <= surroundingTypes[i].spawnChance)
                        {
                            GameObject newGO = Instantiate(surroundingTypes[i].references[UnityEngine.Random.Range(0, surroundingTypes[i].references.Length)], new Vector3(
                                pixelSize * x + pixelSize / 2 - plane.bounds.size.x / 2 + UnityEngine.Random.Range(-pixelSize * randomOffsetRange, pixelSize * randomOffsetRange),
                                pixelSize * y + pixelSize / 2 - plane.bounds.size.y / 2 + UnityEngine.Random.Range(-pixelSize * randomOffsetRange, pixelSize * randomOffsetRange), 0),
                                Quaternion.identity, treesParent);
                            newGO.transform.position = new Vector3(newGO.transform.position.x, newGO.transform.position.y, newGO.transform.position.y/10000f);

                            for (int k = 0; k < surroundingTypes[i].sizeY; k++)
                            {
                                if (y + k >= pixelAmountY) break;
                                for (int j = 0; j < surroundingTypes[i].sizeX; j++)
                                {
                                    if (x+j >= pixelAmountX) break;
                                    isOccupied[x + j, y + k] = true;
                                }
                            }
                            if (x + surroundingTypes[i].sizeX >= pixelAmountX) break;
                            else x += surroundingTypes[i].sizeX;
                            //newGO.transform.localScale *= 40 / mapGenerator.resolution;
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                        Debug.Log($"{x}, {y}");
                        goto Error;
                    }
                }
            }
        }
    Error: { }
            
    }

    public void DestroyAllSurroundings()
    {
        if (Application.isPlaying)
        {
            foreach (Transform child in treesParent)
            {
                Destroy(child.gameObject);
            }
        }
        else
        {
            for (int i = treesParent.transform.childCount; i > 0; --i)
                DestroyImmediate(treesParent.transform.GetChild(0).gameObject);
        }
    }

    [System.Serializable]
    public struct SurroundingType
    {
        public string name;
        public GameObject[] references;
        public float minHeight;
        public float maxHeight;
        public float maxNoise;
        public float spawnChance;
        public int sizeX;
        public int sizeY;
    }
}
