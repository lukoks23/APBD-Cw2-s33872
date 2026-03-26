namespace APBD_Cw2_s33872.users;

public abstract class User
{
    private static int IdCounter = 1;
    
    private string _idCode;
    private string _name;
    private string _surname;
    private int _maxBorrow;
    private string _id;

    public User(string idCode, string name, string surname, int maxBorrow)
    {
        this._id = $"{idCode}{IdCounter++}";
        this._idCode = idCode;
        this._name = name;
        this._surname = surname;
        this._maxBorrow = maxBorrow;
    }
    public string Id { get => _id; }
    public string Name { get => _name; set => _name = value; }
    public string Surname { get => _surname; set => _surname = value; }
    public int MaxBorrow { get => _maxBorrow; set => _maxBorrow = value; }

    public override string ToString()
    {
        return $"{_id}: {_name} - {_surname}";
    }
}