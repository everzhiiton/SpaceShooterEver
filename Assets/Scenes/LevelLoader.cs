using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public Animator animTransition;
    private string toLevelName;

    public void LoadLevel() //se llama desde la animación del crossfade
    {
        SceneManager.LoadScene(toLevelName);
    }
    
    public void FadeToLevel(string levelName)
    {
        toLevelName = levelName;
        animTransition.SetTrigger("Start");              
    }  
}
