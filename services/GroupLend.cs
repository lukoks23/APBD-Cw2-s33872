using APBD_Cw2_s33872.exceptions;
using APBD_Cw2_s33872.users;

namespace APBD_Cw2_s33872.services;

public class GroupLend
{
    private static Dictionary<User, List<Lend>> _lends = new Dictionary<User, List<Lend>>();
    public static Dictionary<User, List<Lend>> Lends { get => _lends; }

    public static void AddLend(User user, Lend lend)
    {
        if (!_lends.ContainsKey(user))
        {
            _lends.Add(user, new List<Lend>());
        }

        if (_lends[user].Count < user.MaxBorrow)
        {
            _lends[user].Add(lend);
        }
        else
        {
            lend.ReturnOFThis();
            throw new LendException("Reached maximum limit of borrows");
        }
    }

    public static void ReturnOfAsset(User user, Lend lend)
    {
        if (!_lends.ContainsKey(user))
        {
            throw new KeyNotFoundException("User not found");
        }

        if (!_lends[user].Contains(lend))
        {
            throw new LendException("Lend not found for specified user");
        }
        lend.ReturnOFThis();
        _lends[user].Remove(lend);
    }
}