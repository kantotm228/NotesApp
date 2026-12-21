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
        case "1":
            Console.Write("Введите заметку: ");
            string note = Console.ReadLine() ?? "";
            notes.Add(note);
            Console.WriteLine("Заметка добавлена!");
            break;

        case "2":
            if (notes.Count == 0)
            {
                Console.WriteLine("Заметок пока нет.");
            }
            else
            {
                for (int i = 0; i < notes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {notes[i]}");
                }
            }
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Неверный выбор!");
            break;
    }
}