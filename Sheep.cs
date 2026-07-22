using System;
using System.Text;

public static class Kata
{
  public static string CountSheep(int n)
  {
    StringBuilder sb = new StringBuilder("");
    for(int i=1;i<=n;i++){
      sb.Append($"{i} sheep...");
    }
    return sb.ToString();
  }
}