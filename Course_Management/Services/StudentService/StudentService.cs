using Course_Management.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Services.StudentService
{
    public class StudentService
    {
        private List<Student> _students;
        public StudentService(List<Student> students)
        {
            _students = students;
        }
        public List<Student> GetStudents() => _students;
        public void AddStudent(Student student) => _students.Add(student);
        public Student GetStudentById(int id) => _students.Find(s => s.Id == id);
        public void UpdateStudentInfo(int id, Student updatedStudent)
        {
            var student = GetStudentById(id);
            if (student != null)
            {
                student.FullName = updatedStudent.FullName;
                student.Email = updatedStudent.Email;
            }
        }
        public void DeleteStudent(int id)
        {
            _students.Find(s => s.Id == id).Deactivate();
        }
        public List<Student> GetStudentsByCourse(Course course)
        {
            return _students.FindAll(s => s.EnrolledCourses.Contains(course));
        }

        public Dictionary<Course, List<Student>> GetStudentsGroupByCourse(List<Course> courses)
        {
            var result = new Dictionary<Course, List<Student>>();
            foreach (var course in courses)
            {
                result.Add(course, GetStudentsByCourse(course));
            }
            return result;
        }
    }
}
