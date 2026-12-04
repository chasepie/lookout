using System.Text.Json;
using System.Xml.Linq;
using ChasePie.Lookout.Core;

namespace ChasePie.Lookout.AppHost.Tests;

/// <summary>
/// The AppHost runs DCP and the dashboard from the Aspire CLI in <c>dotnet-tools.json</c>, which must be the version of the
/// <c>Aspire.Hosting.*</c> packages it's built with. Nothing else ties the two together.
/// </summary>
[TestClass]
public sealed class AspireVersionTests
{
    [TestMethod]
    public void TheAspireCliToolIsTheVersionOfTheHostingPackages()
    {
        var repoRoot = RepoRoot.FindRequired(AppContext.BaseDirectory);

        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Join(repoRoot, "dotnet-tools.json")));
        var cliVersion = manifest.RootElement.GetProperty("tools").GetProperty("aspire.cli").GetProperty("version").GetString();

        var hostingVersions = XDocument.Load(Path.Join(repoRoot, "Directory.Packages.props"))
            .Descendants("PackageVersion")
            .Where(package => ((string?)package.Attribute("Include"))?.StartsWith("Aspire.Hosting.", StringComparison.Ordinal) == true)
            .Select(package => (string?)package.Attribute("Version"))
            .Distinct()
            .ToList();

        Assert.IsNotEmpty(hostingVersions);
        Assert.AreSequenceEqual(new[] { cliVersion }, hostingVersions);
    }
}
