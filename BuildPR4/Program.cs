using System;
using System.Collections.Generic;
using System.Linq;

namespace BuildingStore
{
    public class BuildingItem
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public int MinQuantity { get; set; }

        public BuildingItem(string name, string category, double price, int quantity, int minQuantity)
        {
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
            MinQuantity = minQuantity;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Товар: {Name}");
            Console.WriteLine($"Категория: {Category}");
            Console.WriteLine($"Цена: {Price} руб.");
            Console.WriteLine($"Количество: {Quantity} шт.");
            Console.WriteLine($"Мин. остаток: {MinQuantity} шт.");
            Console.WriteLine("---");
        }

        public bool Sell(int amount)
        {
            if (amount <= Quantity)
            {
                Quantity -= amount;
                return true;
            }
            return false;
        }
        public void CheckStock()
        {
            if (Quantity < MinQuantity)
            {
                Console.WriteLine($"ВНИМАНИЕ! {Name} осталось мало: {Quantity} шт. (мин: {MinQuantity} шт.)");
            }
        }
    }

    class Program
    {
        static List<BuildingItem> items = new List<BuildingItem>();

        static void Main(string[] args)
        {
            items.Add(new BuildingItem("Молоток", "Инструменты", 500, 15, 5));
            items.Add(new BuildingItem("Краска белая", "Отделка", 1200, 8, 10));
            items.Add(new BuildingItem("Труба ПВХ", "Сантехника", 350, 25, 15));

            int choice = 0;

            do
            {
                Console.WriteLine("\nСТРОИТЕЛЬНЫЙ МАГАЗИН");
                Console.WriteLine("1. Добавить товар");
                Console.WriteLine("2. Удалить товар");
                Console.WriteLine("3. Просмотреть все товары");
                Console.WriteLine("4. Поиск по названию");
                Console.WriteLine("5. Продажа товара");
                Console.WriteLine("6. Проверить остатки");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите: ");

                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            AddItem();
                            break;
                        case 2:
                            RemoveItem();
                            break;
                        case 3:
                            ShowAllItems();
                            break;
                        case 4:
                            SearchByName();
                            break;
                        case 5:
                            SellItem();
                            break;
                        case 6:
                            CheckAllStock();
                            break;
                    }
                }
            } while (choice != 0);
        }
        static void AddItem()
        {
            Console.Write("Название товара: ");
            string name = Console.ReadLine();

            Console.Write("Категория: ");
            string category = Console.ReadLine();

            Console.Write("Цена: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Количество: ");
            int quantity = int.Parse(Console.ReadLine());

            Console.Write("Минимальный остаток: ");
            int minQuantity = int.Parse(Console.ReadLine());

            items.Add(new BuildingItem(name, category, price, quantity, minQuantity));
            Console.WriteLine("Товар добавлен!");
        }

        static void RemoveItem()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Товаров нет");
                return;
            }

            Console.WriteLine("\nСписок товаров:");
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i].Name}");
            }

            Console.Write("Выберите номер для удаления: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < items.Count)
            {
                string name = items[index].Name;
                items.RemoveAt(index);
                Console.WriteLine($"Товар '{name}' удален!");
            }
            else
            {
                Console.WriteLine("Неверный номер");
            }
        }
        static void ShowAllItems()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Товаров нет");
                return;
            }

            Console.WriteLine($"\nВсего товаров: {items.Count}");
            foreach (var item in items)
            {
                item.DisplayInfo();
            }
        }
        static void SearchByName()
        {
            Console.Write("\nВведите название для поиска: ");
            string searchName = Console.ReadLine();

            var results = items.Where(item =>
                item.Name.ToLower().Contains(searchName.ToLower())).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("Товары не найдены");
                return;
            }

            Console.WriteLine($"Найдено {results.Count} товаров:");
            foreach (var item in results)
            {
                item.DisplayInfo();
            }
        }
        static void SellItem()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Товаров нет");
                return;
            }

            Console.WriteLine("\nСписок товаров:");
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i].Name} (в наличии: {items[i].Quantity} шт.)");
            }

            Console.Write("Выберите товар: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < items.Count)
            {
                Console.Write($"Сколько продать? (макс: {items[index].Quantity}): ");
                int amount = int.Parse(Console.ReadLine());

                if (items[index].Sell(amount))
                {
                    Console.WriteLine($"Продано {amount} шт. Остаток: {items[index].Quantity} шт.");
                    items[index].CheckStock();
                }
                else
                {
                    Console.WriteLine("Недостаточно товара на складе!");
                }
            }
            else
            {
                Console.WriteLine("Неверный номер");
            }
        }
        static void CheckAllStock()
        {
            Console.WriteLine("\nПРОВЕРКА ОСТАТКОВ:");
            bool hasLowStock = false;

            foreach (var item in items)
            {
                if (item.Quantity < item.MinQuantity)
                {
                    item.CheckStock();
                    hasLowStock = true;
                }
            }

            if (!hasLowStock)
            {
                Console.WriteLine("Все товары в норме!");
            }
        }
    }
}
