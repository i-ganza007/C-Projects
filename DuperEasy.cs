using System;

public class Kata
{
    public static string Problem(string a)
    {
        if (double.TryParse(a, out double conversion))
        {
            return ((conversion * 50) + 6).ToString();
        }

        return "Error";
    }
}