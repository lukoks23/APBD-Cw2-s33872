namespace APBD_Cw2_s33872.devices;

public class Projector(string name, bool isAvailable, double brandNewCost, int maxInches, int lumen) : Device(GetId("LA"), name, isAvailable, brandNewCost)
{
    public int MaxInches { get; } = maxInches;
    public int Lumen { get; } = lumen;
}