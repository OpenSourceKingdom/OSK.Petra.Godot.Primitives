using Godot;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents an int resource that is optionally set in the editor
/// </summary>
[GlobalClass]
[Tool]
public partial class NullableInt: NullableVariant<int>
{
    #region Constructors

    /// <summary>
    /// Creates a nullable int resource without a value
    /// </summary>
    public NullableInt()
    {
    }

    /// <summary>
    /// Creates a nullable int resource using the provided value, enabling the resource if the value is not null
    /// </summary>
    /// <param name="value">The value for the resource</param>
    public NullableInt(int? value)
        : base(value)
    {
    }

    #endregion
}
