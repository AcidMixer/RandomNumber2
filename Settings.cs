using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace RandomNumberC_
{
    internal class Settings
    {
        // Статичные свойства: к ним будет легкий доступ из любого другого файла
        // По умолчанию язык польский, а ставки включены
        public static string Language { get; private set; } = "PL";
        public static bool IsBettingEnabled { get; private set; } = true;

        // Главный метод, который отрисовывает экран настроек
        public void ShowSettings()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("*************************************************");
                // Тернарный оператор (? :) dla выбора текста в зависимости от языка
                Console.WriteLine(Language == "PL" ? "                  USTAWIENIA                   " : "                   SETTINGS                    ");
                Console.WriteLine("*************************************************");

                // Подготавливаем текст статуса ставок
                string betStatusPL = IsBettingEnabled ? "Włączony" : "Wyłączony";
                string betStatusEN = IsBettingEnabled ? "Enabled" : "Disabled";

                // Отрисовка меню
                if (Language == "PL")
                {
                    Console.WriteLine($"1. Język gry: {Language}");
                    Console.WriteLine($"2. Tryb zakładu: {betStatusPL}");
                    Console.WriteLine("3. Wyczyść listę rekordów (Hall of Fame)");
                    Console.WriteLine("4. Powrót do menu głównego");
                }
                else
                {
                    Console.WriteLine($"1. Game Language: {Language}");
                    Console.WriteLine($"2. Betting Mode: {betStatusEN}");
                    Console.WriteLine("3. Clear Hall of Fame records");
                    Console.WriteLine("4. Return to Main Menu");
                }

                Console.WriteLine("*************************************************");
                Console.Write(Language == "PL" ? "Wybierz opcję: " : "Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Language = (Language == "PL") ? "EN" : "PL";
                        break;
                    case "2":
                        IsBettingEnabled = !IsBettingEnabled;
                        break;
                    case "3":
                        ClearHallOfFame();
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine(Language == "PL" ? "Nieprawidłowy wybór! Naciśnij Enter." : "Invalid choice! Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // Приватный метод для очистки рекордов
        private void ClearHallOfFame()
        {
            Console.Write(Language == "PL" ? "Czy na pewno chcesz usunąć wszystkie rekordy? (T/N): " : "Are you sure you want to clear all records? (Y/N): ");

            string confirm = Console.ReadLine()?.Trim().ToUpper();

            // Проверяем и английскую Y, и польскую T (Tak)
            if (confirm == "Y" || confirm == "T")
            {
                string fileName = "scores.txt";

                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }
                Console.WriteLine(Language == "PL" ? "Rekordy zostały usunięte! Naciśnij Enter." : "Records have been cleared! Press Enter.");
            }
            else
            {
                Console.WriteLine(Language == "PL" ? "Anulowano. Naciśnij Enter." : "Cancelled. Press Enter.");
            }

            Console.ReadLine();
        }
    }
}
