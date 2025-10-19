using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour   // ← THIS is what was missing
{
    public string SceneName;

    public void LoadScene()
    {
        SceneManager.LoadScene(SceneName);
    }
}
