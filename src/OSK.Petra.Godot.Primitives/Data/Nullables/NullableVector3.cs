using Godot;

namespace OSK.Petra.Godot.Primitives.Data.Nullables;

/// <summary>
/// Represents a vector3 resource that is optionally set in the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class NullableVector3: NullableVariant<Vector3>
{
}
