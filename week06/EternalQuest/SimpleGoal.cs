class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(String shortName, String description, int points, bool isComplete) : base(shortName, description, points)
    {
        _isComplete = isComplete;
    }
    
    public SimpleGoal()
    {
        _isComplete = false;
    }


    public override void RecordEvent()
    {
        _isComplete = true;
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override object GetJSONRepresentation()
    {
        return new
        {
            goalType = "SimpleGoal",
            shortName = _shortName,
            description = _description,
            points = _points,
            isComplete = _isComplete
        };
    }

}