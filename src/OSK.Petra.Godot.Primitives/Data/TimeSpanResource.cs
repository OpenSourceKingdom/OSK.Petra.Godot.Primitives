using Godot;
using System;

namespace OSK.Petra.Godot.Primitives.Data;

/// <summary>
/// Provides a resource that can be used to create and edit <see cref="TimeSpan"/> in the inspector
/// </summary>
[Tool]
[GlobalClass]
public partial class TimeSpanResource : Resource
{
    #region Variables

    [Export]
    private int _days;

    [Export]
    private int _hours;

    [Export]
    private int _minutes;

    [Export]
    private int _seconds;

    [Export]
    private int _milliseconds;

    #endregion

    #region Constructors
    
    /// <summary>
    /// Creates a timespan resource with default values
    /// </summary>
    public TimeSpanResource()
    {

    }

    /// <summary>
    /// Creates a timespan resource utilizing the provided timespan's values
    /// </summary>
    /// <param name="timeSpan"></param>
    public TimeSpanResource(TimeSpan timeSpan)
    {
        _days = timeSpan.Days;
        _hours = timeSpan.Hours;
        _minutes = timeSpan.Minutes;
        _seconds = timeSpan.Seconds;
        _milliseconds = timeSpan.Milliseconds;
    }

    #endregion

    #region Api

    /// <summary>
    /// The timespan equivalent to the resource
    /// </summary>
    /// <returns></returns>
    public TimeSpan Value
        => new TimeSpan(days: _days, hours: _hours, minutes: _minutes, seconds: _seconds, milliseconds: _milliseconds);

    /// <summary>
    /// Create a TimeSpan directly from a TimeSpanResource
    /// </summary>
    /// <param name="timeSpanResource"></param>
    public static implicit operator TimeSpan(TimeSpanResource timeSpanResource)
        => timeSpanResource.Value;

    #endregion
}
