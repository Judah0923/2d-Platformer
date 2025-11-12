using UnityEngine;
using UnityEngine.SceneManagement;
public class lvController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void lvl1()
    {
        SceneManager.LoadScene("lvl1");
    }

    public void lvl2()
    {
        SceneManager.LoadScene("lvl2");
    }

    public void lvl3()
    {
        SceneManager.LoadScene("lvl3");
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
    // Update is called once per frame
  