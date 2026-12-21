using System;
using System.Collections.Generic;

List<string> notes = new List<string>();

while (true)
{
    Console.WriteLine("\n=== ЗАМЕТКИ ===");
    Console.WriteLine("1. Добавить заметку");
    Console.WriteLine("2. Просмотреть заметки");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        // Здесь будут вызовы методов

        case "0":
            return;

        default:
            Console.WriteLine("Неверный выбор!");
            break;
    }
}