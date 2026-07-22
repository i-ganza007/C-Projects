using System;
namespace Solution
{
  public static class Program
  {
    public static string StringsSum(string s1, string s2)
    {
      // Write your solution here.
      int.TryParse(s1,out int s1Int);
      int.TryParse(s2,out int s2Int);
      return $"{s1Int + s2Int}";
    }
  }
}