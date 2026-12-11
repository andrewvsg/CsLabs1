using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

public class Player
{
    // логин нельзя изменить после создания игрока
    private readonly string _login;
    private int _level;
    private int _health;
    private bool _isOnline;

    // свойства игрока
    public string Login => _login;
    public int Level => _level;
    public int Health => _health;
    public bool IsOnline => _isOnline;

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым");
        }

        _login = login;
        _isOnline = isOnline;

        if (!SetStats(level, health))
        {
            throw new ArgumentException("Некорректные характеристики игрока");
        }
    }

    public void Connect()
    {
        _isOnline = true;
    }

    public void Disconnect()
    {
        _isOnline = false;
    }

    public bool SetStats(int level, int health)
    {
        if (level < 1 || health < 0 || health > 100)
        {
            return false;
        }

        _level = level;
        _health = health;
        return true;
    }

    public override string ToString()
    {
        return $"Логин: {_login} | Уровень: {_level} | Здоровье: {_health} | В сети: {_isOnline}";
    }
}

public class GameServer
{
    // список для вывода игроков словарь для поиска по логину
    private readonly List<Player> _players = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>();

    public int PlayerCount => _players.Count;

    private bool AddPlayer(Player player)
    {
        if (_playersByLogin.ContainsKey(player.Login))
        {
            return false;
        }

        // обе коллекции хранят ссылку на один и тот же объект
        _players.Add(player);
        _playersByLogin.Add(player.Login, player);
        return true;
    }

    public bool ConnectPlayer(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return false;
        }

        Player? player = FindPlayer(login);

        if (player == null)
        {
            return AddPlayer(new Player(login, 1, 100, true));
        }

        if (player.IsOnline)
        {
            return false;
        }

        // при повторном подключении сохраняем характеристики игрока
        player.Connect();
        return true;
    }

    public bool DisconnectPlayer(string login)
    {
        Player? player = FindPlayer(login);

        if (player == null || !player.IsOnline)
        {
            return false;
        }

        player.Disconnect();
        return true;
    }

    // последовательный поиск по списку
    public Player? FindInList(string login)
    {
        foreach (Player player in _players)
        {
            if (player.Login == login)
            {
                return player;
            }
        }

        return null;
    }

    // поиск по ключу в словаре
    public Player? FindPlayer(string login)
    {
        if (_playersByLogin.TryGetValue(login, out Player? player))
        {
            return player;
        }

        return null;
    }

    public Player GetPlayer(int index)
    {
        return _players[index];
    }

    public int LoadPlayers(string path)
    {
        string[] lines = File.ReadAllLines(path);
        int count = 0;

        foreach (string line in lines)
        {
            // разделяем строку на логин, уровень, здоровье и статус
            string[] parts = line.Split('|');

            if (parts.Length != 4 || string.IsNullOrWhiteSpace(parts[0]))
            {
                continue;
            }

            // проверяем правильность значений из файла
            if (!int.TryParse(parts[1], out int level) ||
                !int.TryParse(parts[2], out int health) ||
                !bool.TryParse(parts[3], out bool isOnline))
            {
                continue;
            }

            if (level < 1 || health < 0 || health > 100)
            {
                continue;
            }

            Player player = new Player(parts[0], level, health, isOnline);

            if (AddPlayer(player))
            {
                count++;
            }
        }

        return count;
    }
}

internal class Program
{
    private static void Main()
    {
        GameServer server = new GameServer();

        if (File.Exists("players.csv"))
        {
            int count = server.LoadPlayers("players.csv");
            Console.WriteLine($"[+] Загружено игроков: {count}");
        }
        else
        {
            Console.WriteLine("[!] Файл players.csv не найден");
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Показать информацию");
            Console.WriteLine("7 - Сравнить скорость поиска");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");

            string? command = Console.ReadLine();

            if (command == "0" || command == null)
            {
                break;
            }

            if (command == "1")
            {
                if (server.ConnectPlayer(ReadLogin()))
                {
                    Console.WriteLine("[+] Игрок подключен");
                }
                else
                {
                    Console.WriteLine("[!] Логин пустой или игрок уже в сети");
                }
            }
            else if (command == "2")
            {
                if (server.DisconnectPlayer(ReadLogin()))
                {
                    Console.WriteLine("[+] Игрок отключен");
                }
                else
                {
                    Console.WriteLine("[!] Игрок не найден или уже не в сети");
                }
            }
            else if (command == "3")
            {
                for (int i = 0; i < server.PlayerCount; i++)
                {
                    Console.WriteLine(server.GetPlayer(i).ToString());
                }
            }
            else if (command == "4")
            {
                Player? player = server.FindPlayer(ReadLogin());

                if (player != null)
                {
                    Console.WriteLine($"[+] Игрок найден: {player.Login}");
                }
                else
                {
                    Console.WriteLine("[!] Игрок не найден");
                }
            }
            else if (command == "5")
            {
                EditPlayer(server);
            }
            else if (command == "6")
            {
                Player? player = server.FindPlayer(ReadLogin());

                if (player != null)
                {
                    Console.WriteLine(player.ToString());
                }
                else
                {
                    Console.WriteLine("[!] Игрок не найден");
                }
            }
            else if (command == "7")
            {
                TestSearch(server);
            }
            else
            {
                Console.WriteLine("[!] Неизвестная команда");
            }
        }
    }

    private static string ReadLogin()
    {
        Console.Write("Введите логин: ");
        return Console.ReadLine() ?? "";
    }

    private static void EditPlayer(GameServer server)
    {
        Player? player = server.FindPlayer(ReadLogin());

        if (player == null)
        {
            Console.WriteLine("[!] Игрок не найден");
            return;
        }

        Console.Write("Введите новый уровень: ");
        bool levelAvailable = int.TryParse(Console.ReadLine(), out int level);
        Console.Write("Введите новое здоровье: ");
        bool healthAvailable = int.TryParse(Console.ReadLine(), out int health);

        if (levelAvailable && healthAvailable && player.SetStats(level, health))
        {
            Console.WriteLine("[+] Характеристики изменены");
        }
        else
        {
            Console.WriteLine("[!] Некорректные характеристики");
        }
    }

    private static void TestSearch(GameServer server)
    {
        string login = ReadLogin();

        // выполняем оба поиска перед замером времени
        Player? listPlayer = server.FindInList(login);
        Player? dictionaryPlayer = server.FindPlayer(login);

        if (listPlayer == null || dictionaryPlayer == null)
        {
            Console.WriteLine("[!] Игрок не найден");
            return;
        }

        int count = 10000;

        // замеряем время поиска по списку
        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < count; i++)
        {
            listPlayer = server.FindInList(login);
        }

        stopwatch.Stop();
        double listTime = stopwatch.Elapsed.TotalMilliseconds;

        // замеряем время поиска по словарю
        stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < count; i++)
        {
            dictionaryPlayer = server.FindPlayer(login);
        }

        stopwatch.Stop();
        double dictionaryTime = stopwatch.Elapsed.TotalMilliseconds;

        Console.WriteLine("[+] Сравнение скорости поиска завершено");
        Console.WriteLine($"Количество поисков: {count}");
        Console.WriteLine($"Время поиска по списку: {listTime} мс");
        Console.WriteLine($"Время поиска по словарю: {dictionaryTime} мс");

        if (dictionaryTime > 0)
        {
            Console.WriteLine($"Отношение времени списка к времени словаря: {listTime / dictionaryTime:F2}");
        }
    }
}
