using System.Numerics;
using Content.Shared._SS220.Mining.AutoMining; // SS220: mining beams travel with radar blips outside PVS.
using Content.Shared._Mono.Company; // SS220 corporate territory rings
using Robust.Shared.Map;
using Robust.Shared.Localization; // SS220 bluespace-map-blips
using Robust.Shared.Serialization;
using Robust.Shared.Prototypes; // SS220 corporate territory rings

namespace Content.Shared._Mono.Radar;

[Serializable, NetSerializable]
public enum RadarBlipShape
{
    Circle,
    Square,
    GridAlignedBox,
    Triangle,
    Star,
    Diamond,
    Hexagon,
    Arrow,
    Ring,
    NebulaPolygon, // SS220 nebula-radar-visualization
    TerritoryCircle, // SS220 territory-marker
    SuppressionField // SS220 hatched-ftl-zones
}

[Serializable, NetSerializable]
public sealed class GiveBlipsEvent : EntityEventArgs
{
    /// <summary>
    /// Palette of blip configs, basically an int->config map.
    /// </summary>
    public readonly List<BlipConfig> ConfigPalette;

    /// <summary>
    /// Blips are now (position, velocity, scale, color, shape).
    /// </summary>
    public readonly List<BlipNetData> Blips;

    // SS220-begin upstream-missile-radar-vectors
    /// <summary>
    /// Vectors for missile guidance and seeker arcs.
    /// </summary>
    public readonly List<MissileVectorNetData> Missiles;
    // SS220-end

    /// <summary>
    /// Hitscan lines to display on the radar as (start position, end position, thickness, color).
    /// </summary>
    public readonly List<HitscanNetData> HitscanLines;

    public readonly int? RequestedMapId; // SS220 nebula-ftl-map
    public readonly bool NebulaOnly; // SS220 nebula-ftl-map

    public GiveBlipsEvent(
        List<BlipConfig> configPalette,
        List<BlipNetData> blips,
        List<MissileVectorNetData> missiles,
        List<HitscanNetData> hitscans,
        int? requestedMapId = null,
        bool nebulaOnly = false)
    {
        ConfigPalette = configPalette;
        Blips = blips;
        Missiles = missiles;
        HitscanLines = hitscans;
        RequestedMapId = requestedMapId; // SS220 nebula-ftl-map
        NebulaOnly = nebulaOnly; // SS220 nebula-ftl-map
    }
}

[Serializable, NetSerializable]
public sealed class RequestBlipsEvent : EntityEventArgs
{
    public NetEntity Radar;
    public int? RequestedMapId; // SS220 nebula-ftl-map
    public bool NebulaOnly; // SS220 nebula-ftl-map

    public RequestBlipsEvent(NetEntity radar, int? requestedMapId = null, bool nebulaOnly = false)
    {
        Radar = radar;
        RequestedMapId = requestedMapId; // SS220 nebula-ftl-map
        NebulaOnly = nebulaOnly; // SS220 nebula-ftl-map
    }
}

[Serializable, NetSerializable]
public sealed class BlipRemovalEvent : EntityEventArgs
{
    public NetEntity NetBlipUid { get; set; }

    public BlipRemovalEvent(NetEntity netBlipUid)
    {
        NetBlipUid = netBlipUid;
    }
}

[Serializable, NetSerializable]
public record struct BlipNetData
(
    NetEntity Uid,
    NetCoordinates Position,
    Vector2 Vel,
    Angle Rotation,
    ushort ConfigIndex,
    ushort? OnGridConfigIndex,
    LocId? Label = null, // SS220 bluespace-map-blips
    BulkAutoMiningRadarBeam? MiningBeam = null // SS220: grid-relative mining beam target.
);

// SS220 upstream-missile-radar-vectors
[Serializable, NetSerializable]
public record struct MissileVectorNetData(NetEntity Uid, float Range, Angle ScanArc);

[Serializable, NetSerializable]
public record struct HitscanNetData(Vector2 Start, Vector2 End, float Thickness, Color Color);

[Serializable, NetSerializable, DataDefinition]
public partial record struct BlipConfig
{
    [DataField]
    public Box2 Bounds = new Box2(-0.5f, -0.5f, 0.5f, 0.5f);

    [DataField]
    public Color Color = Color.OrangeRed;

    [DataField]
    public RadarBlipShape Shape = RadarBlipShape.Circle;

    // SS220-begin nebula-radar-visualization
    /// <summary>
    /// Optional local-space polygon points for blip shapes that need a custom outline.
    /// </summary>
    [DataField]
    public List<Vector2>? Points = null;

    /// <summary>
    /// When true, <see cref="Points"/> defines the inner boundary; fill is drawn as a
    /// ring between that boundary and <see cref="OuterFillRadius"/> (world-space tiles).
    /// </summary>
    [DataField]
    public bool InvertFill = false;

    /// <summary>
    /// World-space outer radius for ring fill when <see cref="InvertFill"/> is true.
    /// </summary>
    [DataField]
    public float OuterFillRadius = 0f;
    // SS220-end

    // SS220-begin territory-marker
    /// <summary>
    /// Optional outline color for blips that draw a filled shape and a separate border.
    /// </summary>
    [DataField]
    public Color BorderColor = Color.Transparent;

    /// <summary>
    /// Optional localization key for a text label repeated across the territory zone.
    /// </summary>
    [DataField]
    public string? Label = null;
    // SS220-end

    // SS220-begin corporate territory rings
    /// <summary>
    /// Corporation whose name and color decorate the outside of a territory circle.
    /// Included in the radar palette so distant territories do not depend on grid PVS.
    /// </summary>
    [DataField]
    public ProtoId<CompanyPrototype>? CorporateController = null;
    // SS220-end

    [DataField]
    public bool RespectZoom = false;

    [DataField]
    public bool Rotate = false;

    public BlipConfig() { }
}
