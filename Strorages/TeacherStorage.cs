namespace W8_CW1;

public class TeacherStroge
{
    private static List<Teacher> _teachers = new List<Teacher>();

    private static UserStorage _userStorage = new UserStorage();
    public void AddTeacher(Teacher teacher)
    {
        _teachers.Add(teacher);
        _userStorage.AddUser((User)teacher);

    }

    public Teacher? GetTeacherByUserId(Guid id)
    {
        foreach (var teacher in _teachers)
        {
            if (teacher.UserId == id)
                return teacher;
        }
        return null;
    }

    public List<Teacher>? GetAllTeacher()
    {
        var list = new List<Teacher>();
        for (int i = 0; i < _teachers.Count; i++)
        {
            list.Add(_teachers[i]);
        }
        return list;
    }
    public Teacher? GetTeacherByUserName(string userName)
    {
        foreach (var teacher in _teachers)
        {
            if (teacher.UserName == userName)
                return teacher;
        }
        return null;
    }
    public Teacher? GetTeacherByTeacherId(int id)
    {
        foreach (var teacher in _teachers)
        {
            if (teacher.TeacherId == id)
                return teacher;
        }
        return null;
    }

    public void seed()
    {
        var teacher1 = new Teacher("saeed","abcde","123", EnumRoles.Teacher);
        AddTeacher(teacher1);
        var student1 = new Student("sina", "abcd", "123", EnumRoles.Student, teacher1);
        AddStudentToList(student1, teacher1.TeacherId);
        var student2 = new Student("bahar", ";kuhrglwtr", "123", EnumRoles.Student, teacher1);
        AddStudentToList(student2, teacher1.TeacherId);
        var student3 = new Student("gholi", ";kjahgkjwe", "123", EnumRoles.Student, teacher1);
        AddStudentToList(student3,teacher1.TeacherId);
        var student4 = new Student("kobra", "ljshgfoqe", "123", EnumRoles.Student, teacher1);
        AddStudentToList(student4, teacher1.TeacherId);
    }
    public void AddStudentToList(Student student, int teacherId)
    {
       var teacher = GetTeacherByTeacherId(teacherId);
        teacher.Students.Add(student);
    }


}