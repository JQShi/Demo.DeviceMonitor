using System.Windows;
using System.Windows.Controls;

namespace Demo.DeviceMonitor.Controls;

public partial class WaterProgress : UserControl
{
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(double),
        typeof(WaterProgress), new PropertyMetadata(0.0, ValueChangedCallback));

    private static void ValueChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var val = (double)e.NewValue;
        ((d as WaterProgress)!).tt.Y = 160 - 1.6 * val;
    }

    public WaterProgress()
    {
        InitializeComponent();
    }
}