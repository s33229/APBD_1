class Calculator
{
    double result;

    public enum Action
    {
        ADD='+', SUBTRACT='-', MULTIPLY='*', DIVIDE='/', MODULO='%', POWER='^'
    }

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

    public Calculator Modulo(double x)
    {
        result %= x;
        return this;
    }

    public Calculator Power(double x)
    {
        result = Math.Pow(result, x);
        return this;
    }

    public double GetResult()
    {
        return result;
    }
}
