using Godot;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents a vector3 resource that is optionally set in the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class NullableVector3: NullableVariant<Vector3>
{
    #region Constructors

    /// <summary>
    /// Creates a nullable vector3 resource without a value
    /// </summary>
    public NullableVector3()
    {
    }

    /// <summary>
    /// Creates a nullable vector3 resource using the provided value, enabling the resource if the value is not null
    /// </summary>
    /// <param name="value">The value for the resource</param>
    public NullableVector3(Vector3? value)
        : base(value)
    {
    }

    #endregion
}
