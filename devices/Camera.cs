namespace APBD_Cw2_s33872.devices;

public class Camera(string name, bool isAvailable, double brandNewCost, string color, int megapixels, double zoom) : Device(GetId("CA"), name, isAvailable, brandNewCost, color)
{
    public int Megapixels { get; } = megapixels;
    public double Zoom { get; } = zoom;
}