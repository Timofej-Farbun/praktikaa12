using System;

namespace StaticMembersPracticalWork
{
    // Задание 1: Класс Calculator
    class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: Деление на ноль!");
                return double.NaN;
            }
            return a / b;
        }
    }

    // Задание 2: Класс ProgramConfig
    class ProgramConfig
    {
        public const string VERSION = "1.0.0";
        public const string DEVELOPER = "ООО ТехноСофт";

        public static void PrintProgramInfo()
        {
            Console.WriteLine($"Версия программы: {VERSION}");
            Console.WriteLine($"Разработчик: {DEVELOPER}");
        }
    }

    // Задание 3: Класс ObjectCounter
    class ObjectCounter
    {
        private static int count = 0;
        private int id;

        public ObjectCounter()
        {
            count++;
            id = count;
            Console.WriteLine($"Создан объект #{id}");
        }

        public static void PrintCount()
        {
            Console.WriteLine($"Всего создано объектов: {count}");
        }

        ~ObjectCounter()
        {
            count--;
            Console.WriteLine($"Уничтожен объект #{id}");
        }
    }

    // Задание 4: Класс Book
    class Book
    {
        private readonly string isbn;
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string isbn, string title, string author)
        {
            this.isbn = isbn;
            Title = title;
            Author = author;
        }

        public void PrintBookInfo()
        {
            Console.WriteLine($"Книга: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"ISBN: {isbn}");
        }

        // Попытка изменить ISBN приведёт к ошибке компиляции:
        // public void ChangeISBN(string newIsbn) { isbn = newIsbn; } // ОШИБКА!
    }

    // Задание 5: Класс Settings
    class Settings
    {
        private static readonly string configFilePath;

        static Settings()
        {
            configFilePath = "C:\\ProgramData\\MyApp\\config.xml";
            Console.WriteLine("Статический конструктор Settings выполнен");
        }

        public static void PrintConfigPath()
        {
            Console.WriteLine($"Путь к файлу конфигурации: {configFilePath}");
        }

        // Попытка изменить configFilePath приведёт к ошибке:
        // public static void ChangePath(string newPath) { configFilePath = newPath; } // ОШИБКА!
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задание 1: Класс Calculator ===");
            double x = 10, y = 5;
            Console.WriteLine($"{x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"{x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"{x} * {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine($"{x} / {y} = {Calculator.Divide(x, y)}");

            // Тестирование деления на ноль
            Console.WriteLine($"{x} / 0 = {Calculator.Divide(x, 0)}");

            Console.WriteLine("\n=== Задание 2: Класс ProgramConfig ===");
            ProgramConfig.PrintProgramInfo();
            // Доступ к константам напрямую
            Console.WriteLine($"Прямой доступ к константе: {ProgramConfig.DEVELOPER}");

            Console.WriteLine("\n=== Задание 3: Класс ObjectCounter ===");
            ObjectCounter.PrintCount(); // Должно быть 0

            ObjectCounter obj1 = new ObjectCounter();
            ObjectCounter obj2 = new ObjectCounter();
            ObjectCounter.PrintCount(); // Должно быть 2

            {
                ObjectCounter obj3 = new ObjectCounter();
                ObjectCounter.PrintCount(); // Должно быть 3
            } // obj3 будет уничтожен здесь

            GC.Collect(); // Принудительная сборка мусора для демонстрации
            GC.WaitForPendingFinalizers();

            ObjectCounter.PrintCount(); // Должно быть 2

            Console.WriteLine("\n=== Задание 4: Класс Book ===");
            Book book1 = new Book("978-5-699-12014-7", "Мастер и Маргарита", "Михаил Булгаков");
            book1.PrintBookInfo();

            // Можно изменить название и автора
            book1.Title = "Мастер и Маргарита (полная версия)";
            book1.Author = "М.А. Булгаков";
            book1.PrintBookInfo();

            // Но нельзя изменить ISBN:
            // book1.isbn = "новый-ISBN"; // ОШИБКА КОМПИЛЯЦИИ!

            Console.WriteLine("\n=== Задание 5: Класс Settings ===");
            Settings.PrintConfigPath();
            // Вызов метода без создания экземпляра

            // Нельзя создать экземпляр Settings (нет публичного конструктора)
            // Settings settings = new Settings(); // ОШИБКА!

            // Дополнительная демонстрация различий const, readonly, static readonly
            Console.WriteLine("\n=== Дополнительно: Сравнение const, readonly, static readonly ===");

            // const - значение известно на этапе компиляции
            Console.WriteLine($"Константа VERSION: {ProgramConfig.VERSION}");

            // readonly - значение устанавливается в конструкторе для каждого объекта
            Book book2 = new Book("978-5-17-090324-7", "Преступление и наказание", "Ф.М. Достоевский");
            book2.PrintBookInfo();

            // static readonly - значение устанавливается один раз в статическом конструкторе
            Settings.PrintConfigPath();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadLine();
        }
    }
}