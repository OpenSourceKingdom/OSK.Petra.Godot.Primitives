using Godot;
using System;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents a timespan resource that is optionally set in the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class NullableTimeSpan: NullableResource<TimeSpan>
{
    #region Variables

    private TimeSpanResource _timeSpanResource;

    [Export]
    private TimeSpanResource _value
    {
        get => _timeSpanResource;
        set
        {
            _timeSpanResource = value;
            SetValue(_timeSpanResource.Value);
        }
    }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a nullable timespan resource without a value
    /// </summary>
    public NullableTimeSpan()
    {
    }

    /// <summary>
    /// Creates a nullable timespan resource using the provided value, enabling the resource if the value is not null
    /// </summary>
    /// <param name="value">The value for the resource</param>
    public NullableTimeSpan(TimeSpan? value)
        : base(value)
    {
        _timeSpanResource = value.HasValue ? new TimeSpanResource(value.Value) : null!;
    }

    #endregion
}
