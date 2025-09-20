using System;
using System.Collections.Generic;
using System.Linq;

namespace McpTodoServer.ContainerApp.Helpers;

public static class MonkeyHelper
{
    private static readonly List<Monkey> Monkeys = new()
    {
        new Monkey { Id = 1, Name = "George", Age = 5, Species = "Capuchin" },
        new Monkey { Id = 2, Name = "Bella", Age = 3, Species = "Macaque" },
        new Monkey { Id = 3, Name = "Max", Age = 7, Species = "Howler" }
    };

    private static int RandomAccessCount = 0;

    public static IEnumerable<Monkey> GetAllMonkeys()
    {
        return Monkeys;
    }

    public static Monkey GetRandomMonkey()
    {
        RandomAccessCount++;
        var random = new Random();
        return Monkeys[random.Next(Monkeys.Count)];
    }

    public static Monkey? FindMonkeyByName(string name)
    {
        return Monkeys.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public static int GetRandomAccessCount()
    {
        return RandomAccessCount;
    }
}

public class Monkey
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Species { get; set; } = string.Empty;
}