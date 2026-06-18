using System.Text.RegularExpressions;

namespace ConversorNumerosRomanos.ConsoleApp;

class Program
{
    private const string RomanNumeralPattern = @"^(?=[MDCLXVI]+$)M{0,3}(CM|CD|D?C{0,3})(XC|XL|L?X{0,3})(IX|IV|V?I{0,3})$";
    private static readonly Dictionary<string, int> RomanNumerals = new()
    {
        ["M"] = 1000,
        ["CM"] = 900,
        ["D"] = 500,
        ["CD"] = 400,
        ["C"] = 100,
        ["XC"] = 90,
        ["L"] = 50,
        ["XL"] = 40,
        ["X"] = 10,
        ["IX"] = 9,
        ["V"] = 5,
        ["IV"] = 4,
        ["I"] = 1
    };

    private static void Main(string[] args)
    {
        Console.WriteLine("Conversor de números romanos");
        Console.WriteLine("");
        Console.Write("Digite um número arábico ou um número romano\n> ");
        string? input = Console.ReadLine()?.ToUpperInvariant();
        if (int.TryParse(input, out int value) && value is > 0 and < 4000)
            Console.WriteLine($"\n{value} = {IntToRoman(value)}");
        else if (input is not null && Regex.IsMatch(input, RomanNumeralPattern))
            Console.WriteLine($"\n{input} = {RomanToInt(input)}");
        else
            Console.WriteLine("Número inválido.");
        Console.WriteLine("\nPressione qualquer tecla para continuar…");
        Console.ReadKey();
    }

    private static int RomanToInt(string romanNumeral)
    {
        int value = 0;

        for (int i = 0; i < romanNumeral.Length; i++)
        {
            if (i < romanNumeral.Length - 1)
            {
                string section = romanNumeral[i..(i + 2)];

                if (RomanNumerals.TryGetValue(section, out int sectionValue))
                {
                    value += sectionValue;
                    i++;
                    continue;
                }
            }

            value += RomanNumerals[romanNumeral[i].ToString()];
        }

        return value;
    }

    private static string IntToRoman(int number)
    {
        string romanNumeral = string.Empty;

        foreach (var pair in RomanNumerals)
        {
            while (number - pair.Value >= 0)
            {
                number -= pair.Value;
                romanNumeral += pair.Key;
            }
        }

        return romanNumeral;
    }
}