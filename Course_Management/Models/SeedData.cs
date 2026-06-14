using Course_Management.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Models
{
    public static class SeedData
    {
        public static void SeedInitilize(out List<Course> courses, out List<Student> students)
        {
            courses = new()
            {
                new Course("Backend","",100m),
                new Course("Frontend","",90m)
            };
            students = new()
            {
                new Student("Nicat","ex@mail.com"),
                new Student("Fidan","ff@mail.com")
            };
        }
    }
}
