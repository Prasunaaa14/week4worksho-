using Task5;

class Program
{
    static void Main(string[] args)
    {
        // --- ENUM PART ---
        Console.Write("Enter a day: ");
        string inputDay = Console.ReadLine().ToLower();

        if (inputDay == "friday" || inputDay == "saturday")
        {
            Console.WriteLine("It is: Weekend");
        }
        else
        {
            Console.WriteLine("It is: Weekday");
        }

        // --- RECORD PART ---
        Book book1 = new Book("C# Basics", "John Doe", 29.99);

        Book book2 = book1 with { title = "Advanced C#", price = 49.99 };

        Console.WriteLine("\nFirst Book Object:");
        Console.WriteLine(book1);

        var (t, a, p) = book2;
        Console.WriteLine("\nDeconstructed Values:");
        Console.WriteLine("Title: " + t);
        Console.WriteLine("Author: " + a);
        Console.WriteLine("Price: " + p);
    }
}