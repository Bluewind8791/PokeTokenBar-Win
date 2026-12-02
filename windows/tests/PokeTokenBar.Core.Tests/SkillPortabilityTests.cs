using System.Text.RegularExpressions;

namespace PokeTokenBar.Core.Tests;

/// <summary>
/// The fork's agent skills (.claude/skills) are committed and run on any PC that clones the fork.
/// A drive-letter path such as D:\claude\PokeTokenBar works only on the PC that wrote it.
/// </summary>
public class SkillPortabilityTests
{
    private static readonly Regex DriveLetterPath = new(@"\b[A-Za-z]:[\\/]", RegexOptions.Compiled);

    [Fact]
    public void SkillsHaveNoMachineSpecificAbsolutePaths()
    {
        var skills = Path.Combine(Fixtures.RepoRoot(), ".claude", "skills");
        var files = Directory.GetFiles(skills, "SKILL.md", SearchOption.AllDirectories);
        Assert.NotEmpty(files);

        var hits = files
            .SelectMany(f => File.ReadLines(f).Select((line, i) => (f, i, line)))
            .Where(x => DriveLetterPath.IsMatch(x.line))
            .Select(x => $"{Path.GetRelativePath(skills, x.f)}:{x.i + 1}: {x.line.Trim()}")
            .ToList();

        Assert.True(hits.Count == 0, "Use paths relative to the repository root:\n" + string.Join("\n", hits));
    }
}
