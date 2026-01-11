using WebsiteGenerator.Models;

namespace WebsiteGenerator.Services;

public class DirectoryService
{
    public string CreateProjectStructure(ProjectConfig config)
    {
        var basePath = Directory.GetCurrentDirectory();
        var projectPath = Path.Combine(basePath, config.ProjectName);

        if (Directory.Exists(projectPath))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠ Folder '{config.ProjectName}' już istnieje.");
            Console.ResetColor();

            if (!AskYesNo("Czy nadpisać istniejący folder? (t/n): "))
            {
                var suffix = DateTime.Now.ToString("yyyyMMdd-HHmmss");
                projectPath = Path.Combine(basePath, $"{config.ProjectName}-{suffix}");
                Console.WriteLine($"→ Tworzę nowy folder: {Path.GetFileName(projectPath)}");
            }
            else
            {
                Directory.Delete(projectPath, recursive: true);
            }
        }

        Directory.CreateDirectory(projectPath);
        Console.WriteLine($"✓ Utworzono folder: {Path.GetFileName(projectPath)}/");

        Directory.CreateDirectory(Path.Combine(projectPath, "images"));
        Console.WriteLine("✓ Utworzono folder: images/");

        if (config.IncludeFontsFolder)
        {
            Directory.CreateDirectory(Path.Combine(projectPath, "fonts"));
            Console.WriteLine("✓ Utworzono folder: fonts/");
        }

        if (config.AdditionalPages.Count > 0)
        {
            Directory.CreateDirectory(Path.Combine(projectPath, "pages"));
            Console.WriteLine("✓ Utworzono folder: pages/");
        }

        return projectPath;
    }

    private bool AskYesNo(string question)
    {
        while (true)
        {
            Console.Write(question);
            var input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (input is "t" or "tak" or "y" or "yes") return true;
            if (input is "n" or "nie" or "no") return false;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ Wpisz 't' (tak) albo 'n' (nie).");
            Console.ResetColor();
        }
    }
}
