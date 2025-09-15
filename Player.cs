using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Looks great, I like how you seperated logic and included player as its own class to seperate
//where things are defined. Great job!
public class Player
{
    public string Name { get; set; }
    public int Score { get; set; }

    private static int _numberOfPlayers = 0;

    public Player(string name)
    {
        Name = name;
        Score = 0;
        _numberOfPlayers++;
    }
    public void updateScore (bool isCorrect)
    {
        if (isCorrect) Score++;
    }
}