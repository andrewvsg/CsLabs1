using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class GameObject
{
    public string Name { get; }
    public char Symbol { get; }
    public int X { get; private set; }
    public int Y { get; private set; }

    public GameObject(string name, char symbol, int x, int y)
    {
        Name = name;
        Symbol = symbol;
        X = x;
        Y = y;
    }

    public void MoveTo(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public class Character : GameObject
{
    public int Health { get; private set; }
    public int MaxHealth { get; }

    public Character(string name, char symbol, int x, int y, int health)
        : base(name, symbol, x, y)
    {
        Health = health;
        MaxHealth = health;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentException("Урон не может быть отрицательным");
        }

        Health = Math.Max(0, Health - damage);
    }

    public void Heal(int count)
    {
        if (count < 0)
        {
            throw new ArgumentException("Количество здоровья не может быть отрицательным");
        }

        if (count > MaxHealth - Health)
        {
            Health = MaxHealth;
        }
        else
        {
            Health += count;
        }
    }
}

public class Player : Character
{
    public int Experience { get; }
    public int Gold { get; }

    public Player(int x, int y) : base("Игрок", 'P', x, y, 100)
    {
        Experience = 0;
        Gold = 0;
    }
}

public class Monster : Character
{
    public int Damage { get; }

    public Monster(int x, int y) : base("Монстр", 'M', x, y, 50)
    {
        Damage = 10;
    }
}

public class Merchant : GameObject
{
    public int Gold { get; private set; }

    public Merchant(int x, int y) : base("Торговец", 'N', x, y)
    {
        Gold = 100;
    }

    public void SetGold(int gold)
    {
        if (gold < 0)
        {
            throw new ArgumentException("Количество золота не может быть отрицательным");
        }

        Gold = gold;
    }
}

public class Chest : GameObject
{
    private readonly List<string> _items = new List<string>();

    public int ItemCount => _items.Count;
    public bool IsOpen { get; private set; }

    public Chest(int x, int y) : base("Сундук", 'C', x, y)
    {
        _items.Add("Меч");
        _items.Add("Камень");
        _items.Add("Факел");
        _items.Add("Зелье");
        _items.Add("Ключ");
    }

    public void Open()
    {
        IsOpen = true;
    }

    public void Close()
    {
        IsOpen = false;
    }
}

public class Door : GameObject
{
    public bool IsOpen { get; private set; }

    public Door(int x, int y) : base("Дверь", 'D', x, y)
    {
    }

    public void Open()
    {
        IsOpen = true;
    }

    public void Close()
    {
        IsOpen = false;
    }
}

public class World
{
    private readonly char[,] _map;

    private readonly List<GameObject> _objects = new List<GameObject>();

    public int Width { get; }
    public int Height { get; }

    public World(string path)
    {
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        if (lines.Length == 0)
        {
            throw new ArgumentException("Файл карты пуст");
        }

        string[] parts = lines[0].Split('|');

        if (parts.Length != 2)
        {
            throw new ArgumentException("Некорректный формат размеров карты");
        }

        if (!int.TryParse(parts[0], out int width) ||
            !int.TryParse(parts[1], out int height))
        {
            throw new ArgumentException("Некорректные размеры карты");
        }

        if (width < 1 || height < 1 || height != lines.Length - 1)
        {
            throw new ArgumentException("Некорректные размеры карты");
        }

        Width = width;
        Height = height;
        _map = new char[Height, Width];

        for (int y = 0; y < Height; y++)
        {
            string line = lines[y + 1];

            if (line.Length != Width)
            {
                throw new ArgumentException("Некорректная ширина строки карты");
            }

            for (int x = 0; x < Width; x++)
            {
                char symbol = line[x];

                if (symbol == '#' || symbol == '.')
                {
                    _map[y, x] = symbol;
                }
                else
                {
                    _map[y, x] = '.';
                    AddObject(symbol, x, y);
                }
            }
        }
    }

    private void AddObject(char symbol, int x, int y)
    {
        switch (symbol)
        {
            case 'P':
                _objects.Add(new Player(x, y));
                break;
            case 'M':
                _objects.Add(new Monster(x, y));
                break;
            case 'N':
                _objects.Add(new Merchant(x, y));
                break;
            case 'C':
                _objects.Add(new Chest(x, y));
                break;
            case 'D':
                _objects.Add(new Door(x, y));
                break;
            default:
                throw new ArgumentException($"Неизвестный символ карты: {symbol}");
        }
    }

    public GameObject? FindObject(int x, int y)
    {
        foreach (GameObject obj in _objects)
        {
            if (obj.X == x && obj.Y == y)
            {
                return obj;
            }
        }

        return null;
    }

    public bool InMap(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    public bool Move(GameObject obj, int x, int y)
    {
        if (!InMap(x, y))
        {
            return false;
        }

        if (_map[y, x] == '#' || FindObject(x, y) != null)
        {
            return false;
        }

        obj.MoveTo(x, y);
        return true;
    }

    public void ShowMap()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                GameObject? obj = FindObject(x, y);

                if (obj != null)
                {
                    Console.Write(obj.Symbol);
                }
                else
                {
                    Console.Write(_map[y, x]);
                }
            }

            Console.WriteLine();
        }
    }
}

internal class Program
{
    private static void Main()
    {
        World world;

        try
        {
            world = new World("world.txt");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"[!] {exception.Message}");
            return;
        }

        Console.WriteLine("[+] Карта загружена");
        world.ShowMap();

        GameObject? selected = null;

        while (true)
        {
            Console.WriteLine("\n1 - Показать карту");
            Console.WriteLine("2 - Выбрать объект");
            Console.WriteLine("3 - Переместить объект");
            Console.WriteLine("4 - Изменить состояние объекта");
            Console.WriteLine("0 - Выход");
            Console.Write("Введите команду: ");

            string? command = Console.ReadLine();

            switch (command)
            {
                case "1":
                    world.ShowMap();
                    break;
                case "2":
                    selected = Select(world);
                    break;
                case "3":
                    if (selected == null)
                    {
                        Console.WriteLine("[!] Сначала выберите объект");
                    }
                    else
                    {
                        Move(world, selected);
                    }
                    break;
                case "4":
                    if (selected == null)
                    {
                        Console.WriteLine("[!] Сначала выберите объект");
                    }
                    else
                    {
                        Edit(selected);
                    }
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

    private static bool ReadNumber(string message, out int number)
    {
        Console.Write(message);

        if (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("[!] Введите целое число");
            return false;
        }

        return true;
    }

    private static GameObject? Select(World world)
    {
        if (!ReadNumber("Введите координату X: ", out int x) ||
            !ReadNumber("Введите координату Y: ", out int y))
        {
            return null;
        }

        if (!world.InMap(x, y))
        {
            Console.WriteLine("[!] Координаты за пределами карты");
            return null;
        }

        GameObject? obj = world.FindObject(x, y);

        if (obj == null)
        {
            Console.WriteLine("[!] Объект не найден");
            return null;
        }

        Console.WriteLine("[+] Объект выбран");
        ShowInfo(obj);
        return obj;
    }

    private static void ShowInfo(GameObject obj)
    {
        Console.WriteLine(obj.Name);
        Console.WriteLine($"Координаты: ({obj.X}, {obj.Y})");

        if (obj is Player)
        {
            Player player = (Player)obj;

            Console.WriteLine($"Здоровье: {player.Health}/{player.MaxHealth}");
            Console.WriteLine($"Опыт: {player.Experience}");
            Console.WriteLine($"Золото: {player.Gold}");
        }
        else if (obj is Monster)
        {
            Monster monster = (Monster)obj;

            Console.WriteLine($"Здоровье: {monster.Health}/{monster.MaxHealth}");
            Console.WriteLine($"Сила атаки: {monster.Damage}");
        }
        else if (obj is Merchant)
        {
            Merchant merchant = (Merchant)obj;

            Console.WriteLine($"Золото: {merchant.Gold}");
        }
        else if (obj is Chest)
        {
            Chest chest = (Chest)obj;

            Console.WriteLine($"Количество предметов: {chest.ItemCount}");
            ShowOpen(chest.IsOpen);
        }
        else if (obj is Door)
        {
            Door door = (Door)obj;

            ShowOpen(door.IsOpen);
        }
    }

    private static void ShowOpen(bool isOpen)
    {
        if (isOpen)
        {
            Console.WriteLine("Открыт: Да");
        }
        else
        {
            Console.WriteLine("Открыт: Нет");
        }
    }

    private static void Move(World world, GameObject obj)
    {
        if (!ReadNumber("Введите новую координату X: ", out int x) ||
            !ReadNumber("Введите новую координату Y: ", out int y))
        {
            return;
        }

        if (!world.Move(obj, x, y))
        {
            Console.WriteLine("[!] Клетка занята или находится за пределами карты");
            return;
        }

        Console.WriteLine("[+] Объект перемещён");
        world.ShowMap();
    }

    private static void Edit(GameObject obj)
    {
        try
        {
            if (obj is Player)
            {
                Player player = (Player)obj;

                Console.WriteLine("1 - Получить урон");
                Console.WriteLine("2 - Восстановить здоровье");
                Console.Write("Введите команду: ");

                string? command = Console.ReadLine();

                if (command == "1")
                {
                    if (!ReadNumber("Введите количество урона: ", out int damage))
                    {
                        return;
                    }

                    player.TakeDamage(damage);
                }
                else if (command == "2")
                {
                    if (!ReadNumber("Введите количество здоровья: ", out int health))
                    {
                        return;
                    }

                    player.Heal(health);
                }
                else
                {
                    Console.WriteLine("[!] Неизвестная команда");
                    return;
                }
            }
            else if (obj is Monster)
            {
                Monster monster = (Monster)obj;

                if (!ReadNumber("Введите количество урона: ", out int damage))
                {
                    return;
                }

                monster.TakeDamage(damage);
            }
            else if (obj is Merchant)
            {
                Merchant merchant = (Merchant)obj;

                if (!ReadNumber("Введите новое количество золота: ", out int gold))
                {
                    return;
                }

                merchant.SetGold(gold);
            }
            else if (obj is Chest)
            {
                Chest chest = (Chest)obj;

                if (chest.IsOpen)
                {
                    chest.Close();
                }
                else
                {
                    chest.Open();
                }
            }
            else if (obj is Door)
            {
                Door door = (Door)obj;

                if (door.IsOpen)
                {
                    door.Close();
                }
                else
                {
                    door.Open();
                }
            }

            Console.WriteLine("[+] Состояние объекта изменено");
            ShowInfo(obj);
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"[!] {exception.Message}");
        }
    }
}
