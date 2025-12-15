using System.Numerics;
using System.Xml.Linq;
using static Task2_UP2.Program;

namespace Task2_UP2
{
    internal class Program
    {
        public class JewerlyCustomer
        {
            public string Surname { get; set; }
            public string Name { get; set; }
            public string MiddleName { get; set; }
            public string Phone { get; set; }
            public string Type { get; set; }
            public string Material { get; set; }
            public int Cost { get; set; }
            public double Discount { get; set; }

            public JewerlyCustomer(string surname, string name, string middlename, string phone, string type, string material, int cost, double discount)
            {
                Surname = surname;
                Name = name;
                MiddleName = middlename;
                Phone = phone;
                Type = type;
                Material = material;
                Cost = cost;
                Discount = discount;
            }
            public void DisplayInfo()
            {
                Console.WriteLine("-------------------");
                Console.WriteLine($"Фамилия: {Surname}");
                Console.WriteLine($"Имя: {Name}");
                Console.WriteLine($"Отчество: {MiddleName}");
                Console.WriteLine($"Номер телефона: {Phone}");
                Console.WriteLine($"Тип ювелирной продукции: {Type}");
                Console.WriteLine($"Материал ювелирной продукции: {Material}");
                Console.WriteLine($"Стоимость ювелирной продукции: {Cost}");
                Console.WriteLine($"Скидка ювелирной продукции: {Discount}");
                Console.WriteLine($"Итоговая стоимость со скидкой: {CalculateFinalCost():F2}");
                Console.WriteLine("-------------------");
            }
            public void Calculate(List<JewerlyCustomer> jewerlyCustomers)
            {
                // Этот метод можно использовать для различных вычислений по списку покупателей
                Console.WriteLine("\nРасчёт общей прибыли магазина:");
                foreach (var customer in jewerlyCustomers)
                {
                    double finalCost = customer.CalculateFinalCost();
                    Console.WriteLine($"{customer.Surname} {customer.Name}: {customer.Cost} -> {finalCost:F2} (скидка {customer.Discount}%)");

                }
            }
            public double CalculateFinalCost()
            {
                return Cost * (1 - Discount / 100);
            }
        }
        public static void CustomerAdd(List<JewerlyCustomer> jewerlyCustomers)
        {
            Console.WriteLine("Введите Фамилию пользователя:");
            string surname = Console.ReadLine();
            Console.WriteLine("Введите Имя пользователя: ");
            string name = Console.ReadLine();
            Console.WriteLine("Введите отчество пользователя: ");
            string middlename = Console.ReadLine();
            Console.WriteLine("Введите номер телефона пользователя: ");
            string phone = Console.ReadLine();
            Console.WriteLine("Введите тип ювелирной продукции: ");
            string type = Console.ReadLine();
            Console.WriteLine("Введите материал ювелирной продукции: ");
            string material = Console.ReadLine();
            Console.WriteLine("Введите стоимость ювелирной продукции: ");
            int cost = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите скидку ювелирной продукции: ");
            double discount = Convert.ToDouble(Console.ReadLine());
            JewerlyCustomer newCustomer = new JewerlyCustomer(surname, name, middlename, phone, type, material, cost, discount);
            jewerlyCustomers.Add(newCustomer);
            Console.WriteLine("Покупатель успешно добавлен!");
        }
        public static void DisplayAllCustomers(List<JewerlyCustomer> jewerlyCustomers)
        {
            if (jewerlyCustomers.Count == 0)
            {
                Console.WriteLine("Список покупателей пуст.");
                return;
            }

            Console.WriteLine("\nСписок всех покупателей:");
            foreach (var jewerlyCustomer in jewerlyCustomers)
            {
                jewerlyCustomer.DisplayInfo();
            }
        }
        public static void PhoneSearch(List<JewerlyCustomer> jewerlyCustomers)
        {
            Console.WriteLine("Введите номер телефона");
            string phone = Console.ReadLine();
            var customer = jewerlyCustomers.Find(c => c.Phone.Equals(phone, StringComparison.OrdinalIgnoreCase));
            if (customer != null)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine($"Фамилия: {customer.Surname}");
                Console.WriteLine($"Имя: {customer.Name}");
                Console.WriteLine($"Отчество: {customer.MiddleName}");
                Console.WriteLine($"Номер телефона: {customer.Phone}");
                Console.WriteLine($"Тип ювелирной продукции: {customer.Type}");
                Console.WriteLine($"Материал ювелирной продукции: {customer.Material}");
                Console.WriteLine($"Стоимость ювелирной продукции: {customer.Cost}");
                Console.WriteLine($"Скидка ювелирной продукции: {customer.Discount}");
                Console.WriteLine($"Итоговая стоимость со скидкой: {customer.CalculateFinalCost():F2}");
                Console.WriteLine("-------------------");
            }
            else
            {
                Console.WriteLine("Покупатель с такой фамилией не найден.");
            }
        }
        public static void CalculateCustomerCost(List<JewerlyCustomer> jewerlyCustomers)
        {
            if (jewerlyCustomers.Count == 0)
            {
                Console.WriteLine("Список покупателей пуст.");
                return;
            }

            Console.WriteLine("Введите фамилию покупателя для расчёта:");
            string surname = Console.ReadLine();

            var customer = jewerlyCustomers.Find(c => c.Surname.Equals(surname, StringComparison.OrdinalIgnoreCase));

            if (customer != null)
            {
                double finalCost = customer.CalculateFinalCost();
                Console.WriteLine($"\nРасчёт для {customer.Surname} {customer.Name}:");
                Console.WriteLine($"Исходная стоимость: {customer.Cost}");
                Console.WriteLine($"Скидка: {customer.Discount}%");
                Console.WriteLine($"Итоговая стоимость: {finalCost:F2}");
                Console.WriteLine($"Сумма скидки: {customer.Cost - finalCost:F2}");
            }
            else
            {
                Console.WriteLine("Покупатель с такой фамилией не найден.");
            }
        }
        static void Main(string[] args)
        {
            List<JewerlyCustomer> jewerlyCustomers = new List<JewerlyCustomer>();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Ювелирный магазин ===");
                Console.WriteLine("1. Добавить покупателя");
                Console.WriteLine("2. Показать всех покупателей");
                Console.WriteLine("3. Рассчитать стоимость для покупателя");
                Console.WriteLine("4. Рассчитать общую прибыль магазина");
                Console.WriteLine("5. Найти покупателя по номеру телефона");
                Console.WriteLine("6. Выйти");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CustomerAdd(jewerlyCustomers);
                        break;
                    case "2":
                        DisplayAllCustomers(jewerlyCustomers);
                        break;
                    case "3":
                        CalculateCustomerCost(jewerlyCustomers);
                        break;
                    case "4":
                        if (jewerlyCustomers.Count > 0)
                        {
                            jewerlyCustomers[0].Calculate(jewerlyCustomers);
                        }
                        else
                        {
                            Console.WriteLine("Список покупателей пуст.");
                        }
                        break;
                    case "5":
                        PhoneSearch(jewerlyCustomers);
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }
    }
}
