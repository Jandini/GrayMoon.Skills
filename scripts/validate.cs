// Validates the GrayMoon skills package: manifests, skill frontmatter and graymoon-package.json.
//
//   dotnet run scripts/validate.cs            check everything; exit 1 on the first problem
//   dotnet run scripts/validate.cs -- --write rewrite the file list and hashes of graymoon-package.json, then check
//
// A .NET 10 file-based app: no project, no package, no other runtime. GrayMoon Desktop validates the package again,
// in .NET, before it installs anything; this check only keeps the repository consistent.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

var root = FindRoot();
const string PackageFile = "graymoon-package.json";
string[] names = ["graymoon-changes", "graymoon-ci", "graymoon-feature", "graymoon-merge", "graymoon-operation-recovery", "graymoon-publish", "graymoon-workspace"];
string[] manifests = [".claude-plugin/marketplace.json", ".claude-plugin/plugin.json", "plugin.json"];
string[] portableKeys = ["$schema", "name", "version", "description", "author", "homepage", "repository", "license", "keywords", "extensions"];
var semver = new Regex(@"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$");
var skillName = new Regex(@"^[a-z0-9]+(-[a-z0-9]+)*$");

try
{
    if (args.Contains("--write"))
        WritePackage();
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
    var package = Load(PackageFile);

    // Agent Plugins 1.0 (https://agent-plugins.org): a closed schema, so no client-specific key at the root.
    Require((string?)portable["$schema"] == "https://agent-plugins.org/schemas/1.0.0/plugin.schema.json", "Unsupported plugin schema");
    var extra = portable.Select(p => p.Key).Except(portableKeys).ToList();
    Require(extra.Count == 0, $"plugin.json has keys the Agent Plugins schema refuses: {string.Join(", ", extra)}");
    Require((string?)portable["name"] == "graymoon" && (string?)claude["name"] == "graymoon", "Plugin names do not match");
    var version = (string?)portable["version"] ?? "";
    Require(semver.IsMatch(version), "plugin.json version is not MAJOR.MINOR.PATCH");
    Require((string?)claude["version"] == version, ".claude-plugin/plugin.json version differs from plugin.json");
    var plugins = marketplace["plugins"] as JsonArray;
    Require((string?)marketplace["name"] == "graymoon-skills" && plugins?.Count == 1, "Unexpected marketplace");
    var entry = plugins![0]!;
    Require((string?)entry["name"] == "graymoon" && (string?)entry["source"] == "./", "Marketplace source must refer to the plugin root");
    Require((string?)entry["version"] == version, "Marketplace entry version differs from plugin.json");

    Require((int?)package["schema"] == 1, $"{PackageFile}: unknown schema");
    Require((string?)package["name"] == "graymoon", $"{PackageFile}: wrong name");
    Require((string?)package["version"] == version, $"{PackageFile}: version differs from plugin.json");
    var contract = package["mcpContract"] is JsonValue c && c.TryGetValue<int>(out var n) ? n : 0;
    Require(contract >= 1, $"{PackageFile}: mcpContract must be a positive integer");
    var files = (package["files"] as JsonArray ?? []).Select(f => (Path: (string?)f!["path"] ?? "", Sha: (string?)f["sha256"] ?? "")).ToList();
    Require(files.Select(f => f.Path).SequenceEqual(PackageFiles()), $"{PackageFile}: file list is not current; run with --write");
    foreach (var (path, sha) in files)
    {
        Require(sha == Sha256(path), $"{PackageFile}: hash of {path} is not current; run with --write");
        Require(!File.ReadAllBytes(Full(path)).Contains((byte)'\r'), $"{path} has CR line endings; the package is LF only");
    }

    var actual = Directory.GetDirectories(Full("skills")).Where(d => File.Exists(Path.Combine(d, "SKILL.md"))).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToList();
    Require(actual.SequenceEqual(names), $"Wrong skills: {string.Join(", ", actual)}");
    foreach (var name in names)
    {
        Require(skillName.IsMatch(name) && name.Length <= 64, $"{name} is not a valid Agent Skills name");
        var text = File.ReadAllText(Full($"skills/{name}/SKILL.md"), Encoding.UTF8);
        var match = Regex.Match(text, @"\A---\n(.*?)\n---\n", RegexOptions.Singleline);
        Require(match.Success, $"{name} missing YAML frontmatter");
        var front = match.Groups[1].Value;
        Require(Regex.IsMatch(front, "^name: " + Regex.Escape(name) + "$", RegexOptions.Multiline), $"{name} has wrong name");
        var description = Regex.Match(front, "^description: (.+)$", RegexOptions.Multiline);
        Require(description.Success && description.Groups[1].Value.Length <= 1024, $"{name} missing or too long description");
    }

    Console.WriteLine($"Valid: graymoon {version}, MCP contract {contract}, {files.Count} files, {names.Length} Agent Skills");
}

void WritePackage()
{
    var package = Load(PackageFile);
    package["files"] = new JsonArray(PackageFiles().Select(p => (JsonNode)new JsonObject { ["path"] = p, ["sha256"] = Sha256(p) }).ToArray());
    var text = package.ToJsonString(new JsonSerializerOptions { WriteIndented = true }).Replace("\r\n", "\n") + "\n";
    File.WriteAllBytes(Full(PackageFile), new UTF8Encoding(false).GetBytes(text));
}

// The files GrayMoon distributes, sorted ordinally. Anything else (README, scripts, CI) is not part of the package.
IEnumerable<string> PackageFiles() =>
    manifests.Concat(Directory.GetDirectories(Full("skills"))
            .Where(d => File.Exists(Path.Combine(d, "SKILL.md")))
            .Select(d => $"skills/{Path.GetFileName(d)}/SKILL.md"))
        .Order(StringComparer.Ordinal);

JsonObject Load(string path) =>
    JsonNode.Parse(File.ReadAllText(Full(path), Encoding.UTF8)) as JsonObject ?? throw new InvalidDataException($"{path} is not a JSON object");

string Sha256(string path) => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Full(path))));

string Full(string relative) => Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar));

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidDataException(message);
}

static string FindRoot()
{
    var dir = new DirectoryInfo(Environment.CurrentDirectory);
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "graymoon-package.json")))
        dir = dir.Parent;
    return dir?.FullName ?? throw new InvalidDataException("Run from inside the GrayMoon.Skills repository.");
}
