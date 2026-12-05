using UnityEngine;

public enum ItemType { Ammo, Health, Poison, Coin, Misc }

[CreateAssetMenu(menuName = "Gra/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public ItemType type;
    public int amount = 10;            // ile amunicji / życia dodaje lub zabiera
    public int value = 5;              // wartość (cena) przedmiotu
    public bool addToInventory;        // true: trafia do ekwipunku
    public AudioClip pickupSound;      // dźwięk przy podniesieniu
}
