using Course_Management.Helpers;
using Course_Management.Models;
using Course_Management.Models.Concrete;
using Course_Management.Services.CourseServices;
using Course_Management.Services.PeymentService;
using Course_Management.Services.StudentService;

namespace Course_Management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students;
            List<Course> courses;
            List<StudentPayment> studentPayments = new();


            SeedData.SeedInitilize(out courses, out students);

            CourseService courseService = new(courses);
            StudentService studentService = new(students);
            PeymentService paymentService = new(studentPayments);


            while (true)
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Show Students");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Show Course");
                Console.WriteLine("5. Add Peyment");
                Console.WriteLine("6. Show Students GroupByCourse");

                Console.WriteLine("Select from menu");
                string choise = Console.ReadLine();

                switch (choise)
                {
                    case "1":
                        Console.WriteLine("Fill student data");
                        Console.WriteLine("Name:");
                        string studentName = Console.ReadLine();
                        Console.WriteLine("Email");
                        string studentEmail = Console.ReadLine();
                        studentService.AddStudent(new Student(studentName, studentEmail));
                        break;
                    case "2":
                        studentService.GetStudents().ForEach(x => Console.WriteLine(x.ToString()));
                        break;
                    case "3":
                        Console.WriteLine("Fill course details");
                        Console.WriteLine("Course Name");
                        string courseName = Console.ReadLine();
                        Console.WriteLine("Course Description");
                        string courseDescription = Console.ReadLine();
                        Console.WriteLine("Course Price");
                        decimal coursePrice;
                        decimal.TryParse(Console.ReadLine(), out coursePrice);
                        Course course = new(courseName,courseDescription,coursePrice);
                        courseService.AddCourse(course);
                        break;
                    case "4":
                        courseService.GetCourseList().ForEach(x => Console.WriteLine(x.ToString()));
                        break;
                    case "5":
                        StudentPayment payment = new();
                        Console.WriteLine("Student Id");
                        int studentId;
                        int.TryParse(Console.ReadLine(), out studentId);
                        Console.WriteLine("Course Id");
                        int coursesId;
                        int.TryParse(Console.ReadLine(), out coursesId);
                        payment.Student = studentService.GetStudentById(studentId);
                        payment.Course = courseService.GetCourseById(coursesId);
                        paymentService.AddPayment(payment);
                        break;
                    case "6":
                        var result = studentService.GetStudentsGroupByCourse(courses);
                        Console.WriteLine(result.ToText());
                        break;
                }

            }
        }
    }
}
