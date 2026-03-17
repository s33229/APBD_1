Calculator calculator = new();

while (true)
{
    Console.Write("::>> " + calculator.GetResult());

    string? line = Console.ReadLine() ?? throw new Exception("Invalid Input");

    switch(Input.GetAction(line))
    {
        case Calculator.Action.ADD:
            calculator.Add(Input.GetNumber(line));
            break;
        case Calculator.Action.SUBTRACT:
            calculator.Subtract(Input.GetNumber(line));
            break;
        case Calculator.Action.MULTIPLY:
            calculator.Multiply(Input.GetNumber(line));
            break;
        case Calculator.Action.DIVIDE:
            calculator.Divide(Input.GetNumber(line));
            break;
        case Calculator.Action.MODULO:
            calculator.Modulo(Input.GetNumber(line));
            break;
        case Calculator.Action.POWER:
            calculator.Power(Input.GetNumber(line));
            break;
    }

}
