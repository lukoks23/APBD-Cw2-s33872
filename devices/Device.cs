namespace APBD_Cw2_s33872.devices;

public class Device (string id, string name, bool isAvailable, double brandNewCost)
{
    private static int IdCounter = 1;
    public string Id { get; } = id;
    public string Name { get; set; }
    public bool IsAvailable { get; set; } = isAvailable;
    public double BrandNewCost { get; set; } = brandNewCost;

    protected static string GetId(string symbol) {
        return symbol + IdCounter++.ToString();
    }
}