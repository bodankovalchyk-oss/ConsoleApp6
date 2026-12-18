using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

class Worker
{
    private string name;
    private int age;
    private decimal salary;
    private DateTime hireDate;

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) ||
                !Regex.IsMatch(value, @"^[\p{Lu}][\p{L}'-]+\s[\p{Lu}]\.[\p{Lu}]\.$"))
                throw new FormatException("Неправильний формат прізвища та ініціалів!");

            name = value;
        }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value <= 0 || value > 100)
                throw new ArgumentException("Неправильний вік працівника!");

            age = value;
        }
    }

    public decimal Salary
    {
        get { return salary; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Зарплата повинна бути більшою за нуль!");

            salary = value;
        }
    }

    public DateTime HireDate
    {
        get { return hireDate; }
        set
        {
            if (value > DateTime.Now || value == DateTime.MinValue)
                throw new ArgumentException("Неправильна дата прийняття на роботу!");

            hireDate = value;
        }
    }

    public Worker(string name, int age, decimal salary, DateTime hireDate)
    {
        Name = name;
        Age = age;
        Salary = salary;
        HireDate = hireDate;
    }

    public int GetExperience()
    {
        int years = DateTime.Now.Year - HireDate.Year;

        if (HireDate.Date > DateTime.Now.Date.AddYears(-years))
            years--;

        return years;
    }

    public override string ToString()
    {
        return "Працівник: " + Name +
               "\nВік: " + Age +
               "\nЗарплата: " + Salary +
               "\nДата прийняття: " + HireDate.ToString("dd.MM.yyyy") +
               "\nСтаж роботи: " + GetExperience() + " років";
    }
}

class Calculator
{
    public decimal Add(decimal a, decimal b)
    {
        return a + b;
    }

    public decimal Sub(decimal a, decimal b)
    {
        return a - b;
    }

    public decimal Mul(decimal a, decimal b)
    {
        return a * b;
    }

    public decimal Div(decimal a, decimal b)
    {
        if (b == 0)
            throw new DivideByZeroException("Ділити на нуль не можна!");

        return a / b;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            Worker[] workers = new Worker[5];

            Console.WriteLine("ВВЕДЕННЯ ДАНИХ ПРАЦІВНИКІВ");

            for (int i = 0; i < workers.Length; i++)
            {
                Console.WriteLine("\nПрацівник №" + (i + 1));

                Console.Write("Прізвище та ініціали: ");
                string name = Console.ReadLine();

                Console.Write("Вік: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Зарплата: ");
                decimal salary = decimal.Parse(
                    Console.ReadLine().Replace(',', '.'),
                    CultureInfo.InvariantCulture);

                Console.Write("Дата прийняття на роботу (дд.мм.рррр): ");
                DateTime hireDate = DateTime.ParseExact(
                    Console.ReadLine(),
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture);

                workers[i] = new Worker(name, age, salary, hireDate);
            }

            workers = workers.OrderBy(w => w.Name).ToArray();

            Console.WriteLine("\nСПИСОК ПРАЦІВНИКІВ ЗА АЛФАВІТОМ");

            foreach (Worker worker in workers)
            {
                Console.WriteLine("\n" + worker);
                Console.WriteLine("----------------------");
            }

            Console.Write("\nВведіть мінімальний стаж роботи: ");
            int experience = int.Parse(Console.ReadLine());

            Console.WriteLine("\nПРАЦІВНИКИ ЗІ СТАЖЕМ БІЛЬШЕ " + experience + " РОКІВ:");

            foreach (Worker worker in workers)
            {
                if (worker.GetExperience() > experience)
                {
                    Console.WriteLine(worker.Name);
                }
            }

            Calculator calculator = new Calculator();

            Console.WriteLine("\nКАЛЬКУЛЯТОР");

            Console.Write("Введіть перше число: ");
            decimal a = decimal.Parse(
                Console.ReadLine().Replace(',', '.'),
                CultureInfo.InvariantCulture);

            Console.Write("Введіть друге число: ");
            decimal b = decimal.Parse(
                Console.ReadLine().Replace(',', '.'),
                CultureInfo.InvariantCulture);

            Console.WriteLine("\nВиберіть операцію:");
            Console.WriteLine("1 - Додавання");
            Console.WriteLine("2 - Віднімання");
            Console.WriteLine("3 - Множення");
            Console.WriteLine("4 - Ділення");

            Console.Write("Ваш вибір: ");
            int choice = int.Parse(Console.ReadLine());

            decimal result;

            switch (choice)
            {
                case 1:
                    result = calculator.Add(a, b);
                    break;

                case 2:
                    result = calculator.Sub(a, b);
                    break;

                case 3:
                    result = calculator.Mul(a, b);
                    break;

                case 4:
                    result = calculator.Div(a, b);
                    break;

                default:
                    throw new ArgumentException("Неправильно вибрана операція!");
            }

            Console.WriteLine("Результат: " + result);
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Помилка формату: " + ex.Message);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }
}
