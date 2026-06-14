using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Models.Abstract
{
    public abstract class Person
    {
        public int Id { get; protected set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; private set; }

        protected Person(string? fullName, string? email)
        {
            FullName = fullName;
            Email = email;
            IsActive = true;
        }
        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
