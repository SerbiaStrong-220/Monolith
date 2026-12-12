using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Nebula.Generation;

/// <summary>
/// One sinusoidal boundary modifier for an SS220 space nebula.
/// </summary>
[Serializable, NetSerializable]
public readonly record struct NebulaWave(float Amplitude, float Frequency, float Phase);
