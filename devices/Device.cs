namespace APBD_Cw2_s33872.devices;

public class Device
{
    private string _id;
    private string _name;
    private bool _isAvailable;
    private double _brandNewCost;
    private string _color;
    
    private static int _idCounter = 1;
    
    private static List<Device> _devices = new List<Device>();
    public string Id { get => _id; }
    public string Name { get => _name; set => _name = value; }
    public bool IsAvailable { get => _isAvailable; set => _isAvailable = value; }
    public double BrandNewCost { get => _brandNewCost; set => _brandNewCost = value; }
    public string Color { get => _color; }
    
    public static List<Device> Devices { get => _devices; }
    public static List<Device> GetAvailableDevices
    {
        get 
        {
            var pom = new List <Device>();
            foreach (var device in _devices)
            {
                if (device._isAvailable)
                {
                    pom.Add(device);
                }
            }

            return pom;
        }
    }


    public Device(string id, string name, bool isAvailable, double brandNewCost, string color)
    {
        this._id = id;
        this._name = name;
        this._isAvailable = isAvailable;
        this._brandNewCost = brandNewCost;
        this._color = color;
        _devices.Add(this);
    }
    
    protected static string GetId(string symbol) {
        return symbol + _idCounter++.ToString();
    }

    public override string ToString()
    {
        return $"{_id} {_name} {_isAvailable} {_brandNewCost} {_color}";
    }
}