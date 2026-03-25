namespace APBD_Cw2_s33872.users;

public class User(int id, string name, string surname, int maxBorrow)
{
    public int Id { get; } = id;
    public string Name { get; set; } = name;
    public string Surname { get; set; } = surname;
    public int MaxBorrow { get; set; } = maxBorrow;
}