using UnityEngine;

public class GoldenCollectible : MonoBehaviour
{
    Vector3 origin;
    Light glow;

    void Start()
    {
        origin = transform.position;
        glow = gameObject.AddComponent<Light>();
        glow.color     = new Color(1f, 0.82f, 0f);
        glow.intensity = 2f;
        glow.range     = 7f;
    }

    void Update()
    {
        transform.Rotate(0f, 180f * Time.deltaTime, 0f);
        transform.position = origin + Vector3.up * (Mathf.Sin(Time.time * 2f) * 0.12f);
        glow.intensity = 1.8f + Mathf.Sin(Time.time * 4f) * 0.4f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() == null) return;
        GameManager.Instance?.CollectGolden();
        Destroy(gameObject);
    }
}
