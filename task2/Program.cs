






class Program
{
    static void Main()
    {
        Console.Write("Введите радиус окружности: ");
        double radius = Convert.ToDouble(Console.ReadLine());

        Circle circle = new Circle(radius);

        Console.WriteLine($"Радиус: {circle.GetRadius()}");
        Console.WriteLine($"Площадь: {circle.GetArea()}");
        Console.WriteLine($"Диаметр: {circle.GetDiameter()}");
        Console.WriteLine($"Длина окружности: {circle.GetCircumference()}");

        Console.ReadLine();
    }
}