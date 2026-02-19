namespace W8_CW1;

public class StudentStorage
{
    private static List<Student> _students = new List<Student>();
    private static UserStorage _userstorage = new UserStorage();
    public void AddStudent(Student student)
    {
        _students.Add(student);
        _userstorage.AddUser((User)student);
    }

    public Student? GetStudentByUserId(Guid id)
    {
        foreach (var student in _students)
        {
            if (student.UserId == id)
                return student;
        }
        return null;
    }

    public List<Student>? GetAllStudent()
    {
        var list = new List<Student>();
        for (int i = 0; i < _students.Count; i++)
        {
            list.Add(_students[i]);
        }
        return list;
    }
    public Student? GetStudentByUserName(string userName)
    {
        foreach (var student in _students)
        {
            if (student.UserName == userName)
                return student;
        }
        return null;
    }

    public Student? GetStudentByStudentId(int id)
    {
        foreach (var student in _students)
        {
            if (student.StudentId == id)
                return student;
        }
        return null;
    }
    public void seed()
    {
        var teacher1 = new Teacher("saeed", "abcde", "123", EnumRoles.Teacher);

        var student1 = new Student("sina","abcd", "123", EnumRoles.Student, teacher1);
        AddStudent(student1);
        var student2 = new Student("bahar", ";kuhrglwtr","123", EnumRoles.Student, teacher1);
        AddStudent(student2);
        var student3 = new Student("gholi", ";kjahgkjwe","123", EnumRoles.Student, teacher1);
        AddStudent(student3);
        var student4 = new Student("kobra", "ljshgfoqe","123", EnumRoles.Student, teacher1);
        AddStudent(student4);

    }

}