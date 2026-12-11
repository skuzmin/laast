using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Laast.Client.ViewModels.Common;

public partial class Field<T>(T value, bool isRequired = true) : ObservableObject
{
    [ObservableProperty] public partial T Value { get; set; } = value;
    [ObservableProperty] public partial bool IsDirty { get; set; }
    [ObservableProperty] public partial bool IsValid { get; private set; } = true;

    public event Action<Field<T>>? ValueChanged;

    partial void OnValueChanged(T value)
    {
        if (isRequired)
        {
            Validate();
        }

        IsDirty = true;
        ValueChanged?.Invoke(this);
    }

    public bool Validate()
    {
        IsValid = Value is not null && (Value is not string s || !string.IsNullOrEmpty(s));
        return IsValid;
    }

    public void ResetIsDirty() => IsDirty = false;
}

public static class Field
{
    public static Field<T> Create<T>(T value) => new(value);
}