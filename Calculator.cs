class Calculator
{
    double result;

    public Calculator Add(double x)
    {
        result += x;
        return this;
    }

    public double GetResult()
    {
        return result;
    }
}
