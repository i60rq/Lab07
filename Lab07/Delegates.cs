namespace Lab07;

public class Delegates
{
    delegate double Func(double a, double b);
    public delegate bool StringPredicate(string s);
    public delegate bool SPred(string s);
    public static void Run()
    {
        StringPredicate pred = Predicate;
        Console.WriteLine(pred("abcdef"));
        Func op = Add;
        Console.WriteLine(op(2, 4));
        op = Multiply;
        Console.WriteLine(op(3, 4.5));
        Func[] operators = { Add, Subtract, Multiply };
        foreach (var op1 in operators)
        {
            Console.WriteLine(op1(2,3));
        }
    }

    public static bool Predicate(string s)
    {
        if (s.Length > 5)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static IEnumerable<string> Filter(IEnumerable<string> strings, StringPredicate predicate)
    {
        foreach (var str in strings)
        {
            if (predicate(str))
            {
                yield return str;
            }
        }
    }

    public static void FilterDemo()
    {
        List<string> names = ["adam", "robert", "ewa", "alina", "piotr"];
        var result = Filter(names, Predicate);
        Console.WriteLine(string.Join(",", result));
        result = Filter(names, delegate(string name) { return name.Length < 5; });
        result = Filter(names, delegate(string name) { return name.EndsWith("a"); });
        Console.WriteLine(string.Join(",", result));
    }
    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    public static double Multiply(double a, double b)
    {
        return a * b;
    }
}