using Godot;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents a vector2 resource that is optionally set in the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class NullableVector2: NullableVariant<Vector2>
{
    #region Constructors

    /// <summary>
    /// Creates a nullable vector2 resource without a value
    /// </summary>
    public NullableVector2()
    {
    }

    /// <summary>
    /// Creates a nullable vector2 resource using the provided value, enabling the resource if the value is not null
    /// </summary>
    /// <param name="value">The value for the resource</param>
    public NullableVector2(Vector2? value)
        : base(value)
    {
    }

    #endregion
}
