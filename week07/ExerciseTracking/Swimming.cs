class Swimming : Activity
{
    private int _laps;
    public Swimming(String date, int duration, int laps) : base(date, duration)
    {
        _laps = laps;
    }
    public override void RecordActivity(int laps)
    {
        _laps = laps;
    }


    public override double GetDistance()
    {
        return _laps * 50 / 1000 * 0.62F;
    }
    public override double GetSpeed()
    {
        return GetDistance() / _duration * 60; ;
    }
    public override double GetPace()
    {
        return _duration / GetDistance();
    }

    public override String GetSummary()
    {
        return $"{GetBaseSummary("Swimming")} {DisplayDistance(GetDistance())}, {DisplaySpeed(GetSpeed())} {DisplayPace(GetPace())} ";
    }

}