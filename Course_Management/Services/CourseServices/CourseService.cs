using Course_Management.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Services.CourseServices
{
    public class CourseService
    {
        private List<Course> _courses;
        public CourseService(List<Course> courses)
        {
            _courses = courses;
        }
        public void AddCourse(Course course)
        {
            _courses.Add(course);
        }
        public List<Course> GetCourseList() => _courses;
        public Course GetCourseById(int id) => _courses.Find(c => c.Id == id);
        public void UpdateCourse(int id, Course updatedCourse)
        {
            var course = GetCourseById(id);
            if (course != null)
            {
                course.Name = updatedCourse.Name;
                course.Description = updatedCourse.Description;
                course.Price = updatedCourse.Price;
            }
        }
        public void DeleteCourse(int id)
        {
            _courses.Find(c => c.Id == id).DeactivateCourse();

        }
    }
}
