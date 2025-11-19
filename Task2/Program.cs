

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        calc.PrintWelcome();

        int sum = calc.Add(10, 20);
        int product1 = calc.Multiply(5, 4);
        int product2 = calc.Multiply(7);

        Console.WriteLine("Addition Result: " + sum);
        Console.WriteLine("Multiplication Result 1: " + product1);
        Console.WriteLine("Multiplication Result 2: " + product2);
    }
}
