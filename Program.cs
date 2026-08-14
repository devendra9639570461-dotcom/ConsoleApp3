using System;
using System.Collections.Generic;

// 1. StudentUtility
static class StudentUtility
{
    public static double Percentage(double obtained, double total)
    {
        return (obtained / total) * 100;
    }

    public static string Grade(double percentage)
    {
        if (percentage >= 90) return "A+";
        if (percentage >= 80) return "A";
        if (percentage >= 70) return "B";
        if (percentage >= 60) return "C";
        if (percentage >= 50) return "D";
        return "F";
    }

    public static double Attendance(double present, double total)
    {
        return (present / total) * 100;
    }
}


// 2. BankAccount
class BankAccount
{
    string accountNumber, holderName;
    double balance;

    public BankAccount(string accNo, string name, double bal)
    {
        accountNumber = accNo;
        holderName = name;
        balance = bal;
    }

    public void Deposit(double amount)
    {
        balance += amount;
    }

    public void Withdraw(double amount)
    {
        if (amount <= balance)
            balance -= amount;
        else
            Console.WriteLine("Insufficient Balance");
    }

    public void Display()
    {
        Console.WriteLine("Account Number : " + accountNumber);
        Console.WriteLine("Holder Name    : " + holderName);
        Console.WriteLine("Balance        : " + balance);
    }
}


// 3. Abstract Shape
abstract class Shape
{
    public abstract double CalculateArea();
}

class Circle : Shape
{
    double radius;

    public Circle(double r)
    {
        radius = r;
    }

    public override double CalculateArea()
    {
        return Math.PI * radius * radius;
    }
}

class Rectangle : Shape
{
    double length, width;

    public Rectangle(double l, double w)
    {
        length = l;
        width = w;
    }

    public override double CalculateArea()
    {
        return length * width;
    }
}


// 4. EmployeePayroll - sealed
sealed class EmployeePayroll
{
    public double Salary(double basic)
    {
        return basic;
    }

    public double Tax(double salary)
    {
        return salary * 0.10;
    }

    public double NetSalary(double salary)
    {
        return salary - Tax(salary);
    }
}


// 5. Vehicle - Partial Class
partial class Vehicle
{
    public string Number;
    public string Brand;
    public string Model;

    public Vehicle(string number, string brand, string model)
    {
        Number = number;
        Brand = brand;
        Model = model;
    }
}

partial class Vehicle
{
    public void Start()
    {
        Console.WriteLine("Vehicle Started");
    }

    public void Stop()
    {
        Console.WriteLine("Vehicle Stopped");
    }

    public void Display()
    {
        Console.WriteLine("Vehicle Number : " + Number);
        Console.WriteLine("Brand          : " + Brand);
        Console.WriteLine("Model          : " + Model);
    }
}


// 6. Student - Value Based Equality
class Student
{
    public int RollNumber;
    public string Name;
    public string Course;
    public int Semester;

    public Student(int roll, string name, string course, int sem)
    {
        RollNumber = roll;
        Name = name;
        Course = course;
        Semester = sem;
    }

    public override bool Equals(object obj)
    {
        Student s = obj as Student;

        return s != null &&
               RollNumber == s.RollNumber &&
               Name == s.Name &&
               Course == s.Course &&
               Semester == s.Semester;
    }

    public override int GetHashCode()
    {
        return RollNumber.GetHashCode();
    }
}


// Employee class for Question 7
class Employee
{
    public int Id;
    public string Name;

    public Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return "Employee ID: " + Id + ", Name: " + Name;
    }
}


// 7. Generic Repository
class Repository<T>
{
    List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}


// 8. University with Nested Department
class University
{
    public class Department
    {
        public string DepartmentName;
        public string HODName;
        public int FacultyMembers;

        public void Display()
        {
            Console.WriteLine("Department       : " + DepartmentName);
            Console.WriteLine("HOD              : " + HODName);
            Console.WriteLine("Faculty Members  : " + FacultyMembers);
        }
    }
}


// 9. ApplicationConfiguration
sealed class ApplicationConfiguration
{
    public string ConnectionString;
    public string ApplicationName;

    private ApplicationConfiguration()
    {
        ConnectionString =
            "Server=localhost;Database=UniversityDB;";
        ApplicationName =
            "University Management System";
    }

    static ApplicationConfiguration instance;

    public static ApplicationConfiguration GetInstance()
    {
        if (instance == null)
            instance = new ApplicationConfiguration();

        return instance;
    }
}


// 10. Notification
abstract class Notification
{
    public abstract void SendNotification();
}

class EmailNotification : Notification
{
    public override void SendNotification()
    {
        Console.WriteLine("Email Notification Sent");
    }
}

sealed class ImportantNotification : EmailNotification
{
    public void SendImportantNotification()
    {
        Console.WriteLine("Important Notification Sent");
    }
}


// =======================================================
// MAIN PROGRAM
// =======================================================

class Program
{
    static void Main()
    {
        Console.WriteLine("========================================");
        Console.WriteLine(" .NET FRAMEWORK LAB ASSIGNMENT - 3");
        Console.WriteLine("========================================");


        // Q1 StudentUtility
        Console.WriteLine("\n1. STUDENT UTILITY");

        double percentage =
            StudentUtility.Percentage(425, 500);

        Console.WriteLine("Percentage : " + percentage + "%");
        Console.WriteLine("Grade      : " +
            StudentUtility.Grade(percentage));
        Console.WriteLine("Attendance : " +
            StudentUtility.Attendance(85, 100) + "%");


        // Q2 BankAccount
        Console.WriteLine("\n2. BANK ACCOUNT");

        BankAccount account =
            new BankAccount("ACC101", "Devendra Kumar", 10000);

        account.Deposit(5000);
        account.Withdraw(2000);
        account.Display();


        // Q3 Shape
        Console.WriteLine("\n3. SHAPE");

        Shape circle = new Circle(5);
        Shape rectangle = new Rectangle(10, 5);

        Console.WriteLine("Circle Area    : " +
            circle.CalculateArea());

        Console.WriteLine("Rectangle Area : " +
            rectangle.CalculateArea());


        // Q4 Employee Payroll
        Console.WriteLine("\n4. EMPLOYEE PAYROLL");

        EmployeePayroll payroll =
            new EmployeePayroll();

        double salary = payroll.Salary(50000);

        Console.WriteLine("Salary     : " + salary);
        Console.WriteLine("Tax        : " + payroll.Tax(salary));
        Console.WriteLine("Net Salary : " +
            payroll.NetSalary(salary));


        // Q5 Vehicle
        Console.WriteLine("\n5. VEHICLE - PARTIAL CLASS");

        Vehicle vehicle =
            new Vehicle("UP80AB1234", "Toyota", "Fortuner");

        vehicle.Display();
        vehicle.Start();
        vehicle.Stop();


        // Q6 Student Equality
        Console.WriteLine("\n6. STUDENT VALUE-BASED EQUALITY");

        Student student1 =
            new Student(101, "Devendra", "MCA", 2);

        Student student2 =
            new Student(101, "Devendra", "MCA", 2);

        Console.WriteLine("Student 1 : " +
            student1.Name);

        Console.WriteLine("Student 2 : " +
            student2.Name);

        Console.WriteLine("Both are equal : " +
            student1.Equals(student2));


        // Q7 Generic Repository
        Console.WriteLine("\n7. GENERIC REPOSITORY");

        Repository<Student> studentRepository =
            new Repository<Student>();

        studentRepository.Add(student1);

        Student s =
            studentRepository.Get(0);

        Console.WriteLine("Student : " +
            s.Name + " - " + s.Course);


        Repository<Employee> employeeRepository =
            new Repository<Employee>();

        employeeRepository.Add(
            new Employee(501, "Rahul"));

        Employee e =
            employeeRepository.Get(0);

        Console.WriteLine(e);


        // Q8 University Department
        Console.WriteLine("\n8. UNIVERSITY DEPARTMENT");

        University.Department department =
            new University.Department();

        department.DepartmentName =
            "Computer Science";

        department.HODName =
            "Dr. Sharma";

        department.FacultyMembers = 25;

        department.Display();


        // Q9 Application Configuration
        Console.WriteLine("\n9. APPLICATION CONFIGURATION");

        ApplicationConfiguration config =
            ApplicationConfiguration.GetInstance();

        Console.WriteLine("Application Name : " +
            config.ApplicationName);

        Console.WriteLine("Connection String : " +
            config.ConnectionString);


        // Q10 Notification
        Console.WriteLine("\n10. NOTIFICATION");

        Notification notification =
            new EmailNotification();

        notification.SendNotification();

        ImportantNotification important =
            new ImportantNotification();

        important.SendNotification();
        important.SendImportantNotification();


        Console.WriteLine("\n========================================");
        Console.WriteLine("ALL 10 QUESTIONS EXECUTED SUCCESSFULLY");
        Console.WriteLine("========================================");

        Console.ReadLine();
    }
}
