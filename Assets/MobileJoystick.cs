using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MobileJoystick : MonoBehaviour
{
    public static Vector2 Direction { get; private set; }

    RectTransform bgRT, handleRT;
    int activeFingerId = -1;
    float radius;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var canvasGO = new GameObject("JoystickCanvas");
        DontDestroyOnLoad(canvasGO);

        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 99;
        canvasGO.AddComponent<CanvasScaler>(); // ConstantPixelSize: canvas units == screen pixels

        float sz = Screen.height * 0.22f;

        var bgGO = new GameObject("JoyBg");
        bgGO.transform.SetParent(canvasGO.transform, false);
        var bgRT = bgGO.AddComponent<RectTransform>();
        bgRT.anchorMin = bgRT.anchorMax = Vector2.zero;
        bgRT.pivot = new Vector2(0.5f, 0.5f);
        bgRT.sizeDelta = new Vector2(sz, sz);
        bgRT.anchoredPosition = new Vector2(sz * 0.8f, sz * 0.8f);
        bgGO.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.28f);

        var handleGO = new GameObject("JoyHandle");
        handleGO.transform.SetParent(bgGO.transform, false);
        var handleRT = handleGO.AddComponent<RectTransform>();
        handleRT.anchorMin = handleRT.anchorMax = new Vector2(0.5f, 0.5f);
        handleRT.pivot = new Vector2(0.5f, 0.5f);
        handleRT.sizeDelta = new Vector2(sz * 0.45f, sz * 0.45f);
        handleRT.anchoredPosition = Vector2.zero;
        handleGO.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.5f);

        var joy = canvasGO.AddComponent<MobileJoystick>();
        joy.bgRT = bgRT;
        joy.handleRT = handleRT;
        joy.radius = sz * 0.38f;

        SceneManager.sceneLoaded += joy.OnSceneLoaded;
        canvasGO.SetActive(SceneManager.GetActiveScene().name == "SampleScene");
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode _)
    {
        Direction = Vector2.zero;
        activeFingerId = -1;
        if (handleRT) handleRT.anchoredPosition = Vector2.zero;
        gameObject.SetActive(scene.name == "SampleScene");
    }

    void Update()
    {
        foreach (var touch in Input.touches)
        {
            // Registra toque na metade esquerda da tela
            if (touch.phase == TouchPhase.Began && activeFingerId == -1
                && touch.position.x < Screen.width * 0.5f)
            {
                activeFingerId = touch.fingerId;
                if (bgRT) bgRT.anchoredPosition = touch.position; // bg aparece onde o dedo tocou
            }

            if (touch.fingerId != activeFingerId) continue;

            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                Direction = Vector2.zero;
                activeFingerId = -1;
                if (handleRT) handleRT.anchoredPosition = Vector2.zero;
            }
            else
            {
                var origin = bgRT ? bgRT.anchoredPosition : Vector2.zero;
                var delta = touch.position - origin;
                var clamped = Vector2.ClampMagnitude(delta, radius);
                Direction = clamped / radius;
                if (handleRT) handleRT.anchoredPosition = clamped;
            }
        }
    }
}
