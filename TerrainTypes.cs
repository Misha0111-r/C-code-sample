using UnityEngine;

public class TerrainTypes
{
    public static readonly TerrainType[] biomes = new TerrainType[]
    {
        new TerrainType("DeepWater", new Color32(80, 145, 191, 255), 0.4f),
        new TerrainType("Water", new Color32(123, 178, 217, 255), 0.5f),
        new TerrainType("DeepWater", new Color32(246, 188, 121, 255), 0.55f),
        new TerrainType("Grass", new Color32(157, 206, 91, 255), 0.85f),
        new TerrainType("Mountains", new Color32(144, 138, 121, 255), 0.95f),
        new TerrainType("Snowy Mountains", new Color32(255, 255, 255, 255), 1f)

    };

    public struct TerrainType
    {
        public readonly string name;
        public readonly Color32 color;
        public readonly float height;

        public TerrainType(string name, Color32 color, float height)
        {
            this.name = name;
            this.color = color;
            this.height = height;
        }
    }
}
