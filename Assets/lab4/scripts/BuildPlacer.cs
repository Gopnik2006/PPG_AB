using UnityEngine;
using UnityEngine.EventSystems;

public class BuildPlacer : MonoBehaviour
{
    public PlayerController player;
    public Inventory inventory;
    public Camera cam;
    public GameObject[] prefabs;     // np. Cube, Cylinder
    public int[] costs;              // cena w monetach, tyle samo elementów co prefabów
    public float grid = 2f;
    public float groundY = 0f;

    GameObject ghost;
    Renderer ghostRenderer;
    int index;

    void Update()
    {
        if (!player.topDown) { if (ghost) Destroy(ghost); return; }

        if (Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
        if (Input.GetKeyDown(KeyCode.Alpha2) && prefabs.Length > 1) Select(1);
        if (!ghost) Select(index);
        if (EventSystem.current && EventSystem.current.IsPointerOverGameObject()) return;

        // punkt na płaszczyźnie podłoża (nie trafia w już postawione obiekty)
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        var plane = new Plane(Vector3.up, new Vector3(0, groundY, 0));
        if (!plane.Raycast(ray, out float t)) return;
        Vector3 hit = ray.GetPoint(t);

        // przyciągnięcie do siatki
        float h = ghostRenderer.bounds.extents.y;
        Vector3 pos = new Vector3(Mathf.Round(hit.x / grid) * grid, groundY + h,
                                  Mathf.Round(hit.z / grid) * grid);
        ghost.transform.position = pos;

        bool free = !Physics.CheckBox(pos, ghostRenderer.bounds.extents * 0.9f,
                                      Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
        bool canPay = inventory.coins >= costs[index];
        ghostRenderer.material.color = (free && canPay) ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);

        if (Input.GetMouseButtonDown(0) && free && inventory.TrySpend(costs[index]))
            Instantiate(prefabs[index], pos, Quaternion.identity);
    }

    void Select(int i)
    {
        index = i;
        if (ghost) Destroy(ghost);
        ghost = Instantiate(prefabs[index]);
        foreach (var c in ghost.GetComponentsInChildren<Collider>()) Destroy(c);   // podgląd bez kolizji
        ghostRenderer = ghost.GetComponentInChildren<Renderer>();
    }
}
