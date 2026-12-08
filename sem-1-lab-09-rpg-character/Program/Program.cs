
using System;
using System.IO;

public class Character
{
    // только для чтения переменные
    private readonly string _name;
    private readonly string _characterClass;
    private readonly int _maxHealth;
    private readonly int _strength;
    private readonly int _defense;

    // приватные переменные
    private int _health;
    private int _level;
    private int _experience;
    private int _gold;

    // свойства героя
    public string Name => _name;
    public string CharacterClass => _characterClass;
    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public int Level => _level;
    public int Experience => _experience;
    public int Gold => _gold;
    public int Strength => _strength;
    public int Defense => _defense;

    public Character(string name, string characterClass, int maxHealth,
        int level, int experience, int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым");
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс персонажа не может быть пустым");
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentException("Максимальное здоровье должно быть больше нуля");
        }

        if (level < 1)
        {
            throw new ArgumentException("Уровень должен быть не меньше единицы");
        }

        if (experience < 0 || gold < 0)
        {
            throw new ArgumentException("Опыт и золото не могут быть отрицательными");
        }

        if (strength < 0 || defense < 0)
        {
            throw new ArgumentException("Сила и защита не могут быть отрицательными");
        }

        _name = name;
        _characterClass = characterClass;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _level = level;
        _experience = experience;
        _gold = gold;
        _strength = strength;
        _defense = defense;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            throw new ArgumentException("Урон должен быть больше нуля");
        }

        damage -= _defense;

        if (damage <= 0)
        {
            damage = 0;
        }

        if (damage >= _health)
        {
            _health = 0;
        }
        else
        {
            _health -= damage;
        }
    }

    public void RestoreHealth(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Количество здоровья должно быть больше нуля");
        }

        // ограничение здоровья
        if (amount >= _maxHealth - _health)
        {
            _health = _maxHealth;
        }
        else
        {
            _health += amount;
        }
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Опыт должен быть больше нуля");
        }

        _experience = checked(_experience + amount);
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Золото должно быть больше нуля");
        }

        _gold = checked(_gold + amount);
    }

    public void SpendGold(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Количество золота должно быть больше нуля");
        }

        if (amount > _gold)
        {
            throw new InvalidOperationException("Недостаточно золота");
        }

        _gold -= amount;
    }

    public void LevelUp()
    {
        _level = checked(_level + 1);
    }

    public void ShowInfo()
    {
        Console.WriteLine();
        Console.WriteLine("=== Персонаж ===");
        Console.WriteLine($"Имя: {_name}");
        Console.WriteLine($"Класс: {_characterClass}");
        Console.WriteLine($"Уровень: {_level}");
        Console.WriteLine($"Опыт: {_experience}");
        Console.WriteLine($"Здоровье: {_health}/{_maxHealth}");
        Console.WriteLine($"Золото: {_gold}");
        Console.WriteLine($"Сила: {_strength}");
        Console.WriteLine($"Защита: {_defense}");
        Console.WriteLine("================");
    }
}

class Program
{
    private static void Main()
    {
        Character player;

        // загрузка героя из файла
        try
        {
            string data = File.ReadAllText("character.txt");
            string[] parts = data.Trim().Split('|');

            if (parts.Length != 8)
            {
                throw new FormatException("Неверный формат файла");
            }

            player = new Character(
                parts[0].Trim(),
                parts[1].Trim(),
                int.Parse(parts[2]),
                int.Parse(parts[3]),
                int.Parse(parts[4]),
                int.Parse(parts[5]),
                int.Parse(parts[6]),
                int.Parse(parts[7])
            );

            Console.WriteLine("[+] Персонаж успешно загружен");
        }
        catch (Exception error)
        {
            Console.WriteLine($"[!] Ошибка загрузки персонажа: {error.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Информация о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("0 - Выход");

            try
            {
                Console.Write("Выберите действие: ");
                int choice = int.Parse(Console.ReadLine()!);

                switch (choice)
                {
                    case 1:
                        player.ShowInfo();
                        break;

                    case 2:
                        Console.Write("Введите количество урона: ");
                        player.TakeDamage(int.Parse(Console.ReadLine()!));
                        Console.WriteLine("[+] Урон получен");
                        break;

                    case 3:
                        Console.Write("Введите количество здоровья: ");
                        player.RestoreHealth(int.Parse(Console.ReadLine()!));
                        Console.WriteLine("[+] Здоровье восстановлено");
                        break;

                    case 4:
                        Console.Write("Введите количество опыта: ");
                        player.AddExperience(int.Parse(Console.ReadLine()!));
                        Console.WriteLine("[+] Опыт получен");
                        break;

                    case 5:
                        Console.Write("Введите количество золота: ");
                        player.AddGold(int.Parse(Console.ReadLine()!));
                        Console.WriteLine("[+] Золото получено");
                        break;

                    case 6:
                        Console.Write("Введите количество золота для траты: ");
                        player.SpendGold(int.Parse(Console.ReadLine()!));
                        Console.WriteLine("[+] Золото потрачено");
                        break;

                    case 7:
                        player.LevelUp();
                        Console.WriteLine("[+] Уровень повышен");
                        break;

                    case 0:
                        Console.WriteLine("[+] Выход из программы");
                        return;

                    default:
                        Console.WriteLine("[!] Ошибка: неизвестная команда");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("[!] Ошибка: необходимо ввести целое число");
            }
            catch (ArgumentException error)
            {
                Console.WriteLine($"[!] Ошибка: {error.Message}");
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine($"[!] Ошибка: {error.Message}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[!] Ошибка: слишком большое число");
            }
        }
    }
}
