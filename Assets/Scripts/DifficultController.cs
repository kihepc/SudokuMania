using UnityEngine;
using UnityEngine.SceneManagement;

public class DifficultController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene"); 
    }
}
