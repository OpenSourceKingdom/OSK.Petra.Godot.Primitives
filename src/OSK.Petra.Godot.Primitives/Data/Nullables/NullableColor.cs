using Godot;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents a color resource that is optionally set in the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class NullableColor: NullableVariant<Color>
{
    #region Constructors

    /// <summary>
    /// Creates a nullable color resource without a value
    /// </summary>
    public NullableColor()
    {
    }

    /// <summary>
    /// Creates a nullable color resource using the provided value, enabling the resource if the value is not null
    /// </summary>
    /// <param name="value">The value for the resource</param>
    public NullableColor(Color? value)
        : base(value)
    {
    }

    #endregion
}
