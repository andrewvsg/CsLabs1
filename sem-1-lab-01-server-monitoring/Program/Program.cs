using System;

class Program
{
    public static void Main()
    {
        // ДАННЫЕ СЕРВЕРА НАМ УЖЕ ИЗВЕСТНЫ
        string serverName = "Alpha";
        int totalRam = 16384;
        ushort port = 25563;
        string ipAddress = "192.168.0.1";
        char serverCategory = 'C';
        double totalDisk = 512;

        Console.WriteLine("Введите кол-во занятой оперативной памяти в мегабайтах целым числом");
        int ramLoad = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите загрузку процессора в процентах, пример - 32.23");
        float cpuLoad = float.Parse(Console.ReadLine());

        Console.WriteLine("Введите занятый объём диска в гб");
        double diskLoad = double.Parse(Console.ReadLine());

        Console.WriteLine("Введите кол-во потерянных пакетов в процентах");
        float packetLoss = float.Parse(Console.ReadLine());

        Console.WriteLine("Нагрузка на сеть в процентах");
        float trafficLoad = float.Parse(Console.ReadLine());

        double ramLoadPercent = (double)ramLoad / totalRam * 100;
        double diskLoadPercent = diskLoad / totalDisk * 100;

        Console.WriteLine("\n--- СОСТОЯНИЕ СЕРВЕРА ---\n");

        Console.WriteLine($"Название сервера: {serverName}");
        Console.WriteLine($"IP-адрес: {ipAddress}");
        Console.WriteLine($"Порт: {port}");
        Console.WriteLine($"Категория сервера: {serverCategory}");
        Console.WriteLine($"Загрузка оперативной памяти: {ramLoadPercent:F2}%");
        Console.WriteLine($"Загрузка процессора: {cpuLoad:F2}%");
        Console.WriteLine($"Загрузка диска: {diskLoadPercent:F2}%");
        Console.WriteLine($"Потеря пакетов: {packetLoss:F2}%");
        Console.WriteLine($"Нагрузка на сеть: {trafficLoad:F2}%");

        Console.WriteLine("\n--- ИТОГ ---\n");

        if (ramLoadPercent >= 90 || cpuLoad >= 90 || diskLoadPercent >= 90 ||
            packetLoss >= 10 || trafficLoad >= 90)
        {
            Console.WriteLine("Состояние сервера: критическое");
        }
        else if (ramLoadPercent >= 70 || cpuLoad >= 70 || diskLoadPercent >= 70 ||
                 packetLoss >= 3 || trafficLoad >= 70)
        {
            Console.WriteLine("Состояние сервера: повышенная нагрузка");
        }
        else
        {
            Console.WriteLine("Состояние сервера: нормальное");
        }
    }
}