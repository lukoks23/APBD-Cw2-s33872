namespace APBD_Cw2_s33872.users;

public abstract class User
{
    private static int IdCounter = 1;
    
    private string idCode;
    private string name;
    private string surname;
    private int maxBorrow;
    private string id;

    public User(string idCode, string name, string surname, int maxBorrow)
    {
        this.id = $"{idCode}{IdCounter++}";
        this.idCode = idCode;
        this.name = name;
        this.surname = surname;
        this.maxBorrow = maxBorrow;
    }
    public string Id { get => id; }
    public string Name { get => name; set => name = value; }
    public string Surname { get => surname; set => surname = value; }
    public int MaxBorrow { get => maxBorrow; set => maxBorrow = value; }
}