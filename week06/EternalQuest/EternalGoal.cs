class EternalGoal : Goal
{
    public EternalGoal()
    {

    }
    public EternalGoal(String shortName, String description, int points) : base(shortName, description, points)
    {

    }

    public override void RecordEvent()
    {

    }

    public override bool IsComplete()
    {
        return false;
    }

    public override object GetJSONRepresentation()
    {
        return new
        {
            goalType = "EternalGoal",
            shortName = _shortName,
            description = _description,
            points = _points
        };
    }
}