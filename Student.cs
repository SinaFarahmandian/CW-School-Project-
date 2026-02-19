namespace W8_CW1;

public class Student : User
{
    private static int _lastId = 1;
    public int StudentId { get;private set; }
    public Teacher Teacher { get; private set; }
    public Student(string fullName,string userName , string password, EnumRoles role,Teacher teacher) : base(fullName,userName, password, role)
    {
        _lastId++;
        StudentId = _lastId;
        Teacher = teacher;


    }
}