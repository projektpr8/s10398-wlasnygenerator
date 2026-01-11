using System.Text;
using WebsiteGenerator.Models;

namespace WebsiteGenerator.Templates;

public static class CssTemplate
{
    public static string BuildCss(ProjectConfig config)
    {
        var (bg, fg, accent, muted) = config.ColorTheme switch
        {
            "ocean" => ("#071a2b", "#e8f1ff", "#3bb5ff", "#9fb6d1"),
            "sunset" => ("#2b0f16", "#fff1f4", "#ff5c7a", "#d3a8b2"),
            "forest" => ("#071f12", "#ecfff4", "#35d07f", "#a9d2bc"),
            _ => ("#0b0c10", "#f5f5f5", "#66fcf1", "#b7b7b7")
        };

        var sb = new StringBuilder();

        sb.AppendLine("/* === Reset === */");
        sb.AppendLine("* { margin: 0; padding: 0; box-sizing: border-box; }");
        sb.AppendLine();
        sb.AppendLine("/* === Variables === */");
        sb.AppendLine(":root {");
        sb.AppendLine($"  --bg: {bg};");
        sb.AppendLine($"  --fg: {fg};");
        sb.AppendLine($"  --accent: {accent};");
        sb.AppendLine($"  --muted: {muted};");
        sb.AppendLine("  --card: rgba(255, 255, 255, 0.06);");
        sb.AppendLine("  --border: rgba(255, 255, 255, 0.12);");
        sb.AppendLine("  --radius: 14px;");
        sb.AppendLine("}");
        sb.AppendLine();
        sb.AppendLine("/* === Base === */");
        sb.AppendLine("body {");
        sb.AppendLine("  font-family: system-ui, -apple-system, Segoe UI, Roboto, Arial, sans-serif;");
        sb.AppendLine("  background: var(--bg);");
        sb.AppendLine("  color: var(--fg);");
        sb.AppendLine("  line-height: 1.5;");
        sb.AppendLine("}");
        sb.AppendLine();
        sb.AppendLine("a { color: var(--accent); text-decoration: none; }");
        sb.AppendLine("a:hover { text-decoration: underline; }");
        sb.AppendLine();
        sb.AppendLine("/* === Header === */");
        sb.AppendLine(".site-header {");
        sb.AppendLine("  display: flex;");
        sb.AppendLine("  justify-content: space-between;");
        sb.AppendLine("  align-items: center;");
        sb.AppendLine("  padding: 16px 20px;");
        sb.AppendLine("  border-bottom: 1px solid var(--border);");
        sb.AppendLine("  position: sticky;");
        sb.AppendLine("  top: 0;");
        sb.AppendLine("  backdrop-filter: blur(10px);");
        sb.AppendLine("  background: rgba(0,0,0,0.25);");
        sb.AppendLine("}");
        sb.AppendLine(".brand { font-weight: 700; letter-spacing: 0.3px; }");
        sb.AppendLine(".nav { color: var(--muted); }");
        sb.AppendLine();
        sb.AppendLine("/* === Layout === */");
        sb.AppendLine(".main { max-width: 980px; margin: 28px auto; padding: 0 20px; }");
        sb.AppendLine(".main h1 { font-size: 32px; margin-bottom: 12px; }");
        sb.AppendLine(".main p { color: var(--muted); margin-bottom: 18px; }");
        sb.AppendLine();
        sb.AppendLine(".layout {");
        sb.AppendLine("  max-width: 980px;");
        sb.AppendLine("  margin: 28px auto;");
        sb.AppendLine("  padding: 0 20px;");
        sb.AppendLine("  display: grid;");
        sb.AppendLine("  grid-template-columns: 260px 1fr;");
        sb.AppendLine("  gap: 18px;");
        sb.AppendLine("}");
        sb.AppendLine(".sidebar {");
        sb.AppendLine("  padding: 16px;");
        sb.AppendLine("  border: 1px solid var(--border);");
        sb.AppendLine("  background: var(--card);");
        sb.AppendLine("  border-radius: var(--radius);");
        sb.AppendLine("}");
        sb.AppendLine(".sidebar h2 { margin-bottom: 10px; font-size: 18px; }");
        sb.AppendLine(".sidebar p { color: var(--muted); }");
        sb.AppendLine();
        sb.AppendLine("button {");
        sb.AppendLine("  padding: 10px 14px;");
        sb.AppendLine("  border-radius: 12px;");
        sb.AppendLine("  border: 1px solid var(--border);");
        sb.AppendLine("  background: var(--card);");
        sb.AppendLine("  color: var(--fg);");
        sb.AppendLine("  cursor: pointer;");
        sb.AppendLine("}");
        sb.AppendLine("button:hover { border-color: var(--accent); }");
        sb.AppendLine();
        sb.AppendLine("/* === Footer === */");
        sb.AppendLine(".site-footer {");
        sb.AppendLine("  max-width: 980px;");
        sb.AppendLine("  margin: 40px auto 24px;");
        sb.AppendLine("  padding: 0 20px;");
        sb.AppendLine("  color: var(--muted);");
        sb.AppendLine("}");
        sb.AppendLine();
        sb.AppendLine("@media (max-width: 820px) {");
        sb.AppendLine("  .layout { grid-template-columns: 1fr; }");
        sb.AppendLine("}");
        return sb.ToString();
    }
}
