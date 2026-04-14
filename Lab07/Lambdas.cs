namespace Lab07;

public class Lambdas
{
    public static void Demo()
    {
        Predicate<string> inLongerThen5 = (s) => s.Length > 5;
        Predicate<int> a = l => l % 2 == 0;
        Func<double, double> b = k => k * k;
        Action<int, int> c = (c1, c2) => Console.WriteLine($"{c1+c2}");
        Console.WriteLine(a(4));
        Console.WriteLine(b(3));
        c(2, 5);
    }
    
}