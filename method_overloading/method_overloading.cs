using System;


class Calculator
{
    // Method overloading: same method name with different parameters
    // This class demonstrates method overloading
    // by defining multiple Add methods

    // Add two integers
    public int Add(int a, int b)
    {
        return a + b;
    }

    // Add three integers
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    // Add two doubles
    public double Add(double a, double b)
    {
        return a + b;
    }
}

class Program
{
    static void Main()
    {
        // Create an instance of above Calculator class
        Calculator calc = new();

        // Call the Add methods with different parameters
        Console.WriteLine("Method Overloading Example:");

        // Call Add with two integers
        Console.Write("(2, 3) -> Add(int, int): ");
        Console.WriteLine(calc.Add(2, 3));

        // Call Add with three integers
        Console.Write("(2, 3, 4) -> Add(int, int, int): ");
        Console.WriteLine(calc.Add(2, 3, 4));

        // Call Add with two doubles
        Console.Write("(2.5, 3.7) -> Add(double, double): ");
        Console.WriteLine(calc.Add(2.5, 3.7));
    }
}