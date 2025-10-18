using System;

public class Kata
{
    public string Rps(string p1, string p2)
    {
        if (p1 == p2) return "Draw!";

        if ((p1 == "rock" && p2 == "scissors") ||
            (p1 == "scissors" && p2 == "paper") ||
            (p1 == "paper" && p2 == "rock"))
        {
            return "Player 1 won!";
        }

        return "Player 2 won!";
    }
}


class Program
{
    static void Main()
    {
        Kata game = new Kata();
        Console.WriteLine(game.Rps("rock", "scissors")); // Player 1 won!
        Console.WriteLine(game.Rps("rock", "rock")); // Player 1 won!
    }
}
