using System;
using Task1;

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student();
        Student s2 = new Student();

        s1.name = "Prasuna";
        s1.age = 20;
        s1.address = "Kathmandu";

        s2.name = "Verish";
        s2.age = 25;
        s2.address = "Pokhara";

        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        Console.WriteLine("\nStudent 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        Console.WriteLine("\nSchool: " + Student.school);
    }
}
