using Godot;
using System;

namespace OSK.Petra.Godot.Primitives;

/// <summary>
/// A helper that provides APIs for variants
/// </summary>
public static class VariantHelper
{
    /// <summary>
    /// Gets the closest variant equivalent type for a system <see cref="Type"/>
    /// </summary>
    /// <param name="type">The type to find a close Variant type match</param>
    /// <returns>The closest variant type match</returns>
    public static Variant.Type GetVariantType(Type type)
    {
        return type switch
        {
            _ when type == typeof(bool) => Variant.Type.Bool,
            _ when type == typeof(int) ||
                   type == typeof(long) ||
                   type == typeof(byte) ||
                   type == typeof(short) => Variant.Type.Int,
            _ when type == typeof(float) ||
                   type == typeof(double) => Variant.Type.Float,
            _ when type == typeof(string) => Variant.Type.String,

            // Math Primitives
            _ when type == typeof(Vector2) => Variant.Type.Vector2,
            _ when type == typeof(Vector3) => Variant.Type.Vector3,
            _ when type == typeof(Vector4) => Variant.Type.Vector4,
            _ when type == typeof(Rect2) => Variant.Type.Rect2,
            _ when type == typeof(Transform2D) => Variant.Type.Transform2D,
            _ when type == typeof(Transform3D) => Variant.Type.Transform3D,
            _ when type == typeof(Projection) => Variant.Type.Projection,
            _ when type == typeof(Basis) => Variant.Type.Basis,
            _ when type == typeof(Quaternion) => Variant.Type.Quaternion,
            _ when type == typeof(Plane) => Variant.Type.Plane,
            _ when type == typeof(Color) => Variant.Type.Color,

            // Godot Engine Handles
            _ when type == typeof(Rid) => Variant.Type.Rid,
            _ when type == typeof(Callable) => Variant.Type.Callable,
            _ when type == typeof(Signal) => Variant.Type.Signal,

            // Fallback
            _ => Variant.Type.Object
        };
    }
}
