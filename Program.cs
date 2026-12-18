// using System.Collections.Generic;

// Dictionary<string, int> repeated = new Dictionary<string, int>();
// repeated.Add("код", 1);
// repeated["код"] = 2;

// Console.WriteLine($"repeated[\"код\"]: {repeated["код"]}");
// Console.WriteLine($"repeated.Count: {repeated.Count}");
// Console.WriteLine();

// Dictionary<string, int> checkedWords = new Dictionary<string, int>
// {
//     { "код", 2 }
// };

// if (checkedWords.TryGetValue("план", out int planCount))
// {
//     Console.WriteLine($"Найдено: {planCount}");
// }
// else
// {
//     Console.WriteLine("Слово не найдено");
// }

// if (checkedWords.TryGetValue("код", out int codeCount))
// {
//     Console.WriteLine($"Найдено: {codeCount}");
// }
// else
// {
//     Console.WriteLine("Слово не найдено");
// }
// Console.WriteLine();

// string[] words = { "код", "код", "тест" };
// HashSet<string> unique = new HashSet<string>(words);

// Console.WriteLine($"Всего слов: {words.Length}");
// Console.WriteLine($"Разных слов: {unique.Count}");
// Console.WriteLine();

// Dictionary<string, int> testFrequencies = new Dictionary<string, int>();

// AddWord(testFrequencies, "код");
// AddWord(testFrequencies, "тест");
// AddWord(testFrequencies, "код");

// PrintFrequencies(testFrequencies);
// Console.WriteLine($"Количество пар: {testFrequencies.Count}");
// Console.WriteLine($"Сумма частот: {SumFrequencies(testFrequencies)}");

// void PrintFrequencies(Dictionary<string, int> frequencies)
// {
//     if (frequencies.Count == 0)
//     {
//         Console.WriteLine("Нет слов для анализа");
//         return;
//     }

//     foreach (KeyValuePair<string, int> entry in frequencies)
//     {
//         Console.WriteLine($"{entry.Key}: {entry.Value}");
//     }
// }

// void AddWord(Dictionary<string, int> frequencies, string word)
// {
//     if (frequencies.TryGetValue(word, out int count))
//     {
//         frequencies[word] = count + 1;
//     }
//     else
//     {
//         frequencies.Add(word, 1);
//     }
// }

// int SumFrequencies(Dictionary<string, int> frequencies)
// {
//     int sum = 0;
//     foreach (KeyValuePair<string, int> entry in frequencies)
//     {
//         sum += entry.Value;
//     }
//     return sum;
// }

HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

Console.Write("Введите слово для добавления в исключения: ");
string wordToAdd = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Add(wordToAdd))
{
    Console.WriteLine("Исключение добавлено");
}
else
{
    Console.WriteLine("Такое исключение уже есть");
}

Console.Write("Введите слово для удаления из исключений: ");
string wordToRemove = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Remove(wordToRemove))
{
    Console.WriteLine("Исключение удалено");
}
else
{
    Console.WriteLine("Такого исключения нет");
}
Console.WriteLine($"Количество исключений: {excludedWords.Count}");
Console.WriteLine();

Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> frequencies = new Dictionary<string, int>();

foreach (string word in words)
{
    if (!excludedWords.Contains(word))
    {
        AddWord(frequencies, word);
    }
}

int totalWords = words.Length;
int countedWords = SumFrequencies(frequencies);
int skippedWords = totalWords - countedWords;
int uniqueCountedWords = frequencies.Count;

Console.WriteLine();
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine();
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {totalWords}");
Console.WriteLine($"Пропущено слов: {skippedWords}");
Console.WriteLine($"Учтено слов: {countedWords}");
Console.WriteLine($"Разных учтённых слов: {uniqueCountedWords}");
Console.WriteLine();
Console.WriteLine("Частоты слов:");
PrintFrequencies(frequencies);
Console.WriteLine();

Console.Write("Введите слово для поиска: ");
string searchWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (frequencies.TryGetValue(searchWord, out int count))
{
    Console.WriteLine($"Количество вхождений: {count}");
}
else
{
    Console.WriteLine("Слово не найдено");
}

Console.WriteLine();
Console.WriteLine("Самостоятельное задание 2");
Console.Write("Введите вторую строку: ");
string secondText = Console.ReadLine()!;

HashSet<string> commonWords = FindCommonWords(text, secondText);
if (commonWords.Count == 0)
{
    Console.WriteLine("Общих слов нет");
}
else
{
    Console.WriteLine("Общие слова:");
    foreach (string word in commonWords)
    {
        Console.WriteLine(word);
    }
}


void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}

int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;
    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        sum += entry.Value;
    }
    return sum;
}

HashSet<string> FindCommonWords(string firstText, string secondText)
{
    string[] firstWords = firstText.ToLowerInvariant()
        .Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string[] secondWords = secondText.ToLowerInvariant()
        .Split(' ', StringSplitOptions.RemoveEmptyEntries);

    HashSet<string> result = new HashSet<string>(firstWords);
    HashSet<string> secondSet = new HashSet<string>(secondWords);

    result.IntersectWith(secondSet);
    return result;
}
