/*using UnityEngine;
using UnityEngine.SceneManagement;
public class LEVELLOADING : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }
    public void Level1()
    {
        SceneManager.LoadScene(1);
    }

    public void Level2()
    {
         SceneManager.LoadScene(2);
    }

    public void Level3()
    {
         SceneManager.LoadScene(3);
    }
    public void Level4()
    {
         SceneManager.LoadScene(4);
    }
    public void Level5()
    {
         SceneManager.LoadScene(5);
    }
    public void Level6()
    {
         SceneManager.LoadScene(6);
    }
    public void Level7()
    {
         SceneManager.LoadScene(7);
    }
    public void Level8()
    {
         SceneManager.LoadScene(8);
    }
    
    public void Level9()
    {
         SceneManager.LoadScene(9);
    }

    public void Level10()
    {
         SceneManager.LoadScene(10);
    }
    public void Level11()
    {
         SceneManager.LoadScene(11);
    }

    public void Level12()
    {
         SceneManager.LoadScene(12);
    }

    public void Level13()
    {
         SceneManager.LoadScene(13);
    }

    public void Level14()
    {
         SceneManager.LoadScene(14);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
*/
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoading : MonoBehaviour
{
    public void LoadLevel(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void PlayGame()
    {
        LoadLevel(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
