namespace SportPR3
{
    public class SportCustomer
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public string MiddleName { get; set; }
        public int Age { get; set; }
        public string Product { get; set; }
        public int Size { get; set; }
        public int Cost { get; set; }
        public string Payment { get; set; }

        public SportCustomer(string surname, string middlename, string name, int age, string product, int size, int cost, string payment)
        {
            Surname = surname;
            Name = name;
            MiddleName = middlename;
            Age = age;
            Product = product;
            Size = size;
            Cost = cost;
            Payment = payment;
        }
        public void DisplayInfo()
        {
            Console.WriteLine("-------------------");
            Console.WriteLine($"Фамилия: {Surname}");
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Отчество: {MiddleName}");
            Console.WriteLine($"Возраст: {Age}");
            Console.WriteLine($"Товар: {Product}");
            Console.WriteLine($"Размер (в см): {Size}");
            Console.WriteLine($"Стоимость товара: {Cost}");
            Console.WriteLine($"Способ оплаты: {Payment}");
            Console.WriteLine("-------------------");
        }

        public static void CustomerAdd(List<SportCustomer> sportCustomers)
        {
            Console.WriteLine("Введите Фамилию пользователя:");
            string surname = Console.ReadLine();
            Console.WriteLine("Введите Имя пользователя: ");
            string name = Console.ReadLine();
            Console.WriteLine("Введите отчество пользователя: ");
            string middlename = Console.ReadLine();
            Console.WriteLine("Введите возраст пользователя: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите тип спортивной продукции: ");
            string product = Console.ReadLine();
            Console.WriteLine("Введите размер товара: ");
            int size = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите стоимость товара: ");
            int cost = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите способ оплаты: ");
            string payment = Console.ReadLine();
            SportCustomer newCustomer = new SportCustomer(surname, name, middlename, age, product, size, cost, payment);
            sportCustomers.Add(newCustomer);
            Console.WriteLine("Покупатель успешно добавлен!");
        }
        public static void AgeSearch(List<SportCustomer> sportCustomers)
        {
            try
            {
                Console.WriteLine("Введите возраст для поиска: ");
                int age = Convert.ToInt32(Console.ReadLine());

                var customers = sportCustomers.Where(c => c.Age == age).ToList();

                if (customers.Count > 0)
                {
                    Console.WriteLine($"\nНайдено покупателей с возрастом {age}:");
                    foreach (var customer in customers)
                    {
                        customer.DisplayInfo();
                    }
                }
                else
                {
                    Console.WriteLine("Покупатели с указанным возрастом не найдены.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Некорректный формат возраста!");
            }

        }
        public static void SortByCost(List<SportCustomer> sportCustomers)
        {
            var sortedCustomers = sportCustomers.OrderBy(c => c.Cost).ToList();

            Console.WriteLine("\nПокупатели отсортированные по стоимости покупки:");
            foreach (var customer in sortedCustomers)
            {
                customer.DisplayInfo();
            }
        }

        public static void DisplayAllCustomers(List<SportCustomer> sportCustomers)
        {
            if (sportCustomers.Count == 0)
            {
                Console.WriteLine("Список покупателей пуст.");
                return;
            }

            Console.WriteLine("\nСписок всех покупателей:");
            foreach (var sportCustomer in sportCustomers)
            {
                sportCustomer.DisplayInfo();
            }
        }

        static void Main(string[] args)
        {
            List<SportCustomer> customers = new List<SportCustomer>();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Система управления покупателями ===");
                Console.WriteLine("1. Добавить покупателя");
                Console.WriteLine("2. Поиск по возрасту");
                Console.WriteLine("3. Сортировка по стоимости покупки");
                Console.WriteLine("4. Вывод всех покупателей");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CustomerAdd(customers);
                        break;
                    case "2":
                        AgeSearch(customers);
                        break;
                    case "3":
                        SortByCost(customers);
                        break;
                    case "4":
                        DisplayAllCustomers(customers);
                        break;
                    case "5":
                        exit = true;
                        Console.WriteLine("Выход из программы...");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор! Попробуйте снова.");
                        break;
                }
            }

        }
    }
}
