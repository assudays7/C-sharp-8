


public class Calculator
{
    private int _number1;
    private int _number2;

    public Calculator(int number1, int number2)
    {
        _number1 = number1;
        _number2 = number2;
    }

    public int Sum()
    {
        return _number1 + _number2;
    }

    public int Subtract()
    {
        return _number1 - _number2;
    }

    public int Multiply()
    {
        return _number1 * _number2;
    }

    public double Divide()
    {
        if (_number2 == 0)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
            return double.NaN;
        }

        return _number1 / (double)_number2;
    }
}