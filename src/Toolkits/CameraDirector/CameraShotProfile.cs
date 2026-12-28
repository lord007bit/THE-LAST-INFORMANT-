// SPDX-License-Identifier: GPL-3.0-or-later
namespace TheLastInformant.Toolkits.CameraDirector;

/// <summary>
/// Built-in reusable camera shot profile identifiers.
/// </summary>
public enum CameraShotProfileId
{
    /// <summary>Standard over-shoulder exploration camera.</summary>
    ThirdPerson,
    /// <summary>Tight first-person ADS / surveillance camera.</summary>
    FirstPerson,
    /// <summary>Low-offset tactical cover camera.</summary>
    Cover,
    /// <summary>Wide dynamic vehicle chase camera.</summary>
    VehicleChase,
    /// <summary>Over-shoulder dialogue camera framing speaker A.</summary>
    DialogueShotA,
    /// <summary>Over-shoulder dialogue camera framing speaker B.</summary>
    DialogueShotB,
    /// <summary>Balanced two-shot dialogue framing both participants.</summary>
    DialogueTwoShot
}

/// <summary>
/// Immutable 3D vector value used by pure-C# toolkits without requiring Godot runtime dependencies.
/// </summary>
/// <param name="X">X component in meters.</param>
/// <param name="Y">Y component in meters.</param>
/// <param name="Z">Z component in meters.</param>
public readonly record struct Vec3(float X, float Y, float Z)
{
    /// <summary>Linearly interpolates between two vectors.</summary>
    public static Vec3 Lerp(Vec3 a, Vec3 b, float t) =>
        new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);
}

/// <summary>
/// Describes a reusable camera rig configuration in the priority stack.
/// </summary>
/// <param name="Id">Unique rig identifier.</param>
/// <param name="Profile">Shot profile classification.</param>
/// <param name="Priority">Higher values take active control.</param>
/// <param name="Offset">Local offset relative to target in meters (Y-up, -Z forward).</param>
/// <param name="LookAtOffset">Local look-at target offset in meters.</param>
/// <param name="FieldOfView">Vertical field of view in degrees.</param>
/// <param name="BlendSharpness">Exponential damping speed (higher blends faster).</param>
public sealed record CameraRigEntry(
    string Id,
    CameraShotProfileId Profile,
    int Priority,
    Vec3 Offset,
    Vec3 LookAtOffset,
    float FieldOfView,
    float BlendSharpness = 8.0f);

/// <summary>
/// Current blended output state emitted by <see cref="CameraDirector"/> each frame.
/// </summary>
/// <param name="ActiveRigId">Identifier of the highest-priority active rig.</param>
/// <param name="ActiveProfile">Profile of the active rig.</param>
/// <param name="CurrentOffset">Damped camera offset.</param>
/// <param name="CurrentLookAtOffset">Damped look-at offset.</param>
/// <param name="CurrentFov">Damped vertical field of view in degrees.</param>
public readonly record struct CameraBlendState(
    string ActiveRigId,
    CameraShotProfileId ActiveProfile,
    Vec3 CurrentOffset,
    Vec3 CurrentLookAtOffset,
    float CurrentFov);
