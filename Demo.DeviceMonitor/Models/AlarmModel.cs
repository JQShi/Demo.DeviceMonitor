namespace Demo.DeviceMonitor.Models;

public class AlarmModel
{
    public int Index { get; set; }
    public string Time { get; set; } = null!;
    public string Msg { get; set; } = null!;
    public string State { get; set; } = null!;
}