

public class Circle
{
    private double radius;
    
    private const double PI = 3.14;

    public Circle()
    {
        radius = 0.0;
    }

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public void SetRadius(double radius)
    {
        this.radius = radius;
    }

    public double GetRadius()
    {
        return radius;
    }

    public double GetArea()
    {
        return PI * radius * radius;
    }

    public double GetDiameter()
    {
        return radius * 2;
    }

    public double GetCircumference()
    {
        return 2 * PI * radius;
    }
}