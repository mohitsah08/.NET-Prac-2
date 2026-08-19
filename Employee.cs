using System;

interface IPayroll
{
double CalculateSalary();
}

class Employee
{
protected int empId;
protected string empName;

public Employee(int id, string name)
{
empId = id;
empName = name;
}

public void Display()
{
Console.WriteLine("Employee ID : " + empId); Console.WriteLine("Employee Name : " + empName);
}
}
class FullTimeEmployee : Employee, IPayroll
{
private double monthlySalary;

public FullTimeEmployee(int id, string name, double salary)
: base(id, name)
{
monthlySalary = salary;
}

public double CalculateSalary()
 
{
return monthlySalary;
}
}

class PartTimeEmployee : Employee, IPayroll
{
private int hoursWorked; private double hourlyRate;

public PartTimeEmployee(int id, string name, int hours, double rate)
: base(id, name)
{
hoursWorked = hours; hourlyRate = rate;
}
public double CalculateSalary()
{
return hoursWorked * hourlyRate;
}
}

class Program
{
static void Main(string[] args)
{
Employee emp;

IPayroll payroll1 = new FullTimeEmployee(101, "Ashik", 50000); emp = (Employee)payroll1;
emp.Display();
Console.WriteLine("Salary : ₹" + payroll1.CalculateSalary()); Console.WriteLine();
IPayroll payroll2 = new PartTimeEmployee(102, "Rahul", 80, 250); emp = (Employee)payroll2;
emp.Display();
Console.WriteLine("Salary : ₹" + payroll2.CalculateSalary());

Console.ReadKey();
}
}
