namespace APBD_Cw2_s33872.devices;

public class Device (string id, string name, bool isAvailable)
{
    private static int IdCounter = 1;
    public string Id { get; } = id;
    public string Name { get; set; }
    public bool IsAvailable { get; set; } = isAvailable;

    private void GetId(string symbol) {
        id = symbol + IdCounter++.ToString();
    }
}