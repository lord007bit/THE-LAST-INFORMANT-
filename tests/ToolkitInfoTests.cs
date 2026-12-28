// SPDX-License-Identifier: GPL-3.0-or-later
using TheLastInformant.Toolkits;
using Xunit;

namespace TheLastInformant.Tests;

public sealed class ToolkitInfoTests
{
    [Fact]
    public void PhaseTag_IsNonEmpty()
    {
        Assert.False(string.IsNullOrWhiteSpace(ToolkitInfo.PhaseTag));
    }

    [Theory]
    [InlineData("assets/characters/hero/chr_arjun_rao/chr_arjun_rao.glb", true)]
    [InlineData("scenes/core/boot.tscn", true)]
    [InlineData("data/missions/m01_operation_monsoon.json", true)]
    [InlineData("assets/Characters/Hero.glb", false)]
    [InlineData("scenes/core/Main-Menu.tscn", false)]
    [InlineData("data/bad file.json", false)]
    [InlineData("", false)]
    public void IsValidSnakeCasePath_EnforcesContract(string path, bool expected)
    {
        Assert.Equal(expected, ToolkitInfo.IsValidSnakeCasePath(path));
    }
}
