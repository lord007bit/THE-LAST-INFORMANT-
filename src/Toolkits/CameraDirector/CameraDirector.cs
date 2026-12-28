// SPDX-License-Identifier: GPL-3.0-or-later
namespace TheLastInformant.Toolkits.CameraDirector;

/// <summary>
/// Deterministic priority-stack camera director with exponential damped blends.
/// Game-agnostic and unit-testable outside Godot.
/// </summary>
public sealed class CameraDirector
{
    private readonly Dictionary<string, CameraRigEntry> _rigs = new(StringComparer.Ordinal);
    private string? _activeRigId;
    private CameraShotProfileId _activeProfile = CameraShotProfileId.ThirdPerson;
    private Vec3 _currentOffset = new(0.8f, 1.8f, 3.8f);
    private Vec3 _currentLookAtOffset = new(0f, 1.4f, -1.0f);
    private float _currentFov = 65.0f;

    /// <summary>
    /// Creates a new <see cref="CameraDirector"/> preloaded with default shot profiles.
    /// </summary>
    public CameraDirector()
    {
        RegisterRig(new CameraRigEntry("default_third_person", CameraShotProfileId.ThirdPerson, 0, new Vec3(0.8f, 1.8f, 3.8f), new Vec3(0f, 1.4f, -1.5f), 65f, 8f));
    }

    /// <summary>
    /// Gets the current blended camera output state.
    /// </summary>
    public CameraBlendState CurrentState => new(
        _activeRigId ?? "default_third_person",
        _activeProfile,
        _currentOffset,
        _currentLookAtOffset,
        _currentFov);

    /// <summary>
    /// Registers or replaces a camera rig entry and immediately re-evaluates the highest priority rig.
    /// </summary>
    public void RegisterRig(CameraRigEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        _rigs[entry.Id] = entry;
        RecomputeActiveRig();
    }

    /// <summary>
    /// Removes a camera rig by identifier and re-evaluates the active rig.
    /// </summary>
    /// <returns><c>true</c> if the rig existed and was removed.</returns>
    public bool UnregisterRig(string id)
    {
        bool removed = _rigs.Remove(id);
        if (removed)
        {
            RecomputeActiveRig();
        }
        return removed;
    }

    /// <summary>
    /// Advances damped camera blending deterministically by <paramref name="deltaSeconds"/>.
    /// </summary>
    public CameraBlendState Update(float deltaSeconds)
    {
        if (deltaSeconds <= 0f || _activeRigId is null || !_rigs.TryGetValue(_activeRigId, out CameraRigEntry? target))
        {
            return CurrentState;
        }

        float alpha = 1.0f - MathF.Exp(-MathF.Max(0.1f, target.BlendSharpness) * deltaSeconds);
        _currentOffset = Vec3.Lerp(_currentOffset, target.Offset, alpha);
        _currentLookAtOffset = Vec3.Lerp(_currentLookAtOffset, target.LookAtOffset, alpha);
        _currentFov += (target.FieldOfView - _currentFov) * alpha;
        return CurrentState;
    }

    /// <summary>
    /// Returns a pre-configured standard rig entry for a given <see cref="CameraShotProfileId"/>.
    /// </summary>
    public static CameraRigEntry CreatePreset(string id, CameraShotProfileId profile, int priority) => profile switch
    {
        CameraShotProfileId.FirstPerson => new CameraRigEntry(id, profile, priority, new Vec3(0f, 1.65f, -0.05f), new Vec3(0f, 1.65f, -5.0f), 72f, 14f),
        CameraShotProfileId.Cover => new CameraRigEntry(id, profile, priority, new Vec3(1.1f, 1.35f, 2.3f), new Vec3(0.4f, 1.25f, -3.0f), 58f, 10f),
        CameraShotProfileId.VehicleChase => new CameraRigEntry(id, profile, priority, new Vec3(0f, 2.8f, 6.8f), new Vec3(0f, 1.1f, -4.0f), 78f, 6f),
        CameraShotProfileId.DialogueShotA => new CameraRigEntry(id, profile, priority, new Vec3(-1.3f, 1.6f, 2.1f), new Vec3(0.2f, 1.55f, -1.0f), 46f, 9f),
        CameraShotProfileId.DialogueShotB => new CameraRigEntry(id, profile, priority, new Vec3(1.3f, 1.6f, -2.1f), new Vec3(-0.2f, 1.55f, 1.0f), 46f, 9f),
        CameraShotProfileId.DialogueTwoShot => new CameraRigEntry(id, profile, priority, new Vec3(3.2f, 1.55f, 0.2f), new Vec3(0f, 1.45f, 0f), 50f, 7f),
        _ => new CameraRigEntry(id, CameraShotProfileId.ThirdPerson, priority, new Vec3(0.8f, 1.8f, 3.8f), new Vec3(0f, 1.4f, -1.5f), 65f, 8f)
    };

    private void RecomputeActiveRig()
    {
        CameraRigEntry? best = null;
        foreach (CameraRigEntry rig in _rigs.Values)
        {
            if (best is null || rig.Priority > best.Priority)
            {
                best = rig;
            }
        }

        if (best is not null)
        {
            _activeRigId = best.Id;
            _activeProfile = best.Profile;
        }
    }
}
