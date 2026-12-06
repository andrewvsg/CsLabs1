using System;
using System.IO;

internal class Program
{
    // Current line in file
    private static int _lineIndex;

    // Current nesting level
    private static int _depth;

    // File content
    private static string[] _lines = null!; 

    private static void Main()
    {
        _lines = File.ReadAllLines("tree.txt"); // получение все строк с файла в виде массива _lines[]

        Console.WriteLine(_lines[0]); // вывод 1 строки из массива _lines[]

        _lineIndex = 1; // индекс линии

        PrintTree(); // вызов метода печати дерева

        Console.ReadLine(); // чтобы консоль не закрылась
    }

    private static void PrintTree()
    {
        while (_lineIndex < _lines.Length) // пока индекс линии меньше чем кол-во строк
        {
            var line = _lines[_lineIndex].Trim(); 
            // линия = строка из массива _lines соответствующего индекса удаляя пробелы слева и справа

            if (line == "") // если линия пустая
            {
                _lineIndex++; //  индекс +2 
                // [!!! FIX !!!] ИСПРАВЛЕНО НА +1, так как если было бы +2 то пропускается лишняя строка после пустой
                continue; // пропуск остальной части кода
            }

            if (line == "END") // если линия = END
            {
                _depth--; // глубина - 1

                _lineIndex++; // индекс + 1

                return; // возврат к выполнению откуда было вызвано
            }

            if (line.StartsWith("BEGIN ")) // линия начинается с "BEGIN "
            {
                var name = line.Substring(6); // имя = строка линия с 5 индекса до конца 
                // [!!! FIX !!!] ИСПРАВЛЕНО НА 6, так как "BEGIN " занимает не 5 а 6 символов

                Console.Write(GetIndent()); // вызов метода getindent


                /*
                [!!! FIX !!!] в начальной версии было только написание ├─ что ухудшало читаемость дерева, 
                был написан цикл который проверяет конечный ли это символ, если да то ставит └─ если нет то ├─
                */

                var nest = 1; // глубина вложенности
                var isLast = true; // переменная последнего символа

                for (var i = _lineIndex + 1; i < _lines.Length; i++) // цикл для выбора написания └─ или ├─
                {
                    var next = _lines[i].Trim(); // строка next = обрезанная слева и справа строка линии

                    if (next == "") // если пустая строка
                    {
                        continue; // переход к след итерации
                    }

                    if (nest == 0) // вложенность = 0
                    {
                        isLast = next == "END"; // проверка последний ли это 
                        break; // остановка цикла
                    }

                    if (next.StartsWith("BEGIN ")) // начинается с "BEGIN "
                    {
                        nest++; // вложенность +1
                    }
                    else if (next == "END") // содержит "END"
                    {
                        nest--; // вложенность -1
                    }
                }

                Console.WriteLine((isLast ? "└─" : "├─") + name); // написание строки с однострочной проверкой уловия последний ли это символ




                

                _depth++; // увеличение глубины +1
                _lineIndex++; 
                // [!!! FIX !!!] ДОБАВЛЕНО УВЕЛИЧЕНИЕ ИНДЕКСА, иначе была бы бесконечная рекурсия и обрабатывалась одна и та же строчка BEGIN

                PrintTree(); // вызов метода печати дерева
                continue; 
                // [!!! FIX !!!] ДОБАВЛЕН переход к следующей итерации, так как без него повторное увеличение приведет к пропуску строки
            }

            _lineIndex++; // индекс +1
        }
    }

    private static string GetIndent() // метод возвращающий строчку
    {
        var result = ""; // обозначение переменной result

        for (var i = 1; i <= _depth; i++) // цикл  пока i не больше или равна глубине 
        // [!!! FIX !!!] ИЗМЕНЕНО НАЧАЛЬНОЕ ЗНАЧЕНЕИ i с 0 на 1, иначе выходила бы лишняя линия "│" от начального элемента
        {
            result += "│ "; // результат = │ 
        }

        return result; // возвращение результата
    }
}