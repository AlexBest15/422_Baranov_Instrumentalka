using System;
using System.Collections.Generic;
using System.Linq;

namespace AnimalShelter
{
    public class ShelterAnimal
    {
        public string Name { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }
        public bool HasVaccinations { get; set; }
        public DateTime AdmissionDate { get; set; }
        public bool IsInShelter { get; set; }

        public ShelterAnimal(string name, string species, int age, bool hasVaccinations, DateTime admissionDate)
        {
            Name = name;
            Species = species;
            Age = age;
            HasVaccinations = hasVaccinations;
            AdmissionDate = admissionDate;
            IsInShelter = true;
        }

        public void DisplayInfo()
        {
            string vaccinationStatus = HasVaccinations ? "Да" : "Нет";
            string shelterStatus = IsInShelter ? "В приюте" : "Забрали домой";

            Console.WriteLine($"Кличка: {Name}");
            Console.WriteLine($"Вид: {Species}");
            Console.WriteLine($"Возраст: {Age} лет/год(а)");
            Console.WriteLine($"Прививки: {vaccinationStatus}");
            Console.WriteLine($"Дата поступления: {AdmissionDate:dd.MM.yyyy}");
            Console.WriteLine($"Статус: {shelterStatus}");
            Console.WriteLine(new string('-', 30));
        }
    }

    class Program
    {
        static List<ShelterAnimal> animals = new List<ShelterAnimal>();

        static void Main(string[] args)
        {
            animals.Add(new ShelterAnimal("Барсик", "Кот", 2, true, new DateTime(2024, 1, 15)));
            animals.Add(new ShelterAnimal("Шарик", "Собака", 3, false, new DateTime(2024, 2, 20)));
            animals.Add(new ShelterAnimal("Мурка", "Кот", 1, true, new DateTime(2024, 3, 10)));

            int choice = 0;

            do
            {
                Console.WriteLine("\n=== ПИТОМНИК ДЛЯ БЕЗДОМНЫХ ЖИВОТНЫХ ===");
                Console.WriteLine("1. Добавить новое животное");
                Console.WriteLine("2. Показать всех животных");
                Console.WriteLine("3. Показать животных без прививок");
                Console.WriteLine("4. Поиск животного по кличке");
                Console.WriteLine("5. Забрать животное домой");
                Console.WriteLine("6. Выход");
                Console.Write("Выберите действие: ");

                if (int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            AddAnimal();
                            break;
                        case 2:
                            ShowAllAnimals();
                            break;
                        case 3:
                            ShowAnimalsWithoutVaccinations();
                            break;
                        case 4:
                            SearchAnimalByName();
                            break;
                        case 5:
                            TakeAnimalHome();
                            break;
                        case 6:
                            Console.WriteLine("Выход из программы...");
                            break;
                        default:
                            Console.WriteLine("Неверный выбор!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка ввода!");
                }

            } while (choice != 6);
        }

        static void AddAnimal()
        {
            Console.WriteLine("\n--- Добавление нового животного ---");

            Console.Write("Введите кличку: ");
            string name = Console.ReadLine();

            Console.Write("Введите вид (кот, собака и др.): ");
            string species = Console.ReadLine();

            Console.Write("Введите возраст: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Есть ли прививки? (да/нет): ");
            bool hasVaccinations = Console.ReadLine().ToLower() == "да";

            DateTime admissionDate = DateTime.Today;
            Console.WriteLine($"Дата поступления: {admissionDate:dd.MM.yyyy}");

            animals.Add(new ShelterAnimal(name, species, age, hasVaccinations, admissionDate));
            Console.WriteLine("Животное успешно добавлено!");
        }

        static void ShowAllAnimals()
        {
            Console.WriteLine("\n--- Все животные в приюте ---");
            if (animals.Count == 0)
            {
                Console.WriteLine("Приют пуст");
                return;
            }

            foreach (var animal in animals)
            {
                animal.DisplayInfo();
            }
        }

        static void ShowAnimalsWithoutVaccinations()
        {
            Console.WriteLine("\n--- Животные без прививок ---");
            var animalsWithoutVaccinations = animals.Where(a => !a.HasVaccinations && a.IsInShelter).ToList();

            if (animalsWithoutVaccinations.Count == 0)
            {
                Console.WriteLine("Все животные привиты");
                return;
            }

            foreach (var animal in animalsWithoutVaccinations)
            {
                animal.DisplayInfo();
            }
        }

        static void SearchAnimalByName()
        {
            Console.Write("\nВведите кличку для поиска: ");
            string searchName = Console.ReadLine().ToLower();

            var foundAnimals = animals.Where(a => a.Name.ToLower().Contains(searchName)).ToList();

            if (foundAnimals.Count == 0)
            {
                Console.WriteLine("Животное не найдено");
                return;
            }

            Console.WriteLine($"Найдено животных: {foundAnimals.Count}");
            foreach (var animal in foundAnimals)
            {
                animal.DisplayInfo();
            }
        }

        static void TakeAnimalHome()
        {
            Console.WriteLine("\n--- Забрать животное домой ---");

            var availableAnimals = animals.Where(a => a.IsInShelter).ToList();

            if (availableAnimals.Count == 0)
            {
                Console.WriteLine("Нет животных для передачи домой");
                return;
            }

            Console.WriteLine("Доступные животные:");
            for (int i = 0; i < availableAnimals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableAnimals[i].Name} ({availableAnimals[i].Species})");
            }

            Console.Write("Выберите номер животного: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= availableAnimals.Count)
            {
                var animal = availableAnimals[index - 1];
                animal.IsInShelter = false;
                Console.WriteLine($"{animal.Name} успешно забран домой!");
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
            }
        }
    }
}
