using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public struct ItemStack
{
    // данные стопки
    private readonly string _name;
    private readonly int _count;

    public string Name => _name;
    public int Count => _count;

    public ItemStack(string name, int count)
    {
        if (string.IsNullOrWhiteSpace(name) || count < 1)
        {
            throw new ArgumentException("Некорректные данные стопки");
        }

        _name = name;
        _count = count;
    }

    // объединение одинаковых предметов
    public static ItemStack operator +(ItemStack left, ItemStack right)
    {
        if (left.Name != right.Name)
        {
            throw new InvalidOperationException("Предметы разные");
        }

        if (left.Count > int.MaxValue - right.Count)
        {
            throw new InvalidOperationException("Слишком большое количество предметов");
        }

        return new ItemStack(left.Name, left.Count + right.Count);
    }

    // уменьшение количества предметов
    public static ItemStack operator -(ItemStack stack, int count)
    {
        if (count < 1 || count >= stack.Count)
        {
            throw new InvalidOperationException("Некорректное количество предметов");
        }

        return new ItemStack(stack.Name, stack.Count - count);
    }

    public static bool operator ==(ItemStack left, ItemStack right)
    {
        return left.Name == right.Name && left.Count == right.Count;
    }

    public static bool operator !=(ItemStack left, ItemStack right)
    {
        return !(left == right);
    }

    public override bool Equals(object? obj)
    {
        if (obj is ItemStack stack)
        {
            return this == stack;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public override string ToString()
    {
        return $"{Name} x{Count}";
    }
}

internal class Program
{
    private static readonly List<ItemStack> _stacks = new List<ItemStack>();

    private static void Main()
    {
        LoadStacks();

        while (true)
        {
            Console.WriteLine("\n1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("0 - Выход");
            Console.Write("Введите команду: ");

            string? command = Console.ReadLine();

            switch (command)
            {
                case "1":
                    AddStack();
                    break;
                case "2":
                    Merge();
                    break;
                case "3":
                    Split();
                    break;
                case "4":
                    Compare();
                    break;
                case "5":
                    ShowStacks();
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("[!] Неизвестная команда");
                    break;
            }
        }
    }

    private static void LoadStacks()
    {
        if (!File.Exists("stacks.txt"))
        {
            Console.WriteLine("[!] Файл stacks.txt не найден");
            return;
        }

        string[] lines = File.ReadAllLines("stacks.txt", Encoding.UTF8);

        foreach (string line in lines)
        {
            // разбиваем строку на название и количество
            string[] parts = line.Split('|');

            if (parts.Length != 2)
            {
                Console.WriteLine($"[!] Некорректная строка: {line}");
                continue;
            }

            string name = parts[0].Trim();
            bool success = int.TryParse(parts[1], out int count);

            if (name == "" || !success || count < 1)
            {
                Console.WriteLine($"[!] Некорректная строка: {line}");
                continue;
            }

            _stacks.Add(new ItemStack(name, count));
        }

        Console.WriteLine($"[+] Загружено стопок: {_stacks.Count}");
    }

    private static void AddStack()
    {
        Console.Write("Введите название предмета: ");
        string? name = Console.ReadLine();

        if (name == null || name.Trim() == "")
        {
            Console.WriteLine("[!] Некорректное название предмета");
            return;
        }

        Console.Write("Введите количество: ");
        bool success = int.TryParse(Console.ReadLine(), out int count);

        if (!success || count < 1)
        {
            Console.WriteLine("[!] Некорректное количество предметов");
            return;
        }

        _stacks.Add(new ItemStack(name.Trim(), count));
        Console.WriteLine("[+] Стопка создана");
    }

    private static void ShowStacks()
    {
        if (_stacks.Count == 0)
        {
            Console.WriteLine("[!] Инвентарь пуст");
            return;
        }

        for (int i = 0; i < _stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {_stacks[i]}");
        }
    }

    private static int ReadIndex()
    {
        Console.Write("Введите номер стопки: ");
        bool success = int.TryParse(Console.ReadLine(), out int number);

        if (!success || number < 1 || number > _stacks.Count)
        {
            Console.WriteLine("[!] Стопка не найдена");
            return -1;
        }

        // номер стопки начинается с 1, а индекс с 0
        return number - 1;
    }

    private static void Merge()
    {
        if (_stacks.Count < 2)
        {
            Console.WriteLine("[!] Для объединения нужны две стопки");
            return;
        }

        ShowStacks();

        int first = ReadIndex();
        if (first == -1)
        {
            return;
        }

        int second = ReadIndex();
        if (second == -1)
        {
            return;
        }

        if (first == second)
        {
            Console.WriteLine("[!] Нельзя объединить стопку с самой собой");
            return;
        }

        try
        {
            ItemStack result = _stacks[first] + _stacks[second];

            // заменяем первую стопку и удаляем вторую
            _stacks[first] = result;
            _stacks.RemoveAt(second);

            Console.WriteLine($"[+] Стопки объединены: {result}");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"[!] {exception.Message}");
        }
    }

    private static void Split()
    {
        ShowStacks();
        if (_stacks.Count == 0)
        {
            return;
        }

        int index = ReadIndex();
        if (index == -1)
        {
            return;
        }

        ItemStack stack = _stacks[index];

        Console.Write("Введите количество частей: ");
        bool success = int.TryParse(Console.ReadLine(), out int parts);

        if (!success || parts < 2 || parts > stack.Count)
        {
            Console.WriteLine("[!] Некорректное количество частей");
            return;
        }

        // количество предметов в каждой новой части без остатка
        int count = stack.Count / parts;

        for (int i = 1; i < parts; i++)
        {
            _stacks.Add(new ItemStack(stack.Name, count));
            stack = stack - count;
        }

        // в исходной стопке остаётся одна часть и весь остаток
        _stacks[index] = stack;

        Console.WriteLine("[+] Стопка разделена");
        ShowStacks();
    }

    private static void Compare()
    {
        ShowStacks();
        if (_stacks.Count == 0)
        {
            return;
        }

        int first = ReadIndex();
        if (first == -1)
        {
            return;
        }

        int second = ReadIndex();
        if (second == -1)
        {
            return;
        }

        if (_stacks[first] == _stacks[second])
        {
            Console.WriteLine("[+] Стопки одинаковые");
        }
        else if (_stacks[first] != _stacks[second])
        {
            Console.WriteLine("[+] Стопки разные");
        }
    }
}
