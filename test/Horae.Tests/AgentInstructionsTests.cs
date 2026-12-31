using Shouldly;

namespace Horae.Tests;

/// <summary>
///     The agent instructions stay small: every <c>AGENTS.md</c> and every file in <c>docs/agents-md-refs/</c> has
///     a size limit, and the <c>AGENTS.md</c> of the root names every reference file.
/// </summary>
[TestFixture(Category = "UnitTest")]
public class AgentInstructionsTests
{
    private const int Limit = 8000;
    private const string Refs = "docs/agents-md-refs";

    private static readonly string[] SkippedFolders = ["bin", "obj", "node_modules"];

    private string _root = null!;

    [SetUp]
    public void CreateRoot() => _root = Directory.CreateTempSubdirectory("horae-instructions-").FullName;

    [TearDown]
    public void DeleteRoot() => Directory.Delete(_root, true);

    [Test]
    public void Problems_ShouldBeEmpty_ForThisRepository() =>
        Problems(RepositoryRoot()).ShouldBeEmpty();

    [Test]
    public void Problems_ShouldNameEveryFileAndTheLimit_WhenFilesAreOverTheLimit()
    {
        Write("AGENTS.md", $"Before X, read `{Refs}/x.md`.".PadRight(Limit + 1, '.'));
        Write("src/Horae/AGENTS.md", new string('.', Limit + 1));
        Write($"{Refs}/x.md", new string('.', Limit + 1));

        var problems = Problems(_root);

        problems.Select(problem => problem.Split(" has ")[0])
            .ShouldBe(["AGENTS.md", $"{Refs}/x.md", "src/Horae/AGENTS.md"]);
        problems.ShouldAllBe(problem => problem.Contains($"{Limit + 1} characters, the limit is {Limit}"));
    }

    [Test]
    public void Problems_ShouldBeEmpty_WhenAFileIsAtTheLimit()
    {
        Write("AGENTS.md", new string('ü', Limit));

        Problems(_root).ShouldBeEmpty();
    }

    [Test]
    public void Problems_ShouldNameTheReferenceFile_WhenAgentsMdDoesNotNameIt()
    {
        Write("AGENTS.md", "No reference here.");
        Write($"{Refs}/api.md", "A rule.");

        Problems(_root).ShouldBe([
            $"AGENTS.md does not name {Refs}/api.md: add \"Before <task>, read `{Refs}/api.md`.\" or delete the file"
        ]);
    }

    [Test]
    public void Problems_ShouldBeEmpty_WhenTheFileIsInAHiddenOrBuildFolder()
    {
        Write(".worktrees/other/AGENTS.md", new string('.', Limit + 1));
        Write("bin/Debug/AGENTS.md", new string('.', Limit + 1));

        Problems(_root).ShouldBeEmpty();
    }

    private static List<string> Problems(string root)
    {
        var agents = Path.Combine(root, "AGENTS.md");
        var text = File.Exists(agents) ? File.ReadAllText(agents) : "";
        var problems = new List<string>();
        foreach (var file in InstructionFiles(root, root))
        {
            var name = Path.GetRelativePath(root, file).Replace('\\', '/');
            var size = File.ReadAllText(file).EnumerateRunes().Count();
            if (size > Limit)
                problems.Add(
                    $"{name} has {size} characters, the limit is {Limit}: remove what the code or a check already " +
                    $"says, or move what only some tasks need to {Refs}/<topic>.md and name it in AGENTS.md");
            if (Path.GetFileName(file) != "AGENTS.md" && !text.Contains(name))
                problems.Add(
                    $"AGENTS.md does not name {name}: add \"Before <task>, read `{name}`.\" or delete the file");
        }

        return problems;
    }

    private static IEnumerable<string> InstructionFiles(string root, string folder)
    {
        var inRefs = $"/{Path.GetRelativePath(root, folder).Replace('\\', '/')}/".Contains($"/{Refs}/");
        foreach (var file in Directory.EnumerateFiles(folder).Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileName(file);
            if (name == "AGENTS.md" || (inRefs && name.EndsWith(".md"))) yield return file;
        }

        foreach (var subfolder in Directory.EnumerateDirectories(folder).Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileName(subfolder);
            if (name.StartsWith('.') || SkippedFolders.Contains(name)) continue;
            foreach (var file in InstructionFiles(root, subfolder)) yield return file;
        }
    }

    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Horae.slnx"))) folder = folder.Parent;
        return folder?.FullName ?? throw new InvalidOperationException("Horae.slnx is in no folder above the tests");
    }

    private void Write(string name, string text)
    {
        var path = Path.Combine(_root, name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
}
