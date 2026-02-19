namespace W8_CW1;

public class UserStorage
{
    private static List<User> _users = new List<User>();

    public void AddUser(User user)
    {
        _users.Add(user);

    }

    public User? GetUser(Guid id)
    {
        foreach (var user in _users)
        {
            if (user.UserId == id)
                return user;
        }
        return null;
    }

    public List<User>? GetAllUser()
    {
        var list = new List<User>();
        for (int i = 0; i < _users.Count; i++)
        {
            list.Add(_users[i]);
        }
        return list;
    }
    public User? GetUserByUserName(string userName)
    {
        foreach (var user in _users)
        {
            if (user.UserName == userName)
                return user;
        }
        return null;
    }
    public void seed()
    {

    }

}