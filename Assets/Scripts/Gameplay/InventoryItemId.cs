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
        RepairedHatchWheel = 5,
        BlueFuse = 6,
        AuxBusLog = 7,
        UVFlashlight = 8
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
                    "Stamped '30A — MOTOR' on the brass cap. Heavy-duty industrial cartridge fuse.",
                    "Icon_RedFuse",
                    new Color(0.82f, 0.24f, 0.20f, 1f)),
                InventoryItemId.YellowFuse => new ItemMetadata(
                    "Yellow Auxiliary Fuse",
                    "Stamped '20A — RELAY' on the brass cap. Standard industrial cartridge fuse.",
                    "Icon_YellowFuse",
                    new Color(0.86f, 0.68f, 0.20f, 1f)),
                InventoryItemId.BlueFuse => new ItemMetadata(
                    "Blue Auxiliary Fuse",
                    "Stamped '10A — COOLANT' on the brass cap. Standard industrial cartridge fuse.",
                    "Icon_BlueFuse",
                    new Color(0.24f, 0.50f, 0.86f, 1f)),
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
                InventoryItemId.AuxBusLog => new ItemMetadata(
                    "Auxiliary Bus Log",
                    "Maintenance note found in the bunker.",
                    "Icon_PaperNote",
                    new Color(0.84f, 0.78f, 0.62f, 1f)),
                InventoryItemId.UVFlashlight => new ItemMetadata(
                    "UV Flashlight",
                    "Compact ultraviolet inspection torch. Press [F] or Left-Click while holding to toggle beam and reveal invisible ink.",
                    "Icon_UVFlashlight",
                    new Color(0.58f, 0.42f, 0.96f, 1f)),
                _ => new ItemMetadata("", "", "", Color.clear)
            };
        }
    }
}
