
public abstract class Goal
{
    protected String _shortName;
    protected String _description;
    protected int _points;

    public Goal()
    {
    }
    public Goal(String shortName, String description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }
    public virtual void SetValue(String fieldName, String fieldValue)
    {
        if (fieldName == "shortName")
        {
            _shortName = fieldValue;
        }
        else if (fieldName == "description")
        {
            _description = fieldValue;
        }
        else if (fieldName == "points")
        {
            if (int.TryParse(fieldValue, out int value))
            {
                _points = int.Parse(fieldValue);
            }
        }
    }

    public abstract void RecordEvent();
    public abstract bool IsComplete();

    public abstract object GetJSONRepresentation();

    public String GetGoalName()
    {
        return _shortName;
    }

    public virtual int GetPoints()
    {
        return _points;
    }

    public virtual String GetDetailsString()
    {
        return $"{_shortName} ({_description})";
    }

    public virtual (String Name, String Value)[] GetQuestions()
    {
        return new (string Name, string Value)[]
        {
        ("shortName", "What is the name of your goal?"),
        ("description", "What is a short description of it?"),
        ("points", "what is the amount of points associated with this goal?")
        };
    }

}