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
        bool conversion = int.TryParse(Console.ReadLine(),out int numberOfPeople);
        List<string> players = new List<string>{};
        while(players.Count <= numberOfPeople)
        {
            Console.WriteLine($"***Enter player {players.Length + 1} name***");
            string nameOfPlayer = Console.ReadLine();
            players.Add(nameOfPlayer);
        }
        Console.WriteLine(players);
    }
}


