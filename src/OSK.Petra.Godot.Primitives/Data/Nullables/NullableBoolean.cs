using Godot;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents a boolean resource that is optionally set in the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class NullableBoolean: NullableVariant<bool>
{
    #region Constructors

    /// <summary>
    /// Creates a nullable boolean resource without a value
    /// </summary>
    public NullableBoolean()
    {
    }

    /// <summary>
    /// Creates a nullable boolean resource using the provided value, enabling the resource if the value is not null
    /// </summary>
    /// <param name="value">The value for the resource</param>
    public NullableBoolean(bool? value)
        : base(value)
    {
    }

    #endregion
}
