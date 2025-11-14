using System.Net.Mime;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Demo.DeviceMonitor.Controls;

public partial class DevicePanel
{
    public ImageSource Source
    {
        get => (ImageSource)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(nameof(Source),
        typeof(ImageSource), typeof(DevicePanel), new PropertyMetadata(null));

    public DevicePanel()
    {
        InitializeComponent();

        this.SizeChanged += OnSizeChanged;
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        this.canvas.Children.Clear();
        for (int i = 0; i < 360; i += 2)
        {
            var x1 = 123 + 123 * Math.Cos(i * Math.PI / 180);
            var x2 = 123 + 115 * Math.Cos(i * Math.PI / 180);
            var y1 = 123 + 123 * Math.Sin(i * Math.PI / 180);
            var y2 = 123 + 115 * Math.Sin(i * Math.PI / 180);
            if (i % 4 == 0)
            {
                x1 = 123 + 123 * Math.Cos(i * Math.PI / 180);
                x2 = 123 + 118 * Math.Cos(i * Math.PI / 180);
                y1 = 123 + 123 * Math.Sin(i * Math.PI / 180);
                y2 = 123 + 118 * Math.Sin(i * Math.PI / 180);
            }

            var line = new Line
            {
                X1 = x1,
                X2 = x2,
                Y1 = y1,
                Y2 = y2,
                Stroke = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255))
            };
            this.canvas.Children.Add(line);
        }
    }
}