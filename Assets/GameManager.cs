using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    float elapsed;
    int collected;
    bool ended;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        if (!ended) elapsed += Time.deltaTime;
    }

    public void CollectNormal()
    {
        collected++;
        elapsed = Mathf.Max(0f, elapsed - 3f);
    }

    public void CollectGolden()
    {
        ended = true;
        PlayerPrefs.SetFloat("FinalTime", elapsed);
        PlayerPrefs.SetInt("FinalCollected", collected);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Victoria");
    }

    void OnGUI()
    {
        if (ended) return;
        var hud = new GUIStyle(GUI.skin.label) { fontSize = 22, normal = { textColor = Color.white } };
        GUI.Label(new Rect(20, 20, 340, 36), $"Tempo: {elapsed:F2}s", hud);
        GUI.Label(new Rect(20, 56, 340, 36), $"Coletaveis: {collected}  (bonus -{collected * 3f:F0}s)", hud);
    }
}
