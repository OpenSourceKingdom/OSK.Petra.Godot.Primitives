using Godot;
using Godot.Collections;
using System.Collections.Generic;

namespace OSK.Petra.Godot.Primitives.Data.MinMax;

/// <summary>
/// Represents a resource that contains a min and max values
/// </summary>
/// <typeparam name="T">The type for the min/max</typeparam>
public abstract partial class MinMaxResource<[MustBeVariant] T>: Resource
    where T: struct
{
    #region Variables

    private T _minimum;

    private T _maximum;

    private bool _useMinForBoth;

    // Saved/loaded separately from the inspector-facing properties so that loading a resource doesn't
    // clamp the first value against the not-yet-loaded second value.
    private Variant _storedMin
    {
        get => Variant.From(Min);
        set => Min = value.As<T>();
    }

    private Variant _storedMax
    {
        get => Variant.From(Max);
        set => Max = value.As<T>();
    }

    private Variant _min
    {
        get => Variant.From(Min);
        set
        {
            var min = value.As<T>();
            if (!UseMinForBoth && Comparer<T>.Default.Compare(min, Max) > 0)
            {
                min = Max;
                NotifyPropertyListChanged();
            }

            Min = min;
        }
    }

    private Variant _max
    {
        get => Variant.From(Max);
        set
        {
            var max = value.As<T>();
            if (Comparer<T>.Default.Compare(max, Min) < 0)
            {
                max = Min;
                NotifyPropertyListChanged();
            }

            Max = max;
        }
    }

    [Export]
    private bool UseMinForBoth
    {
        get => _useMinForBoth;
        set
        {
            if (_useMinForBoth == value)
            {
                return;
            }

            _useMinForBoth = value;
            NotifyPropertyListChanged();
        }
    }

    /// <summary>
    /// The minimum value for the resource
    /// </summary>
    public T Min
    {
        get => _minimum;
        set => _minimum = value;
    }

    /// <summary>
    /// The maximum value for the resource
    /// </summary>
    public T Max
    {
        get => UseMinForBoth ? Min : _maximum;
        set => _maximum = value;
    }

    #endregion

    #region Godot Overrides

    /// <inheritdoc/>
    public override Array<Dictionary> _GetPropertyList()
    {
        return [.. (Dictionary[])[
            new Dictionary
            {
                { "name", nameof(_storedMin) },
                { "type", (int)VariantHelper.GetVariantType(typeof(T)) },
                { "usage", (int)PropertyUsageFlags.Storage }
            },
            new Dictionary
            {
                { "name", nameof(_storedMax) },
                { "type", (int)VariantHelper.GetVariantType(typeof(T)) },
                { "usage", (int)PropertyUsageFlags.Storage }
            },
            new Dictionary
            {
                { "name", nameof(_min) },
                { "type", (int)VariantHelper.GetVariantType(typeof(T)) },
                { "usage", (int)PropertyUsageFlags.Editor }
            },
            new Dictionary
            {
                { "name", nameof(_max) },
                { "type", (int)VariantHelper.GetVariantType(typeof(T)) },
                { "usage", (int)PropertyUsageFlags.Editor }
            }
        ]];
    }

    /// <inheritdoc/>
    public override void _ValidateProperty(Dictionary property)
    {
        if ((string)property["name"] == nameof(_max) && UseMinForBoth)
        {
            property["usage"] = (int)(PropertyUsageFlags.Editor | PropertyUsageFlags.ReadOnly);
        }
    }

    #endregion
}
