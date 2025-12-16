

while (true)
{
    Console.WriteLine("Enter number 1:");
    int num1 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Enter operation:");
    char operation = Convert.ToChar(Console.ReadLine());

    Console.WriteLine("Enter number 2:");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Calculator calculator = new Calculator(num1, num2);
    switch(operation)
    {
        case '+':
            Console.WriteLine($"Result: {calculator.Sum()}");
            break;
        case '-':
            Console.WriteLine($"Result: {calculator.Subtract()}");
            break;
        case '*':
            Console.WriteLine($"Result: {calculator.Multiply()}");
            break;
        case '/':
            Console.WriteLine("Result: " + calculator.Divide());
            break;
        default:
            Console.WriteLine("Invalid operation.");
            break;
    }
}