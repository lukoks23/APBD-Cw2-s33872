using APBD_Cw2_s33872.devices;
using APBD_Cw2_s33872.exceptions;

namespace APBD_Cw2_s33872.services;

public class Lend
{
    private List<Device> devices;
    private int id;
    private DateTime startDate;
    private DateTime endDate;
    private DateTime? returnDate;
    private double finePerDay;
    
    public Lend(List<Device> devices, int id, DateTime startDate, DateTime endDate, double finePerDay)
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

        if (finePerDay >= 0)
        {
            throw new FinePriceException("Fine must be greater than or equal to zero");
        }

        this.devices = devices;
        this.id = id;
        this.startDate = startDate;
        this.endDate = endDate;
        this.finePerDay = finePerDay;
    }
    
    public int Id { get => id; set => id = value; }
    public DateTime StartDate { get => startDate; }
    public DateTime EndDate { get => endDate; }
    public DateTime ?ReturnDate { get => returnDate; set => returnDate = value; }
    public double FinePerDay { get => finePerDay; set => finePerDay = value; }
    
    
}