namespace Demo.DeviceMonitor.Models;

public class DeviceModel
{

    public string DNum { get; set; } = null!;
    public int Index { get; set; }
    public bool IsWarning { get; set; }
    public List<VariableModel> VariableList { get; set; } = null!;

}