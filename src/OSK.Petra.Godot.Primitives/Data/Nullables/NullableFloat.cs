using Godot;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents a float resource that is optionally set in the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class NullableFloat : NullableVariant<float>
{
    #region Constructors

    /// <summary>
    /// Creates a nullable float resource without a value
    /// </summary>
    public NullableFloat()
    {
    }

    /// <summary>
    /// Creates a nullable float resource using the provided value, enabling the resource if the value is not null
    /// </summary>
    /// <param name="value">The value for the resource</param>
    public NullableFloat(float? value)
        : base(value)
    {
    }

    #endregion
}
