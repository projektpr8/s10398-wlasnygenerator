using System.Text.RegularExpressions;
using WebsiteGenerator.Models;

namespace WebsiteGenerator.Services;

public class UserInputService
{
    private static readonly Regex ProjectNameRegex = new("^[a-zA-Z0-9][a-zA-Z0-9-_]{0,62}$");

    public ProjectConfig GatherUserInput()
    {
        Console.WriteLine("=== GENERATOR STRONY INTERNETOWEJ ===\n");

        var config = new ProjectConfig
        {
            ProjectName = AskProjectName("Podaj nazwę projektu (np. moja-strona): "),
            Title = AskNonEmpty("Podaj tytuł strony (tag <title>): "),
            Description = Ask("Podaj opis strony (meta description): "),
            Author = Ask("Podaj autora strony (meta author): "),
            Keywords = Ask("Podaj słowa kluczowe (meta keywords, przecinki): "),
            Language = AskWithDefault("Podaj język strony (np. pl, en): ", "pl")
        };

        Console.WriteLine();

        config.IncludeCss = AskYesNo("Czy dodać plik CSS? (t/n): ");
        config.IncludeJs = AskYesNo("Czy dodać plik JavaScript? (t/n): ");
        config.IncludeFavicon = AskYesNo("Czy dodać favicon? (t/n): ");
        config.IncludeRobotsTxt = AskYesNo("Czy dodać robots.txt? (t/n): ");
        config.IncludeFontsFolder = AskYesNo("Czy dodać folder fonts/? (t/n): ");

        Console.WriteLine();

        config.ColorTheme = AskTheme();
        config.Layout = AskLayout();

        Console.WriteLine();

        if (AskYesNo("Czy stworzyć dodatkowe podstrony? (t/n): "))
        {
            config.AdditionalPages = AskForList("Podaj nazwy podstron (przecinki, np. o-nas,kontakt): ");
        }

        return config;
    }

    private string AskProjectName(string question)
    {
        while (true)
        {
            Console.Write(question);
            var input = (Console.ReadLine() ?? "").Trim();

            if (!ProjectNameRegex.IsMatch(input) || input is "." or "..")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠ Niepoprawna nazwa. Dozwolone: litery/cyfry oraz '-' '_' (bez spacji), max 63 znaki.");
                Console.ResetColor();
                continue;
            }

            return input;
        }
    }

    private string AskNonEmpty(string question)
    {
        while (true)
        {
            Console.Write(question);
            var input = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(input)) return input;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ To pole nie może być puste.");
            Console.ResetColor();
        }
    }

    private string Ask(string question)
    {
        Console.Write(question);
        return (Console.ReadLine() ?? "").Trim();
    }

    private string AskWithDefault(string question, string defaultValue)
    {
        Console.Write(question);
        var input = (Console.ReadLine() ?? "").Trim();
        return string.IsNullOrWhiteSpace(input) ? defaultValue : input;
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

    private List<string> AskForList(string question)
    {
        Console.Write(question);
        var input = (Console.ReadLine() ?? "").Trim();

        var items = input
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(SanitizePageSlug)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (items.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ Nie podano żadnych podstron – pomijam.");
            Console.ResetColor();
        }

        return items;
    }

    private string SanitizePageSlug(string value)
    {
        var slug = value.Trim().Replace(' ', '-');
        slug = Regex.Replace(slug, "[^a-zA-Z0-9-_]", "");
        return slug.ToLowerInvariant();
    }

    private string AskTheme()
    {
        Console.WriteLine("Wybierz szablon kolorystyczny:");
        Console.WriteLine("  1) default");
        Console.WriteLine("  2) ocean");
        Console.WriteLine("  3) sunset");
        Console.WriteLine("  4) forest");
        Console.Write("Wpisz 1-4 (domyślnie 1): ");

        var input = (Console.ReadLine() ?? "").Trim();
        return input switch
        {
            "2" => "ocean",
            "3" => "sunset",
            "4" => "forest",
            _ => "default"
        };
    }

    private string AskLayout()
    {
        Console.WriteLine("Wybierz layout:");
        Console.WriteLine("  1) single (jedna kolumna)");
        Console.WriteLine("  2) sidebar (prosty sidebar)");
        Console.Write("Wpisz 1-2 (domyślnie 1): ");

        var input = (Console.ReadLine() ?? "").Trim();
        return input switch
        {
            "2" => "sidebar",
            _ => "single"
        };
    }
}
