using ClassLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItogovoeTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ТЕСТИРОВАНИЕ БИБЛИОТЕКИ (ИТОГОВОЕ ЗАДАНИЕ)\n");

            LibraryFunctions lib = new LibraryFunctions();

            // 1 и 2. Проверка названия и главного библиотекаря
            Console.WriteLine("Название: " + lib.GetLibraryName());
            Console.WriteLine("Главный библиотекарь: " + lib.GetChiefLibrarian());

            // 5. Вывод списка сотрудников
            Console.WriteLine("\nСписок сотрудников:");
            foreach (var staff in lib.GetStaff())
            {
                Console.WriteLine("- " + staff);
            }

            // 6. Добавление нового сотрудника 
            Console.Write("\nВведите ФИО нового сотрудника для добавления: ");
            string newStaff = Console.ReadLine();
            lib.AddStaff(newStaff);
            Console.WriteLine("Сотрудник успешно добавлен!");

            // 3. Смена главного библиотекаря
            Console.Write("Введите ФИО сотрудника, чтобы сделать его главным: ");
            string newChief = Console.ReadLine();

            bool success = lib.SetChiefLibrarian(newChief);
            if (success)
            {
                Console.WriteLine("Успешно! Новый главный библиотекарь: " + lib.GetChiefLibrarian());
            }
            else
            {
                Console.WriteLine("Ошибка: такого сотрудника нет в списке!");
            }

            // 4. Генерация кода книги
            Console.WriteLine("\nГенерация кода книги");
            Console.Write("Введите категорию книги: ");
            string category = Console.ReadLine();

            Console.Write("Введите номер книги: ");
            int number = int.Parse(Console.ReadLine()); // Превращаем текст в число

            string bookCode = lib.GenerateBookCode(category, number);
            Console.WriteLine("Сгенерированный код книги: " + bookCode);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
