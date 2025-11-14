namespace Demo.DeviceMonitor.Models;

public class DeviceTypeModel
{
    public string Image { get; set; } = null!;

    public List<DeviceModel> DeviceList { get; set; } = [];
}