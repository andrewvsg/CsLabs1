using System;
using System.IO;

public enum CellType // типы клеток карты
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Position // позиция
{
    public int X;
    public int Y;
}

public struct Cell // клетка
{
    public CellType Type;
}

public struct Player // игрок
{
    public Position playerPos;
    public bool posAvailable; // позиция возможна?
}

public class Map
{
    public Player player;
    public int Width, Height;

    public Cell[,] backupCells;
    public Cell[,] cells;

    public Player backupPlayer;
    public bool backupAvailable;

    public Map(int width, int height) // создание карты
    {
        this.Width = width;
        this.Height = height;

        cells = new Cell[width, height];
        backupCells = new Cell[width, height];

        for (int j = 0; j < height; j++)
        {
            for (int i = 0; i < width; i++)
            {
                cells[i, j].Type = CellType.Ground;
            }
        }

        player.posAvailable = false;
        backupAvailable = false;
    }

    public void SetCell(int x, int y, CellType type) // изменение типа клетки
    {
        if ((x < 0) || (y < 0) || (x >= Width) || (y >= Height))
        {
            Console.WriteLine($"[!] Недопустимое значение для клетки ({x},{y})");
            return;
        }

        cells[x, y].Type = type;
    }

    public void Display() // отображение карты
    {
        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
            {
                if ((i == player.playerPos.X) && (j == player.playerPos.Y) && player.posAvailable)
                {
                    Console.Write("P");
                }
                else
                {
                    switch (cells[i, j].Type)
                    {
                        case CellType.Ground:
                            Console.Write(".");
                            break;

                        case CellType.Wall:
                            Console.Write("#");
                            break;

                        case CellType.Water:
                            Console.Write("W");
                            break;

                        case CellType.Lava:
                            Console.Write("^");
                            break;
                    }
                }
            }

            Console.WriteLine();
        }
    }

    public void PlacePlayer(int x, int y) // размещение игрока
    {
        if ((x < 0) || (y < 0) || (x >= Width) || (y >= Height))
        {
            Console.WriteLine($"[!] Недопустимое значение для позиции игрока ({x},{y})");
            return;
        }

        if (cells[x, y].Type == CellType.Wall)
        {
            Console.WriteLine("[!] Нельзя разместить игрока на стене");
            return;
        }

        player.playerPos.X = x;
        player.playerPos.Y = y;
        player.posAvailable = true;
    }

    public void MovePlayer(int x, int y) // перемещение игрока
    {
        PlacePlayer(x, y);
    }

    public void CreateBackup() // создание резервной копии
    {
        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
            {
                backupCells[i, j] = cells[i, j];
            }
        }

        backupPlayer = player;
        backupAvailable = true;

        Console.WriteLine("[+] Резервная копия создана");
    }

    public void RestoreBackup() // восстановление резервной копии
    {
        if (!backupAvailable)
        {
            Console.WriteLine("[!] Резервная копия не обнаружена!");
            return;
        }

        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
            {
                cells[i, j] = backupCells[i, j];
            }
        }

        player = backupPlayer;

        Console.WriteLine("[+] Резервная копия восстановлена");
    }
}

public class Program
{
    static Map LoadMap(string path) // загрузка карты из файла
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');

        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        Map map = new Map(width, height);

        for (int j = 0; j < height; j++)
        {
            for (int i = 0; i < width; i++)
            {
                char symbol = lines[j + 1][i];

                switch (symbol)
                {
                    case '#':
                        map.SetCell(i, j, CellType.Wall);
                        break;

                    case '.':
                        map.SetCell(i, j, CellType.Ground);
                        break;

                    case 'W':
                        map.SetCell(i, j, CellType.Water);
                        break;

                    case 'P':
                        map.PlacePlayer(i, j);
                        break;

                    case '^':
                        map.SetCell(i, j, CellType.Lava);
                        break;
                }
            }
        }

        return map;
    }

    static void Main()
    {
        Map map;

        if (File.Exists("map.txt"))
        {
            map = LoadMap("map.txt");
        }
        else
        {
            map = new Map(10, 6);
            Console.WriteLine("[!] Файл map.txt не найден, создана пустая карта");
        }

        while (true)
        {
            Console.WriteLine("\n1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Разместить / переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Создать новую карту");
            Console.WriteLine("0 - Выход");

            Console.Write("Выберите команду: ");
            string command = Console.ReadLine();

            switch (command)
            {
                case "1":
                {
                    map.Display();
                    break;
                }

                case "2":
                {
                    Console.Write("Введите X: ");
                    int x = int.Parse(Console.ReadLine());

                    Console.Write("Введите Y: ");
                    int y = int.Parse(Console.ReadLine());

                    Console.WriteLine("0 - Земля");
                    Console.WriteLine("1 - Стена");
                    Console.WriteLine("2 - Вода");
                    Console.WriteLine("3 - Лава");

                    int typeNumber = int.Parse(Console.ReadLine());

                    if ((typeNumber >= 0) && (typeNumber <= 3))
                    {
                        CellType type = (CellType)typeNumber;
                        map.SetCell(x, y, type);
                    }
                    else
                    {
                        Console.WriteLine("[!] Неверный тип клетки");
                    }

                    break;
                }

                case "3":
                {
                    Console.Write("Введите новую координату X: ");
                    int x = int.Parse(Console.ReadLine());

                    Console.Write("Введите новую координату Y: ");
                    int y = int.Parse(Console.ReadLine());

                    map.MovePlayer(x, y);
                    break;
                }

                case "4":
                {
                    map.CreateBackup();
                    break;
                }

                case "5":
                {
                    map.RestoreBackup();
                    break;
                }

                case "6":
                {
                    Console.Write("Введите ширину: ");
                    int width = int.Parse(Console.ReadLine());

                    Console.Write("Введите высоту: ");
                    int height = int.Parse(Console.ReadLine());

                    if ((width > 0) && (height > 0))
                    {
                        map = new Map(width, height);
                        Console.WriteLine("[+] Новая карта создана");
                    }
                    else
                    {
                        Console.WriteLine("[!] Размеры карты должны быть положительными");
                    }

                    break;
                }

                case "0":
                {
                    return;
                }

                default:
                {
                    Console.WriteLine("[!] Неизвестная команда");
                    break;
                }
            }
        }
    }
}
