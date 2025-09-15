using Newtonsoft.Json.Linq;
using Spectre.Console;
using System.Diagnostics;

public class TriviaGame
{
    public List<Question> Questions { get; set; } = new List<Question>();
    public List<Player> Players { get; set; } = new List<Player>();

    public int Turn { get; set; }

    public int NumQuestions { get; set; }

    public int NumPlayers { get; set; }

    public Difficulties Difficulty { get; set; }

    public Categories Category { get; set; }


    public TriviaGame(int numQuestions = 10, int numPlayers = 1, string difficultyInput = "All", string categoryInput = "All")
    {
        NumQuestions = numQuestions;
        NumPlayers = numPlayers;

        if (!Enum.TryParse(difficultyInput, true, out Difficulties difficulty))
        {
            AnsiConsole.MarkupLine("[red]Invalid difficulty, deafaulting to all\n");
            difficulty = Difficulties.easy;

            //Here, it's good to include error handling, but instead of defaulting to a certain category/
            //difficulty from an invalid input, you could display the options the user has to pick from again,
            //and repeat this behavior until they pick a valid one
        }
        Difficulty = difficulty;

        if (!Enum.TryParse(categoryInput, true, out Categories category))
        {
            AnsiConsole.MarkupLine("[red]Invalid category, deafaulting to all[/]\n");
            category = Categories.All;
        }
        Category = category;
    }

    public bool IsOver() => Turn >= Questions.Count;


    public async Task MakeGame()
    {

        for (int i = 0; i < NumPlayers; i++)
        {
            AnsiConsole.Write(
                 new Panel(new Markup($"[bold yellow]ENTER PLAYER {i+1}'S NAME:[/]"))
                    .Border(BoxBorder.Square)
                    .BorderStyle(new Style(Color.Yellow))
    );
            string? name = Console.ReadLine();
            Players.Add(new Player(name));
        }

        using var client = new HttpClient();
        string url = $"https://opentdb.com/api.php?amount={NumQuestions}";

        //It could be beneficial to hardcode the set part of this API call as a const
        //string. For example, something like this:

        const string new_url = "https://opentdb.com/api.php?amount=";

        //Then anytime you have to use this part you just build a new string on top of new_url.
        //Not necessary, just a possible change.

        if (Category != Categories.All)
        {
            url += $"&category={(int)Category}";
        }

        if (Difficulty != Difficulties.all)
        {
            url += $"&difficulty={Difficulty}";
        }

        url += "&type=multiple";

        string json = await client.GetStringAsync(url);

        var data = Newtonsoft.Json.Linq.JObject.Parse(json);
        var results = data["results"];

        Questions = new List<Question>();

        foreach (var q in results)
        {
            string correct = System.Net.WebUtility.HtmlDecode((string)q["correct_answer"]);

            var incorrect = new List<string>();
            foreach (var a in q["incorrect_answers"])
            {
                incorrect.Add(System.Net.WebUtility.HtmlDecode((string)a));
            }

            var options = new List<string>(incorrect);
            Random random = new Random();
            int randomInsert = random.Next(0, 4);

            if (randomInsert == 3)
            {
                options.Add(correct);
            }
            //You could remove this if/else block entirely and only have "options.Insert(randomInsert, correct);" for
            //more concise code. However, as is this logic does work great
            else
            {
                options.Insert(randomInsert, correct);
            }

            string questionText = System.Net.WebUtility.HtmlDecode((string)q["question"]);
            Questions.Add(new Question(
                  questionText,
                  correct,
                  options.ToArray(),
                  this.Category,
                  this.Difficulty
              ));

        }
    }
    
    public bool MakeGuess(string guess, Player player, Question question)
    {
        if (!new[] { "1", "2", "3", "4" }.Contains(guess))
        {
            //You could include a console output saying the user didn't guess a possible correct answer, 
            //and have them reguess until they give a valid input. For example, include:
            Console.WriteLine("Please choose a valid answer choice (1-4).");

            return false;
        }

        int guessInt = int.Parse(guess) - 1;

        bool isCorrect = question.Options[guessInt] == question.CorrectAnswer;
        player.updateScore(isCorrect);
        return true;
    }
}


