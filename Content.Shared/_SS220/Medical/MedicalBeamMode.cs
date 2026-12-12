using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Medical;

[Serializable, NetSerializable]
public enum MedicalBeamMode : byte
{
    Manual,
    Automatic,
}
