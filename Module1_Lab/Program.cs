using System;
using System.Collections.Generic;
abstract class Employee
{
    public string Name { get; set; }
    public int EmployeeId { get; set; }
    public string Position { get; set; }
    public Employee(string name, int id, string position)
    {
        Name = name;
        EmployeeId = id;
        Position = position;
    }
    public abstract decimal CalculateSalary();
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"ID:{EmployeeId}, Имя:{Name}, Должность:{Position}, Зарплата:{CalculateSalary()}");
    }
}
class Worker : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }
    public Worker(string name, int id, string position, decimal hourlyRate, int hoursWorked) : base(name, id, position)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }
    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}
class Manager : Employee
{
    public decimal BaseSalary { get; set; }
    public decimal Bonus { get; set; }
    public Manager(string name, int id, string position, decimal baseSalary, decimal bonus) : base(name, id, position)
    {
        BaseSalary = baseSalary;
        Bonus = bonus;
    }
    public override decimal CalculateSalary()
    {
        return BaseSalary + Bonus;
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>
        {
            new Worker("Иван",1,"Слесарь",500m,160),
            new Worker("Ольга",2,"Кассир",400m,180),
            new Manager("Сергей",3,"Менеджер отдела",80000m,15000m),
            new Manager("Мария",4,"Руководитель проекта",100000m,25000m)
        };
        Console.WriteLine("Список сотрудников и их зарплаты:\n");
        foreach (var emp in employees) emp.DisplayInfo();
    }
}