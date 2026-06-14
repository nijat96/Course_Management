using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Models.Concrete
{
    public class Course
    {
        private static int ID;
        public int Id { get; private set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; private set; }

        public Course(string? name, string? description, decimal price)
        {
            ID++;
            Id=ID;
            Name = name;
            Description = description;
            Price = price;
            IsActive = true;
        }
        public void DeactivateCourse()
        {
            IsActive = false;
        }

        public override string ToString()
        {
            return $"{Id,-4}|{Name,-10}|{Description,-15}|{Price,-4:C}";
        }
    }
}
