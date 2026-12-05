using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    public GameObject[] prefabs;                    // prefaby przedmiotów
    public Collider ground;                         // Plane
    public Vector2 areaSize = new Vector2(40, 40);  // obszar losowania wokół Spawnera
    public Vector2Int countRange = new Vector2Int(8, 15);
    public Vector2Int stackRange = new Vector2Int(1, 3);
    public float clearRadius = 0.6f;

    void Start()
    {
        int n = Random.Range(countRange.x, countRange.y + 1);    // losowa liczba
        for (int i = 0; i < n; i++) SpawnOne();
    }

    void SpawnOne()
    {
        for (int tries = 0; tries < 30; tries++)
        {
            Vector3 p = transform.position + new Vector3(
                Random.Range(-areaSize.x / 2, areaSize.x / 2), 30f,
                Random.Range(-areaSize.y / 2, areaSize.y / 2));

            if (Physics.Raycast(p, Vector3.down, out RaycastHit hit, 100f)
                && hit.collider == ground)                        // tylko na podłożu
            {
                Vector3 pos = hit.point + Vector3.up * 0.5f;
                Vector3 checkPos = hit.point + Vector3.up * (clearRadius + 0.05f);   // kula nad podłożem
                if (Physics.CheckSphere(checkPos, clearRadius, ~0, QueryTriggerInteraction.Ignore)) continue;

                var go = Instantiate(prefabs[Random.Range(0, prefabs.Length)], pos, Quaternion.identity);
                var pickup = go.GetComponent<Pickup>();
                if (pickup) pickup.count = Random.Range(stackRange.x, stackRange.y + 1);
                return;
            }
        }
    }
}
