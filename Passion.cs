using System;

public class Kata
{
  public static string HowMuchILoveYou(int nb_petals)
  {
    string[] words = new string[6]{"I love you","a little","a lot","passionately","madly","not at all"};
    if(nb_petals <= 6){
      return words[nb_petals-1];
      }
    else{
    return words[(nb_petals-1) % words.Length];
      }
  }
}