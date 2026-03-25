using APBD_Cw2_s33872.users;
using APBD_Cw2_s33872.devices;

namespace APBD_Cw2_s33872.services;

public class Lend (User user, List<Device> devices, int id, DateTime startDate, DateTime endDate, DateTime ?returnDate, double finePerDay)
{
    public int Id { get; set; } = id;
    public DateTime StartDate { get; } = startDate;
    public DateTime EndDate { get; } = endDate;
    public DateTime ?ReturnDate { get; set; } = returnDate;
    public double FinePerDay { get; set; } = finePerDay;
}