namespace W8_CW1;

public class Admin : User
{
    private static int _lastId = 1;
    public int AdminId { get; set; }
    public Admin(string fullName, string userName, string password, EnumRoles role) : base(fullName, userName, password, role)
    {
        _lastId++;
        AdminId = _lastId;
    }
}