using UnityEngine;

public class MeerkatSpawner : MonoBehaviour
{
    [SerializeField] private GameObject meerkatPrefab;

    [SerializeField, Range(1, 30)]
    [Tooltip("How many meerkats to spawn. The paper's groups were 6 to 19")]
    private int count = 12;

    [SerializeField]
    [Tooltip("Meerkats are never closer than this. Keep it above the foraging close limit (2) so they don't start by pushing apart")]
    private float minDistance = 2.5f;

    [SerializeField]
    [Tooltip("Radius of the area they spawn in. Make it big enough: roughly minDistance * sqrt(count) is comfortable")]
    private float spawnRadius = 10f;

    [SerializeField]
    [Tooltip("Fixed seed for repeatable layouts (e.g. for experiments). 0 = different every time")]
    private int seed = 0;

    [SerializeField] private bool randomRotation = true;
    [SerializeField] private bool spawnOnStart = true;

    private void Start()
    {
        if (spawnOnStart) Spawn();
    }

private System.Collections.Generic.List<Vector3> GeneratePositions()
{
    var rng = seed == 0 ? new System.Random() : new System.Random(seed);
    var points = new System.Collections.Generic.List<Vector3>();
    int attempts = 0;

    while (points.Count < count && attempts < count * 200)
    {
        attempts++;
        // uniform random point in a circle
        float ang = (float) (rng.NextDouble() * 2 * System.Math.PI);
        float r = spawnRadius * Mathf.Sqrt((float) rng.NextDouble());
        Vector3 p = transform.position + new Vector3(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, 0f);

        bool ok = true;
        foreach (Vector3 q in points)
            if ((p - q).sqrMagnitude < minDistance * minDistance) { ok = false; break; }

        if (ok) points.Add(p);
    }

    if (points.Count < count)
        Debug.LogWarning($"Only placed {points.Count}/{count} meerkats. Increase spawnRadius or decrease minDistance.");
    return points;
}

    [ContextMenu("Spawn")]
    public void Spawn()
    {
        Clear();
        var positions = GeneratePositions();
        for (int i = 0; i < positions.Count; i++)
        {
            Vector3 pos = positions[i];
            pos.z = transform.position.z;
            Quaternion rot = randomRotation
                ? Quaternion.Euler(0f, 0f, Random.Range(0f, 360f))
                : Quaternion.identity;
            GameObject go = Instantiate(meerkatPrefab, pos, rot, transform);
            go.name = $"Meerkat {i}";
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);   // the spawn area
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


}