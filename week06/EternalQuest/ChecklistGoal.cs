using System.Text.Json;
class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal()
    {
        _amountCompleted = 0;
    }
    public ChecklistGoal(String shortName, String description, int points, int target, int bonus, int amountCompleted) : base(shortName, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override void RecordEvent()
    {
        _amountCompleted++;
    }

    public override int GetPoints()
    {
        if ( _amountCompleted == _target)
        {
            return base.GetPoints() + _bonus;
        }
        else
        {
            return base.GetPoints();
        }
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override String GetDetailsString()
    {
        String baseDetails = base.GetDetailsString();
        return $"{baseDetails} -- Currently completed {_amountCompleted}/{_target}";
    }

    public override void SetValue(String fieldName, String fieldValue)
    {
        if (fieldName == "target")
        {
            if (int.TryParse(fieldValue, out int value))
            {
                _target = int.Parse(fieldValue);
            }
        }
        else if (fieldName == "bonus")
        {
            if (int.TryParse(fieldValue, out int value))
            {
                _bonus = int.Parse(fieldValue);
            }
        }
        else
        {
            base.SetValue(fieldName, fieldValue);
        }
    }

    public override object GetJSONRepresentation()
    {
        return new
        {
            goalType = "CheckListGoal",
            shortName = _shortName,
            description = _description,
            points = _points,
            target = _target,
            bonus = _bonus,
            amountCompleted = _amountCompleted
        };
    }

    public override (String Name, String Value)[] GetQuestions()
    {
        return base.GetQuestions()
        .Append(("target", "How many times does this goal need to be accomplished for a bonus?"))
        .Append(("bonus", "What is the bonus for accompishing it that many times?"))
        .ToArray();

    }

}