using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TileManager : MonoBehaviour
{
    // Stores clicked tiles
    List<Tile> selectedTiles = new List<Tile>();

    // UI Panel
    public GameObject levelCompletePanel;

    // Audio Panel

    [Header("Color Voices")]

    //public AudioSource audioSource;
    public AudioClip redClip;
    public AudioClip blueclip;
    public AudioClip greenClip;
    public AudioClip yellowClip;
    public AudioClip pinkClip;
    public AudioClip purpleClip;
    public AudioClip orangeClip;
    public AudioClip blackClip;
    public AudioClip appleClip;
    
    

    void Start()
    {
        Tile[] tiles = FindObjectsOfType<Tile>(); // yaha se
        foreach (Tile t in tiles)
        {
            t.manager = this;
        } // yaha tak
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    // Called from Tile.cs on tap/click
    public void SelectTile(Tile tile)
    {
        if (selectedTiles.Contains(tile))
            return;

        selectedTiles.Add(tile);
        tile.transform.localScale = Vector3.one * 1.35f;

        if (selectedTiles.Count == 3)
        {
            CheckMatch();
        }
    }

    // Match-3 logic
    void CheckMatch()
    {
        int id = selectedTiles[0].tileID;

        bool isMatch =
            selectedTiles[1].tileID == id &&
            selectedTiles[2].tileID == id;

        if (isMatch)
        {
            PlayColorSound(id);

            foreach (Tile t in selectedTiles)
            {
                if (t != null)
                    Destroy(t.gameObject);
            }

            Invoke(nameof(CheckLevelComplete), 0.2f);
        }
        else
        {
            ResetTiles();
        }

        selectedTiles.Clear();
    }

    // Reset scale if match fails
    void ResetTiles()
    {
        foreach (Tile t in selectedTiles)
        {
            if (t != null)
                t.transform.localScale = Vector3.one;
        }
    }

    void PlayColorSound(int id)
    {
        if (AudioManager.instance == null) return;
        //if (audioSource == null) return;

        switch (id)
        {
            case 0:
                AudioManager.instance.PlaySFX(redClip);
                break;

            case 1:
                AudioManager.instance.PlaySFX(yellowClip);
                break;

            case 2:
                AudioManager.instance.PlaySFX(blueclip);
                break;

            case 3:
                AudioManager.instance.PlaySFX(greenClip);
                break;

            case 4:
                AudioManager.instance.PlaySFX(orangeClip);
                break;
            case 5:
                AudioManager.instance.PlaySFX(pinkClip);
                break;  
            case 6:
                AudioManager.instance.PlaySFX(purpleClip);
                break;
            case 7:
                AudioManager.instance.PlaySFX(blackClip);
                break;
            case 8: AudioManager.instance.PlaySFX(appleClip);
                break;
            
            /*
            case 0:
                audioSource.PlayOneShot(redClip);
                break;

            case 1:
                audioSource.PlayOneShot(yellowClip);
                break;

            case 2:
                audioSource.PlayOneShot(blueclip);
                break;

            case 3:
                audioSource.PlayOneShot(greenClip);
                break;

            case 4:
                audioSource.PlayOneShot(orangeClip);
                break;
            case 5:
                audioSource.PlayOneShot(pinkClip);
                break;  
            case 6:
                audioSource.PlayOneShot(purpleClip);
                break;
            case 7:
                audioSource.PlayOneShot(blackClip);
                break;*/
            
        }
    }

    // Check if all tiles are cleared
    void CheckLevelComplete()
    {
        Tile[] remainingTiles = FindObjectsOfType<Tile>();

        if (remainingTiles.Length == 0 && levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }
    }

    // UI Button → Next Level
    public void NextLevel()
    {
        int index = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(index + 1);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    // UI Button → Shuffle Tiles
    public void ShuffleTiles()
    {
        Tile[] tiles = FindObjectsOfType<Tile>();

        List<Vector3> positions = new List<Vector3>();

        foreach (Tile t in tiles)
        {
            positions.Add(t.transform.position);
        }

        foreach (Tile t in tiles)
        {
            int rand = Random.Range(0, positions.Count);
            t.transform.position = positions[rand];
            positions.RemoveAt(rand);
        }
    }
}
