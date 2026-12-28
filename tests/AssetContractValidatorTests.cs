// SPDX-License-Identifier: GPL-3.0-or-later
using TheLastInformant.Toolkits.Validation;
using Xunit;

namespace TheLastInformant.Tests;

public sealed class AssetContractValidatorTests
{
    [Fact]
    public void ValidatePaths_IgnoresNonScopedRootsAndFlagsViolationsInScopedRoots()
    {
        var sample = new[]
        {
            "src/Toolkits/CameraDirector/CameraDirector.cs",
            "README.md",
            "assets/characters/hero/chr_arjun_rao/chr_arjun_rao.glb",
            "data/dialogues/sandbox_intro.json",
            "scenes/sandbox/toolkit_sandbox.tscn",
            "assets/BadFolder/Hero.GLB"
        };

        IReadOnlyList<string> errors = AssetContractValidator.ValidatePaths(sample);
        Assert.Single(errors);
        Assert.Contains("assets/BadFolder/Hero.GLB", errors[0]);
    }
}
