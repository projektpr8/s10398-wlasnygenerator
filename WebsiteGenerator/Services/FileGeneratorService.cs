using System.Text;
using WebsiteGenerator.Models;
using WebsiteGenerator.Templates;

namespace WebsiteGenerator.Services;

public class FileGeneratorService
{
    public void GenerateAllFiles(ProjectConfig config, string projectPath)
    {
        GenerateIndexHtml(config, projectPath);

        if (config.IncludeCss)
            GenerateCssFile(config, projectPath);

        if (config.IncludeJs)
            GenerateJsFile(projectPath);

        if (config.IncludeRobotsTxt)
            GenerateRobotsTxt(projectPath);

        if (config.IncludeFavicon)
            GenerateFavicon(projectPath);

        if (config.AdditionalPages.Count > 0)
            GenerateAdditionalPages(config, projectPath);

        GenerateReadme(config, projectPath);
    }

    public void GenerateIndexHtml(ProjectConfig config, string projectPath)
    {
        var html = HtmlTemplate.BuildPage(
            config: config,
            pageTitle: config.Title,
            pageHeading: config.Title,
            relativeRoot: "./"
        );

        WriteUtf8(Path.Combine(projectPath, "index.html"), html);
        Console.WriteLine("✓ Wygenerowano: index.html");
    }

    public void GenerateCssFile(ProjectConfig config, string projectPath)
    {
        var css = CssTemplate.BuildCss(config);
        WriteUtf8(Path.Combine(projectPath, "style.css"), css);
        Console.WriteLine("✓ Wygenerowano: style.css");
    }

    public void GenerateJsFile(string projectPath)
    {
        var js = JsTemplate.BuildJs();
        WriteUtf8(Path.Combine(projectPath, "script.js"), js);
        Console.WriteLine("✓ Wygenerowano: script.js");
    }

    public void GenerateRobotsTxt(string projectPath)
    {
        const string robots = "User-agent: *\nDisallow:\n";
        WriteUtf8(Path.Combine(projectPath, "robots.txt"), robots);
        Console.WriteLine("✓ Wygenerowano: robots.txt");
    }

    public void GenerateAdditionalPages(ProjectConfig config, string projectPath)
    {
        var pagesDir = Path.Combine(projectPath, "pages");
        Directory.CreateDirectory(pagesDir);

        foreach (var slug in config.AdditionalPages)
        {
            var display = HumanizeSlug(slug);
            var title = $"{display} - {config.Title}";
            var heading = display;

            var html = HtmlTemplate.BuildPage(
                config: config,
                pageTitle: title,
                pageHeading: heading,
                relativeRoot: "../"
            );

            var filePath = Path.Combine(pagesDir, $"{slug}.html");
            WriteUtf8(filePath, html);
            Console.WriteLine($"✓ Wygenerowano podstronę: pages/{slug}.html");
        }
    }

    private static string HumanizeSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return slug;
        var words = slug.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var sb = new StringBuilder();
        foreach (var w in words)
        {
            if (w.Length == 0) continue;
            sb.Append(char.ToUpper(w[0]));
            if (w.Length > 1) sb.Append(w[1..]);
            sb.Append(' ');
        }
        return sb.ToString().TrimEnd();
    }

    private static void WriteUtf8(string path, string content)
        => File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

    private static void GenerateFavicon(string projectPath)
    {
        var icoPath = Path.Combine(projectPath, "favicon.ico");
        var bytes = Convert.FromBase64String("AAABAAEAEBAAAAEAIAB0AAAAFgAAAIlQTkcNChoKAAAADUlIRFIAAAAQAAAAEAgGAAAAH/P/YQAAADtJREFUeJxjYBhowAhjaDT9/0+Kxht1jIwMDAwMTJS6gAWXybgAukspdsHAG4ARBqTGxjCIhYEPg4EHAM/aEXB3bEecAAAAAElFTkSuQmCC");
        File.WriteAllBytes(icoPath, bytes);
        Console.WriteLine("✓ Wygenerowano: favicon.ico (placeholder)");
    }

    private static void GenerateReadme(ProjectConfig config, string projectPath)
    {
        var readme = $@"# {config.Title}

Wygenerowane przez **WebsiteGenerator**.

## Uruchomienie lokalne
Otwórz `index.html` w przeglądarce.

## Struktura
- `index.html` – strona główna
- `style.css` – style (opcjonalnie)
- `script.js` – skrypt (opcjonalnie)
- `robots.txt` – robots (opcjonalnie)
- `favicon.ico` – favicon (opcjonalnie)
- `images/` – grafiki
- `fonts/` – fonty (opcjonalnie)
- `pages/` – podstrony (opcjonalnie)
";
        WriteUtf8(Path.Combine(projectPath, "README.md"), readme);
        Console.WriteLine("✓ Wygenerowano: README.md");
    }
}
