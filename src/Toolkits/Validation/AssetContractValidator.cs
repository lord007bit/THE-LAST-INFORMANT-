// SPDX-License-Identifier: GPL-3.0-or-later
namespace TheLastInformant.Toolkits.Validation;

/// <summary>
/// Validates repository-relative paths and asset metadata against <c>docs/ASSET_CONTRACT.md</c>.
/// Usable both from lightweight <c>#if TOOLS</c> editor plugins and headless CI tests.
/// </summary>
public static class AssetContractValidator
{
    private static readonly string[] ScopedRoots = { "assets/", "scenes/", "data/" };

    /// <summary>
    /// Validates a batch of repository-relative paths and returns all violations found.
    /// Non-scoped directories (e.g. <c>src/</c>, <c>tests/</c>, <c>docs/</c>) are ignored.
    /// </summary>
    public static IReadOnlyList<string> ValidatePaths(IEnumerable<string> relativePaths)
    {
        var errors = new List<string>();
        foreach (string rawPath in relativePaths)
        {
            string normalized = rawPath.Replace('\\', '/');
            if (!ScopedRoots.Any(root => normalized.StartsWith(root, StringComparison.Ordinal)))
            {
                continue;
            }

            if (normalized.EndsWith("/.gitkeep", StringComparison.Ordinal))
            {
                continue;
            }

            if (!ToolkitInfo.IsValidSnakeCasePath(normalized))
            {
                errors.Add($"snake_case violation: {normalized}");
            }
        }
        return errors;
    }
}
