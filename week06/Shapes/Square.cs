using System.Reflection.Metadata.Ecma335;

class Square : Shape
{
    double _side;

    public Square(String color, double side) : base(color)
    {
        _side = side;
    }

    public override double GetArea()
    {
        return _side * _side;
    }
}