namespace APBD_Cw2_s33872.devices;

public class Laptop(string name, bool isAvailable, double brandNewCost, List<string> interfaces, int diskSpace) : Device(GetId("LA"), name, isAvailable, brandNewCost)
{
    public List<string> Interfaces { get; set; } = interfaces;
    public int DiskSpace { get; } = diskSpace;
}