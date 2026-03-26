namespace APBD_Cw2_s33872.devices;

public class Projector(string name, bool isAvailable, double brandNewCost, string color, int maxInches, int lumen) : Device(GetId("PR"), name, isAvailable, brandNewCost, color)
{
    public int MaxInches { get; } = maxInches;
    public int Lumen { get; } = lumen;
}