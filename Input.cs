class Input
{
    public static Calculator.Action GetAction(string line)
    {
        if(String.IsNullOrEmpty(line)) throw new Exception("Input is empty");

        char operation = line.First();

        if(!Enum.GetValues(typeof(Calculator.Action)).Cast<int>().Contains(operation))
        {
            throw new Exception("Unknown Operation");
        }

        return (Calculator.Action) operation;
    }

    public static double GetNumber(string line)
    {
        string number = line.Remove(0, 1);

        return double.Parse(number);
    }
}
