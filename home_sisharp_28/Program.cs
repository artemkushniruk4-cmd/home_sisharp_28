using System;
using System.IO; 

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Завдання 1: Читання файлу ===");
        Console.Write("Введіть шлях до файлу для читання: ");
        string readPath = Console.ReadLine();

        if (File.Exists(readPath))
        {
            string content = File.ReadAllText(readPath);
            Console.WriteLine("Вміст файлу:");
            Console.WriteLine(content);
        }
        else
        {
            Console.WriteLine("Помилка: Файл не існує.");
        }

        Console.WriteLine("\n=== Завдання 2 та 3: Масив та файли ===");

        Console.Write("Скільки елементів буде у масиві? ");
        int size = int.Parse(Console.ReadLine());
        string[] userArray = new string[size];

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Введіть елемент {i + 1}: ");
            userArray[i] = Console.ReadLine();
        }

        Console.Write("\nВведіть шлях для збереження масиву: ");
        string savePath = Console.ReadLine();

        File.WriteAllLines(savePath, userArray);
        Console.WriteLine("Масив успішно збережено!");

        Console.WriteLine("\nСпроба завантажити масив назад із цього файлу...");
        if (File.Exists(savePath))
        {
            string[] loadedArray = File.ReadAllLines(savePath);
            Console.WriteLine("Завантажений масив:");
            foreach (string item in loadedArray)
            {
                Console.WriteLine("- " + item);
            }
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}
