using Course_Management.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Models.Concrete
{
    public class Student : Person
    {
        private static int ID;
        public List<Course>? EnrolledCourses { get; set; } = new List<Course>();
        public Dictionary<Course, decimal>? Grades { get; set; } = new Dictionary<Course, decimal>();
        public Student(string? fullName, string? email) : base(fullName, email)
        {
            ID++;
            Id=ID;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach(var item in EnrolledCourses)
            {
                sb.AppendLine(item.Name);
            }
           

            return $"{Id}, {FullName}, {Email} \nEnrolled Courses:\n{sb}";
        }
    }
}
