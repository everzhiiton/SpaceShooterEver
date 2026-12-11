using UnityEngine;

public class CrossFade : MonoBehaviour
{
    //solución parche para el timepo de pausa
    public void ResetTimeScale() //se llama desde la animación del crossfade
    {
        Time.timeScale = 1f;
    }
}
