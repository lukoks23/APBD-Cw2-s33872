using APBD_Cw2_s33872.devices;
using APBD_Cw2_s33872.exceptions;
using APBD_Cw2_s33872.users;

namespace APBD_Cw2_s33872.services;

public class Lend
{
    private List<Device> _devices;
    private User _user;
    private int _id;
    private DateTime _startDate;
    private DateTime _endDate;
    private DateTime? _returnDate;
    private double _finePerDay;
    private int ?_daysAfter;
    
    private static int _idCounter = 1;
    private static List<Lend> _lends = new List<Lend>();
    
    public static List<Lend> Lends { get => _lends; }
    public static List<Lend> GetOutdatedLends
    {
        get
        {
            var pom = new List<Lend>();
            foreach (var lend in _lends)
            {
                if ((DateTime.Now > lend._endDate && lend._returnDate == null) || (lend._returnDate != null && lend._returnDate > lend._endDate))
                {
                    pom.Add(lend);
                }
            }

            return pom;
        }
    }

    public Lend(User user,List<Device> devices, DateTime startDate, DateTime endDate, double finePerDay)
    {
        foreach (var device in devices)
        {
            if (!device.IsAvailable)
            {
                throw new UnavailableDeviceException(device.Name);
            }
        }

        if (startDate > endDate)
        {
            throw new TimeException("Start date cannot be greater than end date");
        }

        if (finePerDay < 0)
        {
            throw new FinePriceException("Fine must be greater than or equal to zero");
        }

        foreach (var device in devices)
        {
            device.IsAvailable = false;
        }

        this._devices = devices;
        this._id = _idCounter++;
        this._startDate = startDate;
        this._endDate = endDate;
        this._finePerDay = finePerDay;
        this._daysAfter = null;
        this._returnDate = null;
        this._user = user;
        GroupLend.AddLend(user,this);
        _lends.Add(this);
    }
    
    public int Id { get => _id; }
    public List<Device> Devices { get => _devices; }
    public DateTime StartDate { get => _startDate; }
    public DateTime EndDate { get => _endDate; set => _endDate = value; }
    public DateTime ?ReturnDate { get => _returnDate; set => _returnDate = value; }
    public double FinePerDay { get => _finePerDay; set => _finePerDay = value; }
    public double ?GetFine { get => _daysAfter == null? 0.0 :(_daysAfter * _finePerDay); }
    public int? DaysAfter { get => _daysAfter; }
    public User User { get => _user; }

    public void ReturnOfThis()
    {
        foreach (var device in this._devices)
        {
            device.IsAvailable = true;
        }

        if (DateTime.Now > this._endDate)
        {
            _daysAfter = (DateTime.Now.Year - this._endDate.Year) * 365;
            _daysAfter += DateTime.Now.DayOfYear - this._endDate.DayOfYear;
        }
        _returnDate = DateTime.Now;
        GroupLend.ReturnOfAsset(_user,this);
    }

    public override string ToString()
    {
        return $"id: {this._id} - sd: {this.StartDate} - ed: {this.EndDate} - fpd: {this.FinePerDay}";
    }
}