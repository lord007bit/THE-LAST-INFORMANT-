// SPDX-License-Identifier: GPL-3.0-or-later
using TheLastInformant.Toolkits.CameraDirector;
using Xunit;

namespace TheLastInformant.Tests;

public sealed class CameraDirectorTests
{
    [Fact]
    public void HigherPriorityRig_TakesControlAndBlends()
    {
        var director = new CameraDirector();
        CameraRigEntry cover = CameraDirector.CreatePreset("cover_rig", CameraShotProfileId.Cover, 15);
        director.RegisterRig(cover);

        Assert.Equal("cover_rig", director.CurrentState.ActiveRigId);
        Assert.Equal(CameraShotProfileId.Cover, director.CurrentState.ActiveProfile);

        float initialFov = director.CurrentState.CurrentFov;
        CameraBlendState afterBlend = director.Update(0.25f);
        Assert.True(afterBlend.CurrentFov < initialFov);
    }

    [Fact]
    public void UnregisterRig_FallsBackToLowerPriorityRig()
    {
        var director = new CameraDirector();
        director.RegisterRig(CameraDirector.CreatePreset("dlg_a", CameraShotProfileId.DialogueShotA, 50));
        Assert.Equal("dlg_a", director.CurrentState.ActiveRigId);

        Assert.True(director.UnregisterRig("dlg_a"));
        Assert.Equal("default_third_person", director.CurrentState.ActiveRigId);
    }
}
