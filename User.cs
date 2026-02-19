namespace W8_CW1;

public class User
{
    public string FullName { get; private set; }

    public string UserName { get; private set; }

    public string Password { private get; set; }

    public EnumRoles Role { get; private set; }

    public Guid UserId { get; private set; }

    public User(string fullName, string userName, string password, EnumRoles role)
    {
        FullName = fullName;
        UserName = userName;
        Password = password;
        Role = role;
        UserId = Guid.NewGuid();
    }

    public string ShowInfo()
    {
        string showInfo = $"FullName : {FullName}\n" +
                          $"UserName : {UserName}\n" +
                          $"Role : {Role}\n";

        return showInfo;

    }
    public bool CheckPassword(string password)
    {
        return Password == password;
    }
}