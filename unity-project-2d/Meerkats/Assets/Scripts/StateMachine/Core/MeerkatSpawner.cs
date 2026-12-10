using UnityEngine;

public class MeerkatSpawner : MonoBehaviour
{
    [SerializeField] private GameObject meerkatPrefab;

    [SerializeField, Range(1, 30)]
    [Tooltip("How many meerkats to spawn. The paper's groups were 6 to 19")]
    private int count = 12;

    [SerializeField]
    [Tooltip("Distance between neighbours. Keep it between the foraging close limit (2) and far limit (10), so spacing forces start calm")]
    private float spacing = 3f;

    [SerializeField]
    [Tooltip("Random offset so it doesn't look like a perfect grid")]
    private float jitter = 0.4f;

    [SerializeField] private bool randomRotation = true;
    [SerializeField] private bool spawnOnStart = true;

    private void Start()
    {
        if (spawnOnStart) Spawn();
    }

    // hexagonal layout: every meerkat has about the same distance to its neighbours
    private Vector3 SlotPosition(int i, int cols, int rows)
    {
        int row = i / cols;
        int col = i % cols;
        float rowH = spacing * 0.866f;                       // sqrt(3)/2
        float x = col * spacing + (row % 2 == 1 ? spacing * 0.5f : 0f);
        float y = row * rowH;

        // centre the cluster on the spawner
        float w = (cols - 1) * spacing + spacing * 0.5f;
        float h = (rows - 1) * rowH;
        return transform.position + new Vector3(x - w * 0.5f, y - h * 0.5f, 0f);
    }

    [ContextMenu("Spawn")]
    public void Spawn()
    {
        Clear();
        int cols = Mathf.CeilToInt(Mathf.Sqrt(count));
        int rows = Mathf.CeilToInt(count / (float) cols);

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = SlotPosition(i, cols, rows) + (Vector3) (Random.insideUnitCircle * jitter);
            pos.z = transform.position.z;                    // keep every meerkat on the same z (2D)
            Quaternion rot = randomRotation
                ? Quaternion.Euler(0f, 0f, Random.Range(0f, 360f))
                : Quaternion.identity;

            GameObject go = Instantiate(meerkatPrefab, pos, rot, transform);
            go.name = $"Meerkat {i}";
        }
    }

    [ContextMenu("Clear")]
    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying) Destroy(transform.GetChild(i).gameObject);
            else DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    // preview the layout in the Scene view without playing
    private void OnDrawGizmosSelected()
    {
        int cols = Mathf.CeilToInt(Mathf.Sqrt(count));
        int rows = Mathf.CeilToInt(count / (float) cols);
        Gizmos.color = Color.white;
        for (int i = 0; i < count; i++)
            Gizmos.DrawWireSphere(SlotPosition(i, cols, rows), 0.4f);
    }
}