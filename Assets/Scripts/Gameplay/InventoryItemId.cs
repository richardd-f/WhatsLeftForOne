using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public enum InventoryItemId
    {
        None = 0,
        RedFuse = 1,
        YellowFuse = 2,
        DetachedHandwheel = 3,
        LockingPin = 4,
        RepairedHatchWheel = 5
    }

    public readonly struct ItemMetadata
    {
        public readonly string DisplayName;
        public readonly string Description;
        public readonly string IconKey;
        public readonly Color AccentColor;

        public ItemMetadata(string displayName, string description, string iconKey, Color accentColor)
        {
            DisplayName = displayName;
            Description = description;
            IconKey = iconKey;
            AccentColor = accentColor;
        }
    }

    public static class ItemCatalog
    {
        public static ItemMetadata Get(InventoryItemId id)
        {
            return id switch
            {
                InventoryItemId.RedFuse => new ItemMetadata(
                    "Red Auxiliary Fuse",
                    "Intact industrial cartridge fuse stamped with a red conduit band. Matches the RED socket in the Zone 1 Fuse Box.",
                    "Icon_RedFuse",
                    new Color(0.82f, 0.24f, 0.20f, 1f)),
                InventoryItemId.YellowFuse => new ItemMetadata(
                    "Yellow Auxiliary Fuse",
                    "Intact industrial cartridge fuse stamped with a yellow conduit band. Matches the YELLOW socket in the Zone 1 Fuse Box.",
                    "Icon_YellowFuse",
                    new Color(0.86f, 0.68f, 0.20f, 1f)),
                InventoryItemId.DetachedHandwheel => new ItemMetadata(
                    "Detached Hatch Handwheel",
                    "Heavy cast-iron red-oxide handwheel. Its central slotted bore needs a steel locking pin before it can crank the escape hatch spindle.",
                    "Icon_Handwheel",
                    new Color(0.75f, 0.29f, 0.22f, 1f)),
                InventoryItemId.LockingPin => new ItemMetadata(
                    "Steel Locking Pin",
                    "Machined T-handle shear pin recovered from the red wall toolbox. Locks cleanly into a slotted hatch handwheel bore.",
                    "Icon_LockingPin",
                    new Color(0.78f, 0.80f, 0.76f, 1f)),
                InventoryItemId.RepairedHatchWheel => new ItemMetadata(
                    "Repaired Hatch Wheel",
                    "Assembled watertight hatch handwheel with steel locking pin secured. Ready to mount onto the overhead escape hatch spindle.",
                    "Icon_RepairedWheel",
                    new Color(0.42f, 0.72f, 0.38f, 1f)),
                _ => new ItemMetadata("", "", "", Color.clear)
            };
        }
    }
}
