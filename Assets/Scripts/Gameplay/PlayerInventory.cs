using System;
using System.Collections.Generic;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class PlayerInventory : MonoBehaviour
    {
        private readonly List<InventoryItemId> _items = new List<InventoryItemId>();

        public IReadOnlyList<InventoryItemId> Items => _items;
        public int Count => _items.Count;

        public event Action OnInventoryChanged;

        public bool HasItem(InventoryItemId id)
        {
            return id != InventoryItemId.None && _items.Contains(id);
        }

        public bool AddItem(InventoryItemId id)
        {
            if (id == InventoryItemId.None || _items.Contains(id) || _items.Count >= 6) return false;
            _items.Add(id);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool RemoveItem(InventoryItemId id)
        {
            if (!_items.Remove(id)) return false;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TryCombine(InventoryItemId a, InventoryItemId b, out InventoryItemId result)
        {
            result = InventoryItemId.None;
            bool validPair =
                (a == InventoryItemId.DetachedHandwheel && b == InventoryItemId.LockingPin) ||
                (a == InventoryItemId.LockingPin && b == InventoryItemId.DetachedHandwheel);

            if (!validPair || !HasItem(a) || !HasItem(b)) return false;

            _items.Remove(a);
            _items.Remove(b);
            _items.Add(InventoryItemId.RepairedHatchWheel);
            result = InventoryItemId.RepairedHatchWheel;
            OnInventoryChanged?.Invoke();
            return true;
        }
    }
}
