using System;

public class Kata
{   
  public static string NameShuffler(string str)
  {
    //your code here...
    var name_arr = str.Split(' ');
    Array.Reverse(name_arr);
    return String.Join(" ",name_arr);
  }
}