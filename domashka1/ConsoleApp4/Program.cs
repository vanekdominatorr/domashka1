using System;

class Program
{
    static void Main()
    {
        string inputStr = " иванов иван,петров петр, сидорова Анна, бобров БОРИС ";
        
        // Разделение строки на пары
        string[] pairs = inputStr.Split(',');

        Console.WriteLine("--- Форматирование списка пользователей ---");
        Console.WriteLine($"Исходная строка: \"{inputStr.Trim()}\"");
        Console.WriteLine("Отформатированный список:");

        int count = 1;
        foreach (string pair in pairs)
        {
            string trimmedPair = pair.Trim();
            string[] parts = trimmedPair.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2)
            {
                string lastName = Capitalize(parts[0]);
                string firstName = Capitalize(parts[1]);
                Console.WriteLine($"{count}. {lastName} {firstName}");
                count++;
            }
        }
    }

    static string Capitalize(string word)
    {
        if (string.IsNullOrEmpty(word))
            return word;
        return char.ToUpper(word[0]) + word.Substring(1).ToLower();
    }
}