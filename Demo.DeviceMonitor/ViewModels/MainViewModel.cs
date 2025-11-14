using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Demo.DeviceMonitor.Models;

namespace Demo.DeviceMonitor.ViewModels;

public partial class MainViewModel : ObservableObject
{

    private List<DeviceTypeModel> DeviceTypeList { get; set; } = [];

    // public RelayCommand<string> NavCommand { get; set; }

    
    
    public MainViewModel()
    {
        DeviceTypeList = new List<DeviceTypeModel>()
        {
            new DeviceTypeModel()
            {
                Image = "/Assets/Images/Devices/d-2.jpg",
                DeviceList = new List<DeviceModel>( )
                {
                    new DeviceModel()
                    {
                        DNum = "11",
                        Index = 11,
                        IsWarning = false,
                        VariableList = new List<VariableModel>()
                        {
                            new VariableModel()
                            {
                                Header = "工作模式",
                                Value = "AUTO"
                            },
                            new VariableModel()
                            {
                                Header = "进给倍率",
                                Value = 0
                            },
                            new VariableModel()
                            {
                                Header = "主轴转速",
                                Value = "0",
                                Unit = "r/min"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-X",
                                Value = "-500.000",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Y",
                                Value = "-122.002",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Z",
                                Value = "-1525.321",
                                Unit = "mm"
                            }
                        }
                    },
                    new DeviceModel()
                    {
                        DNum = "12",
                        Index = 12,
                        IsWarning = true,
                        VariableList = new List<VariableModel>()
                        {
                            new VariableModel()
                            {
                                Header = "工作模式",
                                Value = "AUTO"
                            },
                            new VariableModel()
                            {
                                Header = "进给倍率",
                                Value = 0
                            },
                            new VariableModel()
                            {
                                Header = "主轴转速",
                                Value = "0",
                                Unit = "r/min"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-X",
                                Value = "-500.000",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Y",
                                Value = "-122.002",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Z",
                                Value = "-1525.321",
                                Unit = "mm"
                            }
                        }
                    },
                    new DeviceModel()
                    {
                        DNum = "13",
                        Index = 13,
                        IsWarning = false,
                        VariableList = new List<VariableModel>()
                        {
                            new VariableModel()
                            {
                                Header = "工作模式",
                                Value = "AUTO"
                            },
                            new VariableModel()
                            {
                                Header = "进给倍率",
                                Value = 0
                            },
                            new VariableModel()
                            {
                                Header = "主轴转速",
                                Value = "0",
                                Unit = "r/min"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-X",
                                Value = "-500.000",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Y",
                                Value = "-122.002",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Z",
                                Value = "-1525.321",
                                Unit = "mm"
                            }
                        }
                    },
                    new DeviceModel()
                    {
                        DNum = "14",
                        Index = 14,
                        IsWarning = false,
                        VariableList = new List<VariableModel>()
                        {
                            new VariableModel()
                            {
                                Header = "工作模式",
                                Value = "AUTO"
                            },
                            new VariableModel()
                            {
                                Header = "进给倍率",
                                Value = 0
                            },
                            new VariableModel()
                            {
                                Header = "主轴转速",
                                Value = "0",
                                Unit = "r/min"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-X",
                                Value = "-500.000",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Y",
                                Value = "-122.002",
                                Unit = "mm"
                            },
                            new VariableModel()
                            {
                                Header = "机床坐标-Z",
                                Value = "-1525.321",
                                Unit = "mm"
                            }
                        }
                    }
                }
            }
        };

        // NavCommand = new RelayCommand<string>(DoNavigation);

        CurrentImage = DeviceTypeList[0].Image;
        CurrentDeviceModelList =  DeviceTypeList[0].DeviceList;

        InitAlarmModelList();
    }


    private void InitAlarmModelList()
    {
        AlarmModelList.Clear();
        var list = Enumerable.Range(1, 10).Select(x => new AlarmModel()
        {
            Index = x,
            Time = DateTime.Now.ToString("MM-dd HH:mm"),
            Msg = "加工中心故障",
            State = "紧急"
        }).ToList();
        list.ForEach(x => AlarmModelList.Add(x));
    }
    

    [RelayCommand]
    private void Navigation(string arg)
    {
        CurrentImage = DeviceTypeList[0].Image;
        CurrentDeviceModelList =  DeviceTypeList[0].DeviceList;
    }
    
    [ObservableProperty] 
    private string _currentImage;

    [ObservableProperty]
    private List<DeviceModel> _currentDeviceModelList;

    [ObservableProperty]
    private ObservableCollection<AlarmModel> _alarmModelList = new ObservableCollection<AlarmModel>();
    
}