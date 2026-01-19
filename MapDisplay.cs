using UnityEngine;

public class MapDisplay : MonoBehaviour
{
    public GameObject plane;


    public void DrawMap(Texture2D texture, int resolution)
    {
        Sprite newSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        plane.GetComponent<SpriteRenderer>().sprite = newSprite;
        //plane.GetComponent<SpriteRenderer>().transform.localScale = new Vector3(texture.width / resolution, texture.height / resolution, 1);
        plane.transform.localScale = new Vector3(100 / resolution, 100 / resolution, 1);
    }
}
