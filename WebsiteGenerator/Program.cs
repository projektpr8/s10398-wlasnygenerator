using WebsiteGenerator.Services;

namespace WebsiteGenerator;

public static class Program
{
    public static void Main()
    {
        var inputService = new UserInputService();
        var config = inputService.GatherUserInput();

        Console.WriteLine();
        Console.WriteLine("Generowanie projektu...");

        var directoryService = new DirectoryService();
        var projectPath = directoryService.CreateProjectStructure(config);

        var fileGenerator = new FileGeneratorService();
        fileGenerator.GenerateAllFiles(config, projectPath);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✓ Projekt został wygenerowany pomyślnie!");
        Console.WriteLine($"Lokalizacja: {Path.GetFullPath(projectPath)}");
        Console.ResetColor();
    }
}
