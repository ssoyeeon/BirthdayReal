using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveScene : MonoBehaviour
{
    public void MineScene()
    {
        SceneManager.LoadScene("BMineCreft 1");
    }
    public void StartScene()
    {
        SceneManager.LoadScene("StartScene");
    }
    public void PathPaTu()
    {
        SceneManager.LoadScene("PathPaTu");
    }
}
