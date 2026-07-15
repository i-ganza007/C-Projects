using System;
using System.Collections.Generic;

namespace ImposterGame;


public class ImposterGame{}


public class Imposter
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Imposter World!");
        Console.WriteLine("******************************");
        Console.WriteLine("***How many people are playing?***");
        Random rnd = new();
        Random word = new();

        bool conversion = int.TryParse(Console.ReadLine(),out int numberOfPeople);
        int imposter = rnd.Next(numberOfPeople);
        List<string> players = new List<string>{};
        string[] words = {"avocado","classroom","blood","wedding","reading","mixture","media","penalty","grandmother","hearing","piano"};
        int wordSpecial = word.Next(0,words.Length);

        while(players.Count < numberOfPeople)
        {
            Console.WriteLine($"***Enter player {players.Count + 1} name***");
            string nameOfPlayer = Console.ReadLine() ?? "";
            players.Add(nameOfPlayer);
            if(players.Count == imposter+1)
            {
                Console.WriteLine($"***{nameOfPlayer} is the Imposter!***");
            }
            else
            {
                Console.WriteLine($"Your word is {words[wordSpecial]}");
            }
        }
        Console.WriteLine(players);
    }
}


