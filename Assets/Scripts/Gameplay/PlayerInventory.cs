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
        public InventoryItemId SelectedItem { get; private set; } = InventoryItemId.None;

        public event Action OnInventoryChanged;
        public event Action<InventoryItemId> OnSelectionChanged;

        public bool HasItem(InventoryItemId id)
        {
            return id != InventoryItemId.None && _items.Contains(id);
        }

        public bool CanCombine(InventoryItemId a, InventoryItemId b)
        {
            return (a == InventoryItemId.DetachedHandwheel && b == InventoryItemId.LockingPin) ||
                   (a == InventoryItemId.LockingPin && b == InventoryItemId.DetachedHandwheel);
        }

        public void SelectItem(InventoryItemId id)
        {
            if (id != InventoryItemId.None && !HasItem(id)) return;
            if (SelectedItem == id) return;
            SelectedItem = id;
            OnSelectionChanged?.Invoke(SelectedItem);
        }

        public void SelectSlotIndex(int index)
        {
            if (index < 0 || index >= _items.Count) return;
            InventoryItemId target = _items[index];
            SelectItem(target == SelectedItem ? InventoryItemId.None : target);
        }

        public void CycleSelectedItem(int direction)
        {
            if (_items.Count == 0 || direction == 0) return;
            int step = direction > 0 ? 1 : -1;
            int curIdx = SelectedItem != InventoryItemId.None ? _items.IndexOf(SelectedItem) : -1;
            int nextIdx = curIdx < 0
                ? (step > 0 ? 0 : _items.Count - 1)
                : (curIdx + step + _items.Count) % _items.Count;
            SelectItem(_items[nextIdx]);
        }

        public bool AddItem(InventoryItemId id)
        {
            if (id == InventoryItemId.None || _items.Contains(id) || _items.Count >= 6) return false;
            _items.Add(id);
            bool selChanged = SelectedItem != id;
            SelectedItem = id;
            OnInventoryChanged?.Invoke();
            if (selChanged) OnSelectionChanged?.Invoke(SelectedItem);
            return true;
        }

        public bool RemoveItem(InventoryItemId id)
        {
            if (!_items.Remove(id)) return false;
            bool selChanged = false;
            if (SelectedItem == id)
            {
                SelectedItem = _items.Count > 0 ? _items[0] : InventoryItemId.None;
                selChanged = true;
            }
            OnInventoryChanged?.Invoke();
            if (selChanged) OnSelectionChanged?.Invoke(SelectedItem);
            return true;
        }

        public bool TryCombine(InventoryItemId a, InventoryItemId b, out InventoryItemId result)
        {
            result = InventoryItemId.None;
            if (!CanCombine(a, b) || !HasItem(a) || !HasItem(b)) return false;

            _items.Remove(a);
            _items.Remove(b);
            _items.Add(InventoryItemId.RepairedHatchWheel);
            result = InventoryItemId.RepairedHatchWheel;
            bool selChanged = SelectedItem != result;
            SelectedItem = result;
            OnInventoryChanged?.Invoke();
            if (selChanged) OnSelectionChanged?.Invoke(SelectedItem);
            return true;
        }
    }
}
