class Calculator
{
    double result;

    public Calculator Add(double x)
    {
        result += x;
        return this;
    }


    public Calculator Subtract(double x)
    {
        result -= x;
        return this;
    }

    public Calculator Multiply(double x)
    {
        result *= x;
        return this;
    }

    public Calculator Divide(double x)
    {
        result /= x;
        return this;
    }

    public double GetResult()
    {
        return result;
    }
}
