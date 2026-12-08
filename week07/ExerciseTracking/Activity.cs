public abstract class Activity
{
    private String _date;
    protected int _duration;

    public Activity(String date, int duration)
    {
        _date = date;
        _duration = duration;
    }

    public abstract void RecordActivity(int activityValue);

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public abstract String GetActivityName();

    public String GetSummary()
    {
        return $"{_date} {GetActivityName()}:({_duration} min) - {DisplayDistance(GetDistance())}, {DisplaySpeed(GetSpeed())} {DisplayPace(GetPace())}";
    }

    public String GetBaseSummary(String activityType)
    {
        return $"{_date} {activityType}:({_duration} min) - ";
    }

    public String DisplayDistance(double distance)
    {
        return $"Distance: {distance:F1} miles";
    }

    public String DisplayPace(double pace)
    {
        return $"Pace: {pace:F1} min per mile";
    }

    public String DisplaySpeed(double speed)
    {
        return $"Speed {speed:F1} mph";
    }
      
}