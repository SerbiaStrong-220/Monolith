using Robust.Shared.Serialization;

namespace Content.Shared.VendingMachines
{
    [Serializable, NetSerializable]
    public sealed class VendingMachineEjectMessage : BoundUserInterfaceMessage
    {
        public readonly InventoryType Type;
        public readonly string ID;
        public readonly int? ExpectedPrice; // SS220: require confirmation of the displayed paid quote.
        public VendingMachineEjectMessage(InventoryType type, string id, int? expectedPrice = null) // SS220
        {
            Type = type;
            ID = id;
            ExpectedPrice = expectedPrice; // SS220
        }
    }

    [Serializable, NetSerializable]
    public enum VendingMachineUiKey
    {
        Key,
    }
}
