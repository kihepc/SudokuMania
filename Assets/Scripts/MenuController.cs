using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void SelectDifficult()
    {
        SceneManager.LoadScene("DifficultScene"); 
    }
    
}