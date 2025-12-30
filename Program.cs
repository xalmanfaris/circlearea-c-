using System;

interface Shape
{
    double GetArea();
}

class Circle : Shape
{
    public double Radius { get; set; }

    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class Rectangle : Shape
{
    public double Length { get; set; }
    public double Width { get; set; }

    public double GetArea()
    {
        return Length * Width;
    }
}

class Square : Shape
{
    public double Side { get; set; }

    public double GetArea()
    {
        return Side * Side;
    }
}

class Program
{
    static void Main()
    {
        Shape circle = new Circle { Radius = 5 };
        Shape rectangle = new Rectangle { Length = 4, Width = 6 };
        Shape square = new Square { Side = 3 };

        Console.WriteLine($"Circle Area: {circle.GetArea()}");
        Console.WriteLine($"Rectangle Area: {rectangle.GetArea()}");
        Console.WriteLine($"Square Area: {square.GetArea()}");
    }
}
