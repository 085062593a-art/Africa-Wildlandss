using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadNext()
    {
        int i = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(i + 1);
    }

    public void LoadByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    public void QuitApp(){ Application.Quit(); Debug.Log("Quit"); }
}
