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
}
