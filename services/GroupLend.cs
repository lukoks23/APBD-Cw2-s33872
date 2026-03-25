using APBD_Cw2_s33872.users;

namespace APBD_Cw2_s33872.services;

public class GroupLend(Dictionary<User,List<Lend>> lends)
{
    public void AddLend(User user, Lend lend)
    {
        if (!lends.ContainsKey(user))
        {
            lends.Add(user, new List<Lend>());
        }

        if (lends[user].Count < user.MaxBorrow)
        {
            lends[user].Add(lend);
        }
    }
}