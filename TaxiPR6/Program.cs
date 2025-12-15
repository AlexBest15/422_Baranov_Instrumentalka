using System;
using System.Collections.Generic;
using System.Linq;

namespace TaxiPark
{
    public class TaxiCar
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public double Mileage { get; set; }
        public bool IsWorking { get; set; }
        public string Driver { get; set; }

        public TaxiCar(string brand, string model, int year, double mileage, string driver)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Mileage = mileage;
            IsWorking = true;
            Driver = driver;
        }

        public void DisplayInfo()
        {
            string status = IsWorking ? "В работе" : "На ремонте";
            Console.WriteLine($"Марка: {Brand}, Модель: {Model}, Год: {Year}");
            Console.WriteLine($"Пробег: {Mileage} км, Состояние: {status}, Водитель: {Driver}");
            Console.WriteLine("---");
        }

        public void SetStatus(bool isWorking)
        {
            IsWorking = isWorking;
        }

        public void UpdateMileage(double additionalMileage)
        {
            Mileage += additionalMileage;
        }
    }

    class Program
    {
        static List<TaxiCar> taxiCars = new List<TaxiCar>();

        static void Main(string[] args)
        {
            taxiCars.Add(new TaxiCar("Toyota", "Camry", 2020, 45000, "Иванов И.И."));
            taxiCars.Add(new TaxiCar("Hyundai", "Solaris", 2021, 32000, "Петров П.П."));

            int choice = 0;

            do
            {
                Console.WriteLine("\n1. Добавить автомобиль");
                Console.WriteLine("2. Показать все автомобили");
                Console.WriteLine("3. Изменить состояние автомобиля");
                Console.WriteLine("4. Обновить пробег");
                Console.WriteLine("5. Поиск по водителю");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите: ");

                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            AddTaxiCar();
                            break;
                        case 2:
                            ShowAllCars();
                            break;
                        case 3:
                            ChangeCarStatus();
                            break;
                        case 4:
                            UpdateCarMileage();
                            break;
                        case 5:
                            SearchByDriver();
                            break;
                    }
                }
            } while (choice != 0);
        }

        static void AddTaxiCar()
        {
            Console.Write("Марка: ");
            string brand = Console.ReadLine();

            Console.Write("Модель: ");
            string model = Console.ReadLine();

            Console.Write("Год выпуска: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Пробег: ");
            double mileage = double.Parse(Console.ReadLine());

            Console.Write("Водитель: ");
            string driver = Console.ReadLine();

            taxiCars.Add(new TaxiCar(brand, model, year, mileage, driver));
            Console.WriteLine("Автомобиль добавлен!");
        }

        static void ShowAllCars()
        {
            if (taxiCars.Count == 0)
            {
                Console.WriteLine("Автомобилей нет");
                return;
            }

            Console.WriteLine($"\nВсего автомобилей: {taxiCars.Count}");
            foreach (var car in taxiCars)
            {
                car.DisplayInfo();
            }
        }

        static void ChangeCarStatus()
        {
            if (taxiCars.Count == 0)
            {
                Console.WriteLine("Автомобилей нет");
                return;
            }

            Console.WriteLine("\nСписок автомобилей:");
            for (int i = 0; i < taxiCars.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {taxiCars[i].Brand} {taxiCars[i].Model}");
            }

            Console.Write("Выберите номер: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < taxiCars.Count)
            {
                Console.Write("1 - В работу, 2 - На ремонт: ");
                int choice = int.Parse(Console.ReadLine());
                taxiCars[index].SetStatus(choice == 1);

                string status = choice == 1 ? "в работу" : "на ремонт";
                Console.WriteLine($"Автомобиль переведен {status}");
            }
            else
            {
                Console.WriteLine("Неверный номер");
            }
        }

        static void UpdateCarMileage()
        {
            if (taxiCars.Count == 0)
            {
                Console.WriteLine("Автомобилей нет");
                return;
            }

            Console.WriteLine("\nСписок автомобилей:");
            for (int i = 0; i < taxiCars.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {taxiCars[i].Brand} {taxiCars[i].Model} - {taxiCars[i].Mileage} км");
            }

            Console.Write("Выберите номер: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < taxiCars.Count)
            {
                Console.Write("Введите пробег для добавления: ");
                double additionalMileage = double.Parse(Console.ReadLine());
                taxiCars[index].UpdateMileage(additionalMileage);
                Console.WriteLine($"Новый пробег: {taxiCars[index].Mileage} км");
            }
            else
            {
                Console.WriteLine("Неверный номер");
            }
        }
        static void SearchByDriver()
        {
            Console.Write("\nВведите имя водителя: ");
            string driverName = Console.ReadLine();

            var results = taxiCars.Where(car =>
                car.Driver.ToLower().Contains(driverName.ToLower())).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("Автомобили не найдены");
                return;
            }

            Console.WriteLine($"Найдено {results.Count} автомобилей:");
            foreach (var car in results)
            {
                car.DisplayInfo();
            }
        }
    }
}
