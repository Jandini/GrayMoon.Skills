// Validates the GrayMoon plugin: manifests, skills, and that the skills name only what GrayMoon's MCP contract has.
//
//   dotnet run scripts/validate.cs    check everything; exit 1 on the first problem
//
// A .NET 10 file-based app: no project, no package, no other runtime.
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

var root = FindRoot();
const string ContractFile = "scripts/mcp-contract.json";
string[] names = ["graymoon-changes", "graymoon-ci", "graymoon-feature", "graymoon-merge", "graymoon-operation-recovery", "graymoon-publish", "graymoon-workspace"];
string[] manifests = [".claude-plugin/marketplace.json", ".claude-plugin/plugin.json", "plugin.json"];
string[] portableKeys = ["$schema", "name", "version", "description", "author", "homepage", "repository", "license", "keywords", "extensions"];

// Result fields and values a skill quotes; everything else in backticks that looks like an argument must be one.
string[] notArguments = ["absentRepositories", "acceptedAt", "access", "commit", "coverage", "detail", "elevatable", "mcpContract", "nextAction", "none", "passed", "readOnly", "reason", "repair", "state", "unfinishedRepositories", "unknown", "workspaceRepository"];

// What users say must reach the skill (its description), and the rules agents broke before must stay in it.
(string Skill, string Text)[] phrases =
[
    ("graymoon-workspace", "\"workspace\", \"feature\" and \"workspace feature\""),
    ("graymoon-feature", "\"feature\""),
    ("graymoon-feature", "Never change, build or read it in the main checkouts instead."),
    ("graymoon-operation-recovery", "A retry after a result needs a new key"),
    ("graymoon-operation-recovery", "The same failure twice: ask the user."),
    ("graymoon-changes", "\"commit workspace\""),
    ("graymoon-changes", "never loop over them with git status"),
    ("graymoon-changes", "no refresh, no second push"),
    ("graymoon-publish", "\"push workspace\""),
    ("graymoon-ci", "why a build failed"),
    ("graymoon-merge", "\"wrap the workspace (up)\""),
    ("graymoon-merge", "\"wrap the feature\""),
    ("graymoon-merge", "`gm_merge` with `wrap` true"),
    ("graymoon-merge", "Pass nothing else."),
    ("graymoon-merge", "never only the Workspace repository"),
    ("graymoon-merge", "never wrap part of it with single merges"),
];

try
{
    Check();
    return 0;
}
catch (Exception ex) when (ex is InvalidDataException or IOException or JsonException)
{
    Console.Error.WriteLine("INVALID: " + ex.Message);
    return 1;
}

void Check()
{
    var portable = Load("plugin.json");
    var claude = Load(".claude-plugin/plugin.json");
    var marketplace = Load(".claude-plugin/marketplace.json");

    // Agent Plugins 1.0 (https://agent-plugins.org): a closed schema, so what is GrayMoon's own goes under "extensions".
    Require((string?)portable["$schema"] == "https://agent-plugins.org/schemas/1.0.0/plugin.schema.json", "Unsupported plugin schema");
    var extra = portable.Select(p => p.Key).Except(portableKeys).ToList();
    Require(extra.Count == 0, $"plugin.json has keys the Agent Plugins schema refuses: {string.Join(", ", extra)}");
    Require((string?)portable["name"] == "graymoon" && (string?)claude["name"] == "graymoon", "Plugin names do not match");
    var version = (string?)portable["version"] ?? "";
    Require(Regex.IsMatch(version, @"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$"), "plugin.json version is not MAJOR.MINOR.PATCH");
    Require((string?)claude["version"] == version, ".claude-plugin/plugin.json version differs from plugin.json");
    // The list is written before the tag: its first row is this release.
    var released = Regex.Match(File.ReadAllText(Full("README.md"), Encoding.UTF8).ReplaceLineEndings("\n"), @"^## Releases\n(?:(?!## )[^\n]*\n)*?\|[-|]+\|\n\| (?<version>[^ |]+) \| [^|\n]*\S[^|\n]* \|\n", RegexOptions.Multiline).Groups["version"].Value;
    Require(released == version, $"README.md: the releases start with {(released.Length > 0 ? released : "no version")}, but plugin.json has {version}");
    var plugins = marketplace["plugins"] as JsonArray;
    Require((string?)marketplace["name"] == "graymoon-skills" && plugins?.Count == 1, "Unexpected marketplace");
    var entry = plugins![0]!;
    Require((string?)entry["name"] == "graymoon" && (string?)entry["source"] == "./", "Marketplace source must refer to the plugin root");
    Require(entry["version"] is null, "The marketplace entry repeats the version; plugin.json has it");

    var contract = Load(ContractFile);
    var contractVersion = (int?)contract["version"] ?? 0;
    Require(contractVersion >= 1, $"{ContractFile} has no version");
    Require((int?)portable["extensions"]?["io.graymoon"]?["mcpContract"] == contractVersion, $"plugin.json mcpContract differs from {ContractFile}");
    var tools = contract["tools"] as JsonObject ?? throw new InvalidDataException($"{ContractFile} has no tools");
    var arguments = tools.SelectMany(t => t.Value!.AsArray().Select(a => (string)a!)).ToHashSet(StringComparer.Ordinal);

    var actual = Directory.GetDirectories(Full("skills")).Select(d => Path.GetFileName(d)!).Order(StringComparer.Ordinal).ToList();
    Require(actual.SequenceEqual(names), $"Wrong skills: {string.Join(", ", actual)}");
    var files = Directory.GetFiles(Full("skills"), "*", SearchOption.AllDirectories);
    Require(files.All(f => Path.GetFileName(f) == "SKILL.md"), "skills/ holds something other than SKILL.md files");
    foreach (var path in manifests.Append(ContractFile))
        Require(!File.ReadAllBytes(Full(path)).Contains((byte)'\r'), $"{path} has CR line endings");

    var texts = names.ToDictionary(n => n, n => File.ReadAllText(Full($"skills/{n}/SKILL.md"), Encoding.UTF8));
    foreach (var (name, text) in texts)
    {
        var front = Regex.Match(text, @"\A---\nname: (?<name>[a-z0-9-]+)\ndescription: (?<description>[^\n]+)\n---\n");
        Require(front.Success, $"{name}: the frontmatter is not name and description");
        Require(front.Groups["name"].Value == name, $"{name}: wrong name in the frontmatter");
        Require(front.Groups["description"].Length is >= 40 and <= 400, $"{name}: the description is not 40 to 400 characters");
        Require(!text.Contains('\r'), $"{name} has CR line endings");
        Require(text.All(c => c < 128), $"{name} has a non-ASCII character");
        // About 4 characters a token: a skill stays a short guide.
        Require(text.Length <= 2000, $"{name} has {text.Length} characters; the limit is 2000");
        Require(!Regex.IsMatch(text, "gmcp_|Bearer [A-Za-z0-9]|[A-Za-z0-9+/]{40,}"), $"{name} holds something that looks like a secret");

        foreach (Match tool in Regex.Matches(text, @"\bgm_[a-z_]+\b"))
            Require(tools.ContainsKey(tool.Value), $"{name}: {tool.Value} is not a tool of MCP contract {contractVersion}");
        foreach (Match argument in Regex.Matches(text, "`([a-z][A-Za-z0-9]*)(?:: [^`]*)?`"))
            Require(arguments.Contains(argument.Groups[1].Value) || notArguments.Contains(argument.Groups[1].Value),
                $"{name}: {argument.Value} is not an argument of any tool in MCP contract {contractVersion}");
    }

    foreach (var (skill, text) in phrases)
        Require(texts[skill].Contains(text, StringComparison.Ordinal), $"{skill} no longer says: {text}");
    Require(texts["graymoon-workspace"].Contains($"`mcpContract` {contractVersion},", StringComparison.Ordinal), $"graymoon-workspace does not name mcpContract {contractVersion}");

    Console.WriteLine($"Valid: graymoon {version}, MCP contract {contractVersion}, {names.Length} skills");
}

JsonObject Load(string path) =>
    JsonNode.Parse(File.ReadAllText(Full(path), Encoding.UTF8)) as JsonObject ?? throw new InvalidDataException($"{path} is not a JSON object");

string Full(string relative) => Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar));

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidDataException(message);
}

static string FindRoot()
{
    var dir = new DirectoryInfo(Environment.CurrentDirectory);
    while (dir is not null && !(File.Exists(Path.Combine(dir.FullName, "plugin.json")) && Directory.Exists(Path.Combine(dir.FullName, "skills"))))
        dir = dir.Parent;
    return dir?.FullName ?? throw new InvalidDataException("Run from inside the GrayMoon.Skills repository.");
}
