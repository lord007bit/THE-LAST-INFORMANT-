// SPDX-License-Identifier: GPL-3.0-or-later
using Godot;
using TheLastInformant.Toolkits;

namespace TheLastInformant.Game.Core;

/// <summary>
/// Minimal Phase 0A bootstrap scene controller verifying Godot 4.8 (.NET 10),
/// built-in Jolt Physics, and the Toolkits assembly link at runtime.
/// </summary>
public partial class Phase0ABoot : Control
{
    /// <inheritdoc />
    public override void _Ready()
    {
        GD.Print($"[THE LAST INFORMANT] Phase 0A Boot OK | Toolkit={ToolkitInfo.PhaseTag}");
        GD.Print($"[THE LAST INFORMANT] Engine={Engine.GetVersionInfo()["string"]} | OS={OS.GetName()}");
    }
}
