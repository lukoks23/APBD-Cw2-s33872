namespace APBD_Cw2_s33872.devices;

public class Camera(string name, bool isAvailable, double brandNewCost, int megapixels, double zoom) : Device(GetId("LA"), name, isAvailable, brandNewCost)
{
    public int Megapixels { get; } = megapixels;
    public double Zoom { get; } = zoom;
}