public interface IShape
{
    double CalculateArea();
}

public class Circle : IShape
{
    private double radius;

    public Circle(double radius)
    {
        if (radius < 0) throw new ArgumentException();
        this.radius = radius;
    }

    public double CalculateArea()
    {
        return Math.PI * radius * radius;
    }
}

public class Rectangle : IShape
{
    private double w, h;

    public Rectangle(double w, double h)
    {
        if (w < 0 || h < 0) throw new ArgumentException();
        this.w = w;
        this.h = h;
    }

    public double CalculateArea()
    {
        return w * h;
    }
}

public class Logger
{
    public void Log(string msg)
    {
        Console.WriteLine(msg);
    }
}

public class ShapeService
{
    private Logger logger = new Logger();

    public void Process(IShape shape)
    {
        double area = shape.CalculateArea();
        logger.Log("Area = " + area);
    }
}
