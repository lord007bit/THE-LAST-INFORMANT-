// SPDX-License-Identifier: GPL-3.0-or-later
namespace TheLastInformant.Toolkits;

/// <summary>
/// Provides build metadata for the pure-C# game-agnostic toolkit suite.
/// </summary>
public static class ToolkitInfo
{
    /// <summary>
    /// Gets the current phase identifier of the toolkit assembly.
    /// </summary>
    public const string PhaseTag = "phase_0a_bootstrap";

    /// <summary>
    /// Validates that a repository-relative asset path uses strict lowercase snake_case characters.
    /// </summary>
    /// <param name="relativePath">Path relative to repository root (e.g. <c>assets/models/car_01.glb</c>).</param>
    /// <returns><c>true</c> if the path conforms to lowercase snake_case rules; otherwise <c>false</c>.</returns>
    public static bool IsValidSnakeCasePath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return false;
        }

        foreach (char c in relativePath)
        {
            bool allowed =
                (c >= 'a' && c <= 'z') ||
                (c >= '0' && c <= '9') ||
                c == '_' ||
                c == '.' ||
                c == '/';

            if (!allowed)
            {
                return false;
            }
        }

        return true;
    }
}
