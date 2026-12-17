using System.Collections.Generic;

Dictionary<string, int> repeated = new Dictionary<string, int>();
repeated.Add("код", 1);
repeated["код"] = 2;

Console.WriteLine($"repeated[\"код\"]: {repeated["код"]}");
Console.WriteLine($"repeated.Count: {repeated.Count}");
Console.WriteLine();

Dictionary<string, int> checkedWords = new Dictionary<string, int>
{
    { "код", 2 }
};

if (checkedWords.TryGetValue("план", out int planCount))
{
    Console.WriteLine($"Найдено: {planCount}");
}
else
{
    Console.WriteLine("Слово не найдено");
}

if (checkedWords.TryGetValue("код", out int codeCount))
{
    Console.WriteLine($"Найдено: {codeCount}");
}
else
{
    Console.WriteLine("Слово не найдено");
}
Console.WriteLine();

string[] words = { "код", "код", "тест" };
HashSet<string> unique = new HashSet<string>(words);

Console.WriteLine($"Всего слов: {words.Length}");
Console.WriteLine($"Разных слов: {unique.Count}");
Console.WriteLine();

Dictionary<string, int> testFrequencies = new Dictionary<string, int>();

AddWord(testFrequencies, "код");
AddWord(testFrequencies, "тест");
AddWord(testFrequencies, "код");

PrintFrequencies(testFrequencies);
Console.WriteLine($"Количество пар: {testFrequencies.Count}");
Console.WriteLine($"Сумма частот: {SumFrequencies(testFrequencies)}");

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
