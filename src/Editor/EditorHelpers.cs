// SPDX-License-Identifier: GPL-3.0-or-later
#if TOOLS
using Godot;

namespace TheLastInformant.Editor;

/// <summary>
/// Lightweight editor helper for tagging directed road-lane waypoints without a heavy GUI node editor.
/// </summary>
[Tool]
public partial class RoadSplineHelper : Node3D
{
    /// <summary>Road class tag written into the exported lane manifest.</summary>
    [Export]
    public string RoadClass { get; set; } = "arterial";

    /// <summary>Lane width in meters.</summary>
    [Export]
    public float LaneWidthMeters { get; set; } = 3.5f;
}

/// <summary>
/// Lightweight editor helper for marking low or high tactical cover edges.
/// </summary>
[Tool]
public partial class CoverEdgeTagger : Node3D
{
    /// <summary>True for crouching low cover; false for standing high cover.</summary>
    [Export]
    public bool IsLowCover { get; set; } = true;
}

/// <summary>
/// Lightweight editor helper for authoring guard/NPC patrol path waypoints.
/// </summary>
[Tool]
public partial class PatrolPathHelper : Node3D
{
    /// <summary>Pause duration in seconds at each waypoint.</summary>
    [Export]
    public float WaitSeconds { get; set; } = 2.5f;
}
#endif
