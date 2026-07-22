using System;

namespace Program;

public class Program
{
    public static void Main(string[] args)
    {
        Battery batt1 = new("Iphone");
        // batt1.BatteryLow += (sender, msg) => Console.WriteLine(msg);
    }
}

public class Battery
{
    public event EventHandler<string> BatteryLow = (sender, msg) => Console.WriteLine(msg);
    public int Battery_percentage{get;private set;} = 100;
    public string name_phone{get;set;}
    public Battery(string name)
    {
        name_phone = name;
        Battery_percentage -= 90;
        if(Battery_percentage < 20)
        {
            Update_battery($"Battery is very low at {Battery_percentage}% on {name_phone}");
        }
    }

    public void Update_battery(string msg)
    {
       BatteryLow?.Invoke(this,msg);
    }
}