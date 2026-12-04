using System.Runtime.CompilerServices;
using System.Text.Json;
class GoalManager
{
    List<Goal> _goals;
    int _score;

    String _defaultFileName = "goals.json";

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

  
    public void Start()
    {
        bool quit = false;
        Console.Clear();

        do
        {

            do
            {
                Console.WriteLine($"You have {_score} points.");
                Console.WriteLine();

                Console.WriteLine("Menu Options:");
                Console.WriteLine(" 1. Create New Goal");
                Console.WriteLine(" 2. List Goals");
                Console.WriteLine(" 3. Save Goals");
                Console.WriteLine(" 4. Load Goals");
                Console.WriteLine(" 5. Record Event");
                Console.WriteLine(" 6. Quit");
                Console.Write("Select a choice from the menu: ");
                String userInput = Console.ReadLine();
                if (int.TryParse(userInput, out int value))
                {
                    int menuItem = int.Parse(userInput);
                    if (menuItem == 1)
                    {
                        CreateGoal();
                        break;
                    }
                    else if (menuItem == 2)
                    {
                        ListGoalDetails();
                        break;
                    }
                    else if (menuItem == 3)
                    {
                        SaveGoals();
                        break;
                    }
                    else if (menuItem == 4)
                    {
                        LoadGoals();
                        break;
                    }
                    else if (menuItem == 5)
                    {
                        RecordEvent();
                        break;
                    }
                    else if (menuItem == 6)
                    {
                        quit = true;
                        break;
                    }
                }
            } while (true);

        } while (!quit);


    }
 
    public void RecordEvent()
    {
        if ( _goals.Count() == 0)
        {
            return;
        }
        Console.WriteLine();
        Console.WriteLine("The goals are:");
        int cnt = 0;
        foreach (Goal goal in _goals)
        {
            cnt++;
            Console.WriteLine($"{cnt}. {goal.GetGoalName()}");
        }
        do
        {
            Console.Write("Which goal did you accomplish: ");
            String userInput = Console.ReadLine();
            if (int.TryParse(userInput, out int value))
            {
                int menuItem = int.Parse(userInput);
                if (menuItem > 0 && menuItem <= _goals.Count())
                {
                    Goal goalDone = _goals[menuItem - 1];
                    if ( !goalDone.IsComplete())
                    {
                        goalDone.RecordEvent();
                        _score += goalDone.GetPoints();
                        Console.WriteLine($"Congratulations! You have earned {goalDone.GetPoints()} points!");
                        Console.WriteLine();
                    }
                    break;
                }
            }
        } while (true);

    }

    public void ListGoalDetails()
    {
        Console.WriteLine();
        Console.WriteLine("The goals are:");
        int cnt = 0;
        foreach(Goal goal in _goals)
        {
            cnt++;
            Console.WriteLine($"{cnt}. {(!goal.IsComplete() ? "[ ]" : "[x]")} {goal.GetDetailsString()}");
        }
        Console.WriteLine();
    }

    public void CreateGoal()
    {
        Goal goal = null;
        do
        {
            Console.WriteLine("The types of Goals are:");
            Console.WriteLine(" 1. Simple Goal");
            Console.WriteLine(" 2. Eternal Goal");
            Console.WriteLine(" 3. Checklist Goal");
            Console.WriteLine(" 4. Cancel");
            Console.Write("Select a choice from the menu: ");
            String userInput = Console.ReadLine();
            if (int.TryParse(userInput, out int value))
            {
                int menuItem = int.Parse(userInput);
                if (menuItem == 1)
                {
                    goal = new SimpleGoal();
                    break;
                }
                else if (menuItem == 2)
                {
                    goal = new EternalGoal();
                    break;
                }
                else if (menuItem == 3)
                {
                    goal = new ChecklistGoal();
                    break;
                }
                else if (menuItem == 4)
                {
                    return;
                }
            }
        } while (true);

        foreach (var (name, question) in goal.GetQuestions())
        {
            Console.Write(question + " ");
            string answer = Console.ReadLine();
            goal.SetValue(name, answer);
        }
        _goals.Add(goal);

    }

    
    public void SaveGoals()
    {
        Console.Write($"Enter name of file to save [{_defaultFileName}]: ");
        String userInput = Console.ReadLine();

        String fileName = _defaultFileName;
        if ( !String.IsNullOrWhiteSpace(userInput) )
        {
            fileName = userInput.Trim();
        }

        List<object> jsonGoals = new List<object>();
        foreach (Goal goal in _goals)
        {
            jsonGoals.Add( goal.GetJSONRepresentation() );
        }

        var goalsObj = new 
        {
            score = _score,
            goals = jsonGoals
        };

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine( JsonSerializer.Serialize( goalsObj) );
        }
    }
    
    public void LoadGoals()
    {
        Console.Write($"Enter name of file to load [{_defaultFileName}]: ");
        String userInput = Console.ReadLine();
        String fileName = _defaultFileName;
        if (!String.IsNullOrWhiteSpace(userInput))
        {
            fileName = userInput.Trim();
        }

        if (!File.Exists(fileName))
        {
            Console.WriteLine($"\nError:{fileName} does not exist.\n");
            return;
        }

        String content = File.ReadAllText(fileName);
        using JsonDocument doc = JsonDocument.Parse(content);
        JsonElement root = doc.RootElement;
        _score = root.GetProperty("score").GetInt32();

        _goals.Clear();
        foreach (JsonElement goal in root.GetProperty("goals").EnumerateArray() )
        {
            String goalType = goal.GetProperty("goalType").GetString();
            if (goalType == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(
                    goal.GetProperty("shortName").GetString(),
                    goal.GetProperty("description").GetString(),
                    goal.GetProperty("points").GetInt32(),
                    goal.GetProperty("isComplete").GetBoolean()
                ));
            }
            else if (goalType == "EternalGoal")
            {
                _goals.Add(new EternalGoal(
                    goal.GetProperty("shortName").GetString(),
                    goal.GetProperty("description").GetString(),
                    goal.GetProperty("points").GetInt32()
                ));
            }
            else if (goalType == "CheckListGoal")
            {
                _goals.Add(new ChecklistGoal(
                    goal.GetProperty("shortName").GetString(),
                    goal.GetProperty("description").GetString(),
                    goal.GetProperty("points").GetInt32(),
                    goal.GetProperty("target").GetInt32(),
                    goal.GetProperty("bonus").GetInt32(),
                    goal.GetProperty("amountCompleted").GetInt32()
                ));
            }
        }
    }
}