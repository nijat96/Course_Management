using Course_Management.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Models.Concrete
{
    public class Mentor : Person
    {
        private static int ID;
        public decimal HourlyRate { get; set; }
        public int WorkingHoursPerMounth { get; set; }
        public decimal Salary { get; private set; }
        public Course Courses { get; set; }
        public Mentor(string? fullName, string? email, decimal hourlyRate, int workingHoursPerMounth) : base(fullName, email)
        {
            ID++;
            Id = ID;
            HourlyRate = hourlyRate;
            WorkingHoursPerMounth = workingHoursPerMounth;
        }
        public void CalculateSalary()
        {
            Salary = HourlyRate * WorkingHoursPerMounth;
        }
    }
}
