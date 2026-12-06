using System.Runtime.Intrinsics.X86;

class StationaryBiking : Activity
{
    private double _speed;

    public StationaryBiking(String date, int duration, int speed) : base(date, duration)
    {
        _speed = speed;
    }

    public override void RecordActivity(int speed)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        return _speed * _duration / 60f;
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        return _duration / GetDistance();
    }

    public override String GetSummary()
    {
        return $"{GetBaseSummary("Stationary Biking")} {DisplayDistance(GetDistance())}, {DisplaySpeed(GetSpeed())} {DisplayPace(GetPace())} ";
    }


}