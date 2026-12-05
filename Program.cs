using System;
using Common;
using CursorList;

namespace ListApplication
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== тестирование списка ===");
            Console.WriteLine();

            // создаем список
            List<DataElement> list = new List<DataElement>();

            Console.WriteLine("--- 1. Заполнение списка через Insert с End() ---");
            Console.WriteLine();

            DataElement[] testData = new DataElement[]
            {
                new DataElement("Иван", "ул. Ленина, 1"),
                new DataElement("Петр", "ул. Пушкина, 2"),
                new DataElement("Мария", "ул. Мира, 3"),
                new DataElement("Анна", "ул. Гагарина, 10"),
                new DataElement("Сергей", "ул. Чехова, 5")
            };

            Console.WriteLine("Добавляем элементы в конец списка (Insert с End()):");
            foreach (var data in testData)
            {
                list.Insert(data, list.End());
                Console.WriteLine($"  Добавлен: {data}");
            }

            Console.WriteLine();
            Console.WriteLine("Список после добавления:");
            list.PrintList();

            Console.WriteLine();
            Console.WriteLine("--- 2. Вставка элементов в разные позиции ---");
            Console.WriteLine();

            // вставка в конец через Insert с End()
            DataElement newElement1 = new DataElement("НОВЫЙ_В_КОНЕЦ", "Тестовый адрес 1");
            Console.WriteLine($"Вставляем элемент в конец списка: {newElement1}");
            list.Insert(newElement1, list.End());
            list.PrintList();

            // вставка после первого элемента (если список не пуст)
            DataElement newElement2 = new DataElement("ПОСЛЕ_ПЕРВОГО", "Тестовый адрес 2");
            Position firstPos = list.First();
            if (firstPos != list.End() && firstPos != null)
            {
                Console.WriteLine($"Вставляем элемент после первого: {newElement2}");
                list.Insert(newElement2, firstPos);
                list.PrintList();
            }

            Console.WriteLine();
            Console.WriteLine("--- 3. Работа с дубликатами ---");
            Console.WriteLine();

            // добавляем дубликаты через Insert с End()
            DataElement duplicate1 = new DataElement("Иван", "ул. Ленина, 1");
            DataElement duplicate2 = new DataElement("Мария", "ул. Мира, 3");
            DataElement duplicate3 = new DataElement("Петр", "ул. Пушкина, 2");

            Console.WriteLine("Добавляем дубликаты в конец:");
            list.Insert(duplicate1, list.End());
            list.Insert(duplicate2, list.End());
            list.Insert(duplicate3, list.End());
            list.PrintList();

            // удаление дубликатов
            Console.WriteLine();
            Console.WriteLine("Удаляем дубликаты...");
            RemoveDuplicates(list);
            list.PrintList();

            Console.WriteLine();
            Console.WriteLine("--- 4. Поиск элементов ---");
            Console.WriteLine();

            DataElement searchFor = new DataElement("Мария", "ул. Мира, 3");
            Position foundPos = list.Locate(searchFor);

            if (foundPos != list.End() && foundPos != null)
            {
                Console.WriteLine($"Найден элемент: {list.Retrieve(foundPos)}");
            }
            else
            {
                Console.WriteLine($"Элемент {searchFor.Name} не найден");
            }

            // поиск несуществующего элемента
            DataElement notExists = new DataElement("НЕСУЩЕСТВУЕТ", "Нет такого");
            Position notFoundPos = list.Locate(notExists);
            if (notFoundPos == list.End() || notFoundPos == null)
            {
                Console.WriteLine($"Элемент '{notExists.Name}' не найден (вернулся End)");
            }

            Console.WriteLine();
            Console.WriteLine("--- 5. Обход списка ---");
            Console.WriteLine();

            Console.WriteLine("Все элементы списка:");
            Position current = list.First();
            int index = 1;
            while (current != list.End() && current != null)
            {
                try
                {
                    DataElement data = list.Retrieve(current);
                    Console.WriteLine($"  {index}: {data}");
                    current = list.Next(current);
                    index++;
                }
                catch (InvalidOperationException)
                {
                    break;
                }
            }

            Console.WriteLine();
            Console.WriteLine("--- 6. Очистка списка ---");
            Console.WriteLine();

            Console.WriteLine("Очищаем список...");
            list.Makenull();
            Console.WriteLine($"Список пуст? {list.IsEmpty()}");
            list.PrintList();

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        
        // метод удаления дубликатов (надёжная версия)
        static void RemoveDuplicates(List<DataElement> list)
        {
            Position current = list.First();
            while (current != list.End() && current != null)
            {
                Position runner = list.Next(current);
                while (runner != list.End() && runner != null)
                {
                    DataElement currentData = list.Retrieve(current);
                    DataElement runnerData = list.Retrieve(runner);
                    
                    if (currentData.Equals(runnerData))
                    {
                        // сохраняем следующий элемент перед удалением
                        Position nextRunner = list.Next(runner);
                        list.Delete(runner);
                        runner = nextRunner;
                    }
                    else
                    {
                        runner = list.Next(runner);
                    }
                }
                current = list.Next(current);
            }
        }
    }
}