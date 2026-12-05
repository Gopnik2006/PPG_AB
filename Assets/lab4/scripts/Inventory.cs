using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int coins;
    public Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();
    public event Action Changed;

    public void Add(ItemData d, int n = 1)
    {
        items.TryGetValue(d, out int c);
        items[d] = c + n;
        Changed?.Invoke();
    }

    public void AddCoins(int n) { coins += n; Changed?.Invoke(); }

    public bool TrySpend(int n)
    {
        if (coins < n) return false;
        coins -= n;
        Changed?.Invoke();
        return true;
    }
}
