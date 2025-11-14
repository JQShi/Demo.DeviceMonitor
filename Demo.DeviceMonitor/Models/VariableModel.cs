namespace Demo.DeviceMonitor.Models;

public class VariableModel
{
    public string Header { get; set; } = null!;

    public object Value { get; set; }

    public string Unit { get; set; } = null!;
}