using Godot;
using Godot.Collections;

namespace OSK.Petra.Godot.Primitives.Data;

/// <summary>
/// Provides a nullable base class for variant style resources 
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract partial class NullableVariant<[MustBeVariant] T>: NullableResource<T>
    where T : struct
{
    #region Variables

    private Variant _value
    {
        // Reads the stored value directly, since HasValue is false while disabled and the editor would then save an empty value
        get => _underlyingValue is not null ? Variant.From(_underlyingValue.Value) : default;
        set => SetValue(value.As<T>());
    }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a nullable variant resource using the default value
    /// </summary>
    protected NullableVariant() 
        : base() 
    { 
    }

    /// <summary>
    /// Creates a nullable variant resource using the provided value
    /// </summary>
    /// <param name="value">The variant value</param>
    protected NullableVariant(T? value) 
        : base(value)
    {
        if (value.HasValue)
        {
            _value = Variant.From(value.Value);
        }
    }

    #endregion

    #region Resource Overrides

    /// <inheritdoc/>
    public override Array<Dictionary> _GetPropertyList()
    {
        return [.. (Dictionary[])[ 
            new Dictionary
            {
                { "name", nameof(_value) },
                { "type", (int)VariantHelper.GetVariantType(typeof(T)) },
                { "usage", (int)PropertyUsageFlags.Default }
            }
        ]];
    }

    #endregion

}
