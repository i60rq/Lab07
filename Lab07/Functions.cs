namespace Lab07;

public class Functions
{
    public static void FuncDemo()
    {
        Func<double, double, double> func = Add;
        Console.WriteLine(func(1.5, 2.5));
        Func<double, double> s = Square;
        Func<IEnumerable<string>, int> c = Count;
        Func<int> a = ABC;
    }
    
    public static double Add(double x, double y)
    {
        return x + y;
    }

    public static double Square(double x)
    {
        return x * x;
    }

    public static int Count(IEnumerable<string> strings)
    {
        return strings.Count();
    }

    public static int ABC()
    {
        return 0;
    }
}