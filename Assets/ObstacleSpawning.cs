using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    // 13 lanes cobrindo de -36 a +36 (plane de 80 unidades)
    static readonly float[] xLanes   = { -36f,-30f,-24f,-18f,-12f,-6f,0f,6f,12f,18f,24f,30f,36f };
    // posicoes entre as lanes — onde os coletaveis ficam escondidos
    static readonly float[] midLanes = { -33f,-27f,-21f,-15f,-9f,-3f,3f,9f,15f,21f,27f,33f };

    void Start()
    {
        ResizePlane();
        EnsureGameManager();

        Random.InitState(42);
        SpawnObstacles();

        Random.InitState(99);
        SpawnCollectibles();

        Random.InitState(unchecked((int)System.DateTime.Now.Ticks));
        SpawnGoldenCollectible();
    }

    void ResizePlane()
    {
        // Tenta encontrar o chao pelos nomes mais comuns
        GameObject plane = GameObject.Find("Plane")
                        ?? GameObject.Find("Ground")
                        ?? GameObject.Find("Floor")
                        ?? GameObject.Find("Chao");
        if (plane != null)
            plane.transform.localScale = new Vector3(8f, 1f, 60f);
    }

    void EnsureGameManager()
    {
        if (GameManager.Instance == null)
        {
            var go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }
    }

    // ── Obstaculos ────────────────────────────────────────────────────────────
    void SpawnObstacles()
    {
        SpawnZone(-280f, -182f, 14f,  4);  // facil
        SpawnZone(-175f,  -77f, 10f,  7);  // medio
        SpawnZone( -70f,  100f,  7f, 10);  // dificil
        SpawnZone( 107f,  280f,  5f, 11);  // muito dificil
    }

    void SpawnZone(float startZ, float endZ, float spacing, int count)
    {
        count = Mathf.Min(count, xLanes.Length);
        for (float z = startZ; z <= endZ; z += spacing)
        {
            float[] lanes = (float[])xLanes.Clone();
            Shuffle(lanes);
            for (int i = 0; i < count; i++)
                Instantiate(obstaclePrefab, new Vector3(lanes[i], 1f, z), Quaternion.identity);
        }
    }

    // ── Coletaveis normais (ciano, escondidos entre os cubos) ─────────────────
    void SpawnCollectibles()
    {
        for (float z = -272f; z <= 275f; z += 13f)
        {
            int n = Random.Range(1, 3);
            float[] lanes = (float[])midLanes.Clone();
            Shuffle(lanes);
            for (int i = 0; i < n; i++)
                CreateCollectible(new Vector3(lanes[i], 0.3f, z), false);
        }
    }

    // ── Coletavel dourado (aleatorio, zona densa) ─────────────────────────────
    void SpawnGoldenCollectible()
    {
        float z = Random.Range(120f, 265f);
        float x = midLanes[Random.Range(0, midLanes.Length)];
        CreateCollectible(new Vector3(x, 0.3f, z), true);
    }

    // ── Factory ───────────────────────────────────────────────────────────────
    void CreateCollectible(Vector3 pos, bool golden)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = golden ? "GoldenCollectible" : "Collectible";
        go.transform.position   = pos;
        go.transform.localScale = Vector3.one * (golden ? 0.55f : 0.4f);

        // trigger sem fisica propria
        go.GetComponent<Collider>().isTrigger = true;
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity  = false;

        // cor
        var mat = go.GetComponent<Renderer>().material;
        mat.color = golden ? new Color(1f, 0.84f, 0f) : new Color(0f, 0.9f, 1f);

        if (golden) go.AddComponent<GoldenCollectible>();
        else        go.AddComponent<Collectible>();
    }

    void Shuffle(float[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            int j   = Random.Range(i, arr.Length);
            float t = arr[i]; arr[i] = arr[j]; arr[j] = t;
        }
    }
}
