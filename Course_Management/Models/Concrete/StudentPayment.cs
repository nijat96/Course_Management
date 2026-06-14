using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Models.Concrete
{
    public class StudentPayment
    {
        public int Id { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
