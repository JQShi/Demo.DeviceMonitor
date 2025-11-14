using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Demo.DeviceMonitor.Controls;

public partial class Meter : UserControl
{
    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(int), typeof(Meter),
            new PropertyMetadata(0, new PropertyChangedCallback(OnValueChanged)));

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as Meter).Refresh();
    }

    public double Radius { get; set; }

    public Meter()
    {
        InitializeComponent();
        this.SizeChanged += OnSizeChanged;
    }

    private void Refresh()
    {
        var radius = Radius;
        var startAngle = 160;
        var step = 220.0 / 50;
        for (int i = 0; i <= 50; i++)
        {
            var x1 = radius + radius * Math.Cos((startAngle + i * step) * Math.PI / 180);
            var x2 = radius + (radius - 5) * Math.Cos((startAngle + i * step) * Math.PI / 180);
            var y1 = radius + radius * Math.Sin((startAngle + i * step) * Math.PI / 180);
            var y2 = radius + (radius - 5) * Math.Sin((startAngle + i * step) * Math.PI / 180);
            if (i % 5 == 0)
            {
                x2 = radius + (radius - 10) * Math.Cos((startAngle + i * step) * Math.PI / 180);
                y2 = radius + (radius - 10) * Math.Sin((startAngle + i * step) * Math.PI / 180);

                var numx = radius + (radius - 25) * Math.Cos((startAngle + i * step) * Math.PI / 180) - 8;
                var numy = radius + (radius - 25) * Math.Sin((startAngle + i * step) * Math.PI / 180) - 5;

                var txt = new TextBlock();
                txt.Text = (i * 2).ToString();
                txt.Foreground = new SolidColorBrush(Colors.White);
                Canvas.SetLeft(txt, numx);
                Canvas.SetTop(txt, numy);
                this.Scale.Children.Add(txt);
            }

            var line = new Line();
            line.X1 = x1;
            line.X2 = x2;
            line.Y1 = y1;
            line.Y2 = y2;
            line.StrokeThickness = 1;
            line.Stroke = new SolidColorBrush(Color.FromArgb(100, 255, 255, 255));
            this.Scale.Children.Add(line);
        }
        var tempRadius = radius * 0.5;
        var startPx = radius + tempRadius * Math.Cos(startAngle * Math.PI / 180);
        var startPy = radius + tempRadius * Math.Sin(startAngle * Math.PI / 180);
        
        var endPx = radius + tempRadius * Math.Cos((startAngle + 220) * Math.PI / 180);
        var endPy = radius + tempRadius * Math.Sin((startAngle + 220) * Math.PI / 180);

        string data = $"M{startPx} {startPy} A{tempRadius} {tempRadius} 0 1 1 {endPx} {endPy}";
        this.ProgressBackground.Data = Geometry.Parse(data);

        var angle = Value / 100.0 * 220;
        
        var endPx2 = radius + tempRadius * Math.Cos((startAngle + angle) * Math.PI / 180);
        var endPy2 = radius + tempRadius * Math.Sin((startAngle + angle) * Math.PI / 180);

        var flag = angle > 180 ? 1 : 0;
        data = $"M{startPx} {startPy} A{tempRadius} {tempRadius} 0 {flag} 1 {endPx2} {endPy2}";
        this.ProgressForeground.Data = Geometry.Parse(data);

    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        this.Scale.Children.Clear();
        double w = e.NewSize.Width, h = w;
        var radius = w / 2;
        Radius = radius;
        Refresh();
    }
}