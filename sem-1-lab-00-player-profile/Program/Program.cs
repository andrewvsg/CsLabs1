using System;


class Program
{

    public static void Main()
    {

        string klass_name;

        Console.WriteLine("Сколько вам полных лет? Введите целое число!");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите ваше имя");
        string name = Console.ReadLine();
        Console.WriteLine("Введите ваш username");
        string username = Console.ReadLine();
        Console.WriteLine("Выберите класс вашего персонажа, в ответ запишите цифру");
        Console.Write("Некромант - 1\nПаладин - 2\nМаг - 3\nЛучник - 4\nРыбак - 5\n");
        int klass = int.Parse(Console.ReadLine());


        switch (klass)
            {
                case 1:
                    klass_name = "Некромант";
                    break;
                case 2:
                    klass_name = "Паладин";
                    break;
                case 3:
                    klass_name = "Маг";
                    break;
                case 4:
                    klass_name = "Лучник";
                    break;
                case 5: 
                    klass_name = "Рыбак";
                    break;
                default:
                    klass_name = "Неизвестный класс";
                    break;
                

            }

        Console.WriteLine($"Аккаунт создан!\nВаш возраст: {age}\nВаше имя: {name}\nВаше игровое имя: {username}\nВаш класс: {klass_name}");

        





    }
    

}