public class Kata
{
    public static bool Feast(string beast, string dish)
    {
        string new_beast = beast.Replace(" ","");
      string new_dish = dish.Replace(" ","");
      return new_beast[0] == new_dish[0] && new_beast[^1] == new_dish[^1];
    }
}