using System.Text;
using WebsiteGenerator.Models;

namespace WebsiteGenerator.Templates;

public static class HtmlTemplate
{
    /// <param name="relativeRoot">"./" dla index.html, "../" dla stron w pages/</param>
    public static string BuildPage(ProjectConfig config, string pageTitle, string pageHeading, string relativeRoot)
    {
        var sb = new StringBuilder();

        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine($"<html lang=\"{Escape(config.Language)}\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");

        if (!string.IsNullOrWhiteSpace(config.Description))
            sb.AppendLine($"  <meta name=\"description\" content=\"{Escape(config.Description)}\">");

        if (!string.IsNullOrWhiteSpace(config.Author))
            sb.AppendLine($"  <meta name=\"author\" content=\"{Escape(config.Author)}\">");

        if (!string.IsNullOrWhiteSpace(config.Keywords))
            sb.AppendLine($"  <meta name=\"keywords\" content=\"{Escape(config.Keywords)}\">");

        sb.AppendLine($"  <title>{Escape(pageTitle)}</title>");

        if (config.IncludeFavicon)
            sb.AppendLine($"  <link rel=\"icon\" href=\"{relativeRoot}favicon.ico\">");

        if (config.IncludeCss)
            sb.AppendLine($"  <link rel=\"stylesheet\" href=\"{relativeRoot}style.css\">");

        sb.AppendLine("</head>");
        sb.AppendLine("<body>");

        sb.AppendLine("  <header class=\"site-header\">");
        sb.AppendLine($"    <div class=\"brand\">{Escape(config.Title)}</div>");
        sb.AppendLine("    <nav class=\"nav\">");
        sb.AppendLine($"      {BuildNav(config, relativeRoot)}");
        sb.AppendLine("    </nav>");
        sb.AppendLine("  </header>");

        if (config.Layout == "sidebar")
        {
            sb.AppendLine("  <div class=\"layout\">");
            sb.AppendLine("    <aside class=\"sidebar\">");
            sb.AppendLine("      <h2>Sidebar</h2>");
            sb.AppendLine("      <p>Tu możesz dodać np. linki, kontakt, widgety.</p>");
            sb.AppendLine("    </aside>");
            sb.AppendLine("    <main class=\"main\">");
            sb.AppendLine($"      <h1>{Escape(pageHeading)}</h1>");
            sb.AppendLine("      <p>To jest przykładowa treść strony wygenerowana automatycznie.</p>");
            sb.AppendLine("      <button id=\"helloBtn\" type=\"button\">Kliknij mnie</button>");
            sb.AppendLine("    </main>");
            sb.AppendLine("  </div>");
        }
        else
        {
            sb.AppendLine("  <main class=\"main\">");
            sb.AppendLine($"    <h1>{Escape(pageHeading)}</h1>");
            sb.AppendLine("    <p>To jest przykładowa treść strony wygenerowana automatycznie.</p>");
            sb.AppendLine("    <button id=\"helloBtn\" type=\"button\">Kliknij mnie</button>");
            sb.AppendLine("  </main>");
        }

        sb.AppendLine("  <footer class=\"site-footer\">");
        sb.AppendLine($"    <small>&copy; {DateTime.Now.Year} {Escape(config.Author)}</small>");
        sb.AppendLine("  </footer>");

        if (config.IncludeJs)
            sb.AppendLine($"  <script src=\"{relativeRoot}script.js\"></script>");

        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

    private static string BuildNav(ProjectConfig config, string relativeRoot)
    {
        var links = new List<string>
        {
            $"<a href=\"{relativeRoot}index.html\">Strona główna</a>"
        };

        foreach (var slug in config.AdditionalPages)
        {
            var label = HumanizeSlug(slug);
            links.Add($"<a href=\"{relativeRoot}pages/{slug}.html\">{Escape(label)}</a>");
        }

        return string.Join(" | ", links);
    }

    private static string HumanizeSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return slug;
        var words = slug.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return string.Join(" ", words.Select(w => w.Length == 0 ? w : char.ToUpper(w[0]) + w[1..]));
    }

    private static string Escape(string? value)
        => System.Net.WebUtility.HtmlEncode(value ?? "");
}
