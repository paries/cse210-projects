class Running : Activity
{
    private double _distance;

    public Running(String date, int duration, double distance) : base(date, duration)
    {
        _distance = distance;
    }

    public override void RecordActivity(int distance)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        return _distance / _duration * 60;
    }
    public override double GetPace()
    {
        return _duration / _distance;
    }

    public override String GetSummary()
    {
        return $"{GetBaseSummary("Running")} {DisplayDistance( GetDistance() )}, {DisplaySpeed(GetSpeed())} {DisplayPace(GetPace())} ";
    }
}