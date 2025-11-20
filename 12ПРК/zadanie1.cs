using System;

namespace PersonnelAccountingSystem
{
    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public Employee(string name, string position, decimal salary, DateTime hireDate)
        {
            Name = name;
            Position = position;
            Salary = salary;
            HireDate = hireDate;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Сотрудник: {Name}");
            Console.WriteLine($"Должность: {Position}");
            Console.WriteLine($"Зарплата: {Salary:C}");
            Console.WriteLine($"Дата приема: {HireDate:dd.MM.yyyy}");
        }
    }
    public class Manager : Employee
    {
        public int TeamSize { get; set; }
        public Manager(string name, decimal salary, DateTime hireDate, int teamSize)
            : base(name, "Менеджер", salary, hireDate)
        {
            TeamSize = teamSize;
        }
        public void ConductMeeting()
        {
            Console.WriteLine($"{Name} проводит собрание для команды из {TeamSize} человек.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Размер команды: {TeamSize} человек");
        }
    }
    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }

        public Developer(string name, decimal salary, DateTime hireDate, string programmingLanguage)
            : base(name, "Разработчик", salary, hireDate)
        {
            ProgrammingLanguage = programmingLanguage;
        }
        public void WriteCode()
        {
            Console.WriteLine($"{Name} пишет код на {ProgrammingLanguage}.");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Язык программирования: {ProgrammingLanguage}");
        }
    }
    public class Director : Employee
    {
        public string Department { get; set; }

        public Director(string name, decimal salary, DateTime hireDate, string department)
            : base(name, "Директор", salary, hireDate)
        {
            Department = department;
        }
        public void ApproveBudget()
        {
            Console.WriteLine($"{Name} утверждает бюджет для отдела {Department}.");
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Отдел: {Department}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new Manager("Иван Петров", 80000, new DateTime(2020, 5, 15), 10);
            var developer = new Developer("Анна Сидорова", 120000, new DateTime(2021, 3, 20), "C#");
            var director = new Director("Олег Николаев", 200000, new DateTime(2018, 1, 10), "IT");
            manager.DisplayInfo();
            manager.ConductMeeting();
            Console.WriteLine();
            developer.DisplayInfo();
            developer.WriteCode();
            Console.WriteLine();
            director.DisplayInfo();
            director.ApproveBudget();
            Console.WriteLine();

            Employee[] employees = { manager, developer, director };
            foreach (var employee in employees)
            {
                Console.WriteLine($"\n--- {employee.GetType().Name} ---");
                employee.DisplayInfo();
                if (employee is Manager mgr)
                    mgr.ConductMeeting();
                else if (employee is Developer dev)
                    dev.WriteCode();
                else if (employee is Director dir)
                    dir.ApproveBudget();
            }
        }
    }
}
