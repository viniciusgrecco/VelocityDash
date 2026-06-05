using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoriaScript : MonoBehaviour
{
    public TextMeshProUGUI statsText;

    void Start()
    {
        float time      = PlayerPrefs.GetFloat("FinalTime", 0f);
        int   collected = PlayerPrefs.GetInt("FinalCollected", 0);

        if (statsText != null)
            statsText.text = $"Tempo: {time:F2}s\n" +
                             $"Coletaveis: {collected}   (bonus -{collected * 3f:F0}s)";
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(1);
    }
}
