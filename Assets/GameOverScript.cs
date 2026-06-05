using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScript : MonoBehaviour
{
    public void Reiniciar()
    {
        SceneManager.LoadScene(1);
    }
}
