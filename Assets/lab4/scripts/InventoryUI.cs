using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public PlayerController player;
    public GameObject panel;        // panel ekwipunku
    public Transform slotParent;    // obiekt z GridLayoutGroup
    public GameObject slotPrefab;   // Image z dzieckiem TMP_Text
    public TMP_Text coinsText;

    public static bool IsOpen;

    void Start()
    {
        IsOpen = false;
        panel.SetActive(false);
        inventory.Changed += Refresh;
        Refresh();
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.I)) return;
        IsOpen = !IsOpen;
        panel.SetActive(IsOpen);
        bool showCursor = IsOpen || player.topDown;
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = showCursor;
    }

    void Refresh()
    {
        foreach (Transform c in slotParent) Destroy(c.gameObject);
        foreach (var kv in inventory.items)
        {
            var slot = Instantiate(slotPrefab, slotParent);
            var img = slot.GetComponent<Image>();
            if (kv.Key.icon) img.sprite = kv.Key.icon;
            slot.GetComponentInChildren<TMP_Text>().text =
                $"{kv.Key.itemName} x{kv.Value}\nwartość: {kv.Key.value * kv.Value}";
        }
        coinsText.text = $"Monety: {inventory.coins}";
    }
}
