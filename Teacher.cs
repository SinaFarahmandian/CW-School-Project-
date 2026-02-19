namespace W8_CW1;

public class Teacher : User
{
    private static int _lastId = 1;
    public int TeacherId { get; set; }
    public List<Student> Students { get; set; }= new List<Student>();
    public Teacher(string fullName, string userName, string password, EnumRoles role) : base(fullName,  userName , password, role)
    {
        _lastId++;
        TeacherId = _lastId;
    }
}