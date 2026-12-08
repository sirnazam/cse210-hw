
using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }


    public string GetShortName()
    {
        return _shortName;
    }


    public string GetDescription()
    {
        return _description ;
    }

    public int GetPoints()
    {
        return _points;
    }

    public virtual string GetDetailsString()
    {
        return $"{_shortName} ({_description})";
    }

    // Display goal information for saving
    public abstract string GetStringRepresentation();

    // Record an event for the goal
    public abstract int RecordEvent() ;


}
