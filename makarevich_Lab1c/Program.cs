using System;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Через год тебе будет {age + 1}.");

            Console.WriteLine("\n--- Задание 1 ---");
            string favoriteMovie = "Начало";
            int favoriteNumber = 7;
            double piValue = 3.14159;
            char favoriteLetter = 'A';

            Console.WriteLine($"Любимый фильм: {favoriteMovie}");
            Console.WriteLine($"Любимая цифра: {favoriteNumber}");
            Console.WriteLine($"Число Пи: {piValue}");
            Console.WriteLine($"Любимая буква: {favoriteLetter}");

            Console.WriteLine("\n--- Задание 2 ---");
            Console.WriteLine("I");
            Console.WriteLine("need");
            Console.WriteLine("more");
            Console.WriteLine("power!");

            Console.WriteLine("\n--- Задание 3 ---");
            Console.WriteLine("\"Hello There\"");

            Console.WriteLine("\n--- Задание 4 ---");
            Console.WriteLine("Введите стоимость монитора:");
            int monitorPrice = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите стоимость системного блока:");
            int systemUnitPrice = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите стоимость клавиатуры:");
            int keyboardPrice = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите стоимость мыши:");
            int mousePrice = int.Parse(Console.ReadLine());

            int totalPrice = (monitorPrice + systemUnitPrice + keyboardPrice + mousePrice) * 3;
            Console.WriteLine($"Стоимость трёх компьютеров: {totalPrice}");

            Console.WriteLine("\n--- Задание 5 ---");
            Console.WriteLine("Введите число a:");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите число b:");
            int b = int.Parse(Console.ReadLine());

            int result = (a * a * a) + b + (275 * b) - (127 * a) - 41;
            Console.WriteLine($"Результат функции: {result}");

            Console.WriteLine("\n--- Задание 6 ---");
            Console.Write("Введите ваше имя: ");
            string userName = Console.ReadLine();

            Console.Write("Введите ваш возраст: ");
            int userAge = int.Parse(Console.ReadLine());

            Console.WriteLine($"Привет, {userName}!");
            Console.WriteLine($"Сейчас тебе {userAge} лет.");
            Console.WriteLine($"В следующем году тебе будет {userAge + 1}.");

            Console.WriteLine("\n--- Задание 7 ---");
            string personName = "Алексей";
            int personAge = 25;
            string personCity = "Москва";

            Console.WriteLine($"Привет, {personName}! Тебе {personAge} лет и ты живёшь в городе {personCity}.");

            Console.WriteLine("\n--- Задание 8 ---");
            Console.Write("Введите температуру в градусах Цельсия: ");
            double celsius = double.Parse(Console.ReadLine());

            double fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine($"Температура: {fahrenheit}°F");
        }
    }
}
