using Godot;
using System;
using System.Diagnostics.CodeAnalysis;

namespace OSK.Petra.Godot.Primitives.Data;

/// <summary>
/// Provides a resource that gives access to nullable style resources within the godot inspector
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract partial class NullableResource<T> : Resource
    where T : struct
{
    #region Variables

    [Export]
    private bool _enabled;

    // Kept while the resource is disabled, so that toggling the checkbox does not lose the configured value
    private protected T? _underlyingValue;

    private bool _initialized;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a nullable resource, with the default value
    /// </summary>
    protected NullableResource()
    {
    }

    /// <summary>
    /// Creates a nullable resource, using the provided value
    /// </summary>
    /// <param name="value"></param>
    protected NullableResource(T? value)
    {
        SetValue(value);
        _enabled = value is not null;
    }

    #endregion

    #region Api

    /// <summary>
    /// The value for the resource
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This call will throw if the resource is disabled or the value has not been set, if wanting safe access to this value, please use <see cref="GetValueOrDefault(T)"/></item>
    /// </list>
    /// </remarks>
    public T Value
    {
        get => HasValue ? _underlyingValue.Value : throw new InvalidOperationException("Unable to get a value for a nullable that is disabled or has not been set.");
    }

    /// <summary>
    /// Describes whether the resource is enabled and its value has been set in the editor
    /// </summary>
    [MemberNotNullWhen(true, nameof(_underlyingValue))]
    public bool HasValue => _enabled && _underlyingValue is not null;

    /// <summary>
    /// Gets the value of the resource, returning the fallback value if the resource is disabled or the value was not set
    /// </summary>
    /// <param name="fallback"></param>
    /// <returns></returns>
    public T GetValueOrDefault(T fallback = default) => HasValue ? Value : fallback;

    /// <summary>
    /// Converts the resource to the equivalent nullable type
    /// </summary>
    /// <param name="nullableResource"></param>
    public static implicit operator T?(NullableResource<T> nullableResource)
        => nullableResource is null
            ? null
            : nullableResource.HasValue ? nullableResource.Value : null;

    #endregion

    #region Helpers

    /// <summary>
    /// Sets the underlying value for the nullable resource
    /// </summary>
    /// <param name="value"></param>
    protected void SetValue(T? value)
    {
        _underlyingValue = value;
        _enabled = _initialized
            ? value is not null
            : _enabled;

        _initialized = true;
    }

    #endregion
}
