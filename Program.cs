// See https://aka.ms/new-console-template for more information

using W8_CW1;

internal class Program
{
    static void Main(string[] args)
    {
        var studentStorage = new StudentStorage();
        var teacherStorage = new TeacherStroge();
        studentStorage.seed();
        teacherStorage.seed();
       
        while (true)
        {
            var logInUser = LogIn();
            if (logInUser != null)
            {
                if (logInUser.Role == EnumRoles.Student)
                {
                    StudentPanel((Student)logInUser);
                }
                else if (logInUser.Role == EnumRoles.Teacher)
                {
                    TeacherPanel((Teacher)logInUser);
                }
            }
            else
            {
                Console.WriteLine("Invalid Info!!");
            }
        }
    }
    public static User? LogIn()
    {
        Console.WriteLine("Enter Your User Name : ");
        string userName = Console.ReadLine();

        Console.WriteLine("Enter Your Password : ");
        string password = Console.ReadLine();
        var userStorage = new UserStorage();
        var users = userStorage.GetAllUser();
        if (users == null || users.Count == 0)
            throw new ArgumentNullException("List Is Empty !!!!");
        else
        {
            foreach (var user in users)
            {
                if (user.UserName == userName && user.CheckPassword(password))
                {
                    Console.WriteLine("Login Succesfuly");
                    return user;
                }
                
                //else if (!user.UserName.Contains(userName))
                //{
                //    throw new Exception("Input Invalid !!!!");

                //}

            }
            return null;
        }
    }
    public void StatutLogIn()
    {

    }
    public static void StudentPanel(Student student)
    {
        bool run = true;
        while (run)
        {
            Console.Clear();
            Console.WriteLine("Student Welcom");
            Console.WriteLine("1. Show My Info : ");
            Console.WriteLine("2. Show My Teacher Name :");
            Console.WriteLine("3. Exit");
           
            Console.WriteLine("Enter Your Choice :");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.WriteLine($"FullNmae : {student.FullName}\n" +
                        $"UserName : {student.UserName}\n" +
                        $"Student Id : {student.StudentId}");
                    Console.WriteLine("Press Any Key To Continue...");
                    Console.ReadKey();
                    break;
                case "2":
                    Console.WriteLine($"Teacher Name : {student.Teacher.FullName}");
                    Console.WriteLine("Press Any Key To Continue...");
                    Console.ReadKey();
                    break;
                case "3":
                    run = false;
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    Console.WriteLine("Press Any Key To Continue...");
                    Console.ReadKey();
                    break;
            }
        }
    }
    public static void TeacherPanel(Teacher teacher)
    {
        bool run = true;
        while (run)
        {
            Console.Clear();
            Console.WriteLine("Teacher Welcom");
            Console.WriteLine("1. Show My Info : ");
            Console.WriteLine("2. Show My Students List :");
            Console.WriteLine("3. Exit");
            Console.WriteLine("Enter Your Choice :");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.WriteLine(teacher.ShowInfo());
                    Console.WriteLine("Press Any Key To Continue...");
                    Console.ReadKey();
                    break;
                case "2":
                    foreach(var student in teacher.Students)
                    {
                        Console.WriteLine(student.ShowInfo());
                    }
                    Console.WriteLine("Press Any Key To Continue...");
                    Console.ReadKey();
                    break;
                case "3":
                    run = false;
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    Console.WriteLine("Press Any Key To Continue...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}