using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        Console.WriteLine("This is the Shapes Project.");

        shapes.Add(new Square("Red", 3));
        shapes.Add(new Rectangle("blue", 3, 4));
        shapes.Add(new Circle("green", 8.5));
        
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The color: {shape.GetColor()} shape has an area {shape.GetArea()}");
        }

    }
}