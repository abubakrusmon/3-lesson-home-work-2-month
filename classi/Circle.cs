public class Circle
{
    private double radius;
    private double pi = 3.14;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public Circle()
    {
        radius = 0.0;
    }

    public void Setradius(double radius)
    {
        this.radius = radius;
    }

    public double Getradius()
    {
        return radius;
    }

    public double Getare()
    {
        return pi * radius * radius;
    }

    public double GetDiameter()
    {
        return radius * 2;
    }

    public double GetCircumference()
    {
        return 2 * pi * radius;
    }
}