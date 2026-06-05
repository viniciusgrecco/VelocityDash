using UnityEngine;

public class Collectible : MonoBehaviour
{
    Vector3 origin;

    void Start() => origin = transform.position;

    void Update()
    {
        transform.Rotate(0f, 120f * Time.deltaTime, 0f);
        transform.position = origin + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.07f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() == null) return;
        GameManager.Instance?.CollectNormal();
        Destroy(gameObject);
    }
}
