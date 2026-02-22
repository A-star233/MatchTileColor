using UnityEngine;

public class Tile : MonoBehaviour
{
    public int tileID;
    [HideInInspector] public TileManager manager;

    void OnMouseDown()
    {
        if (manager == null)
        {
            Debug.LogError("TileManager not assigned to " + gameObject.name);
            return;
        }
        if (AudioManager.instance != null)
        AudioManager.instance.PlayClick();

        manager.SelectTile(this);
    }
}
