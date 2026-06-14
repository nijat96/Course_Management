using Course_Management.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Services.PeymentService
{
    public class PeymentService
    {
        private List<StudentPayment> _studentPaymentList;

        public PeymentService(List<StudentPayment> studentPaymentList)
        {
            _studentPaymentList = studentPaymentList;
        }

        public void AddPayment(StudentPayment payment)
        {
            _studentPaymentList.Add(payment);
            payment.Student.EnrolledCourses.Add(payment.Course);
        }
        public List<StudentPayment> GetPayments() => _studentPaymentList;
        public StudentPayment GetPaymentById(int id) => _studentPaymentList.Find(p => p.Id == id);
        public void UpdatePayment(StudentPayment payment)
        {
            var existingPayment = GetPaymentById(payment.Id);
            if (existingPayment != null)
            {
                existingPayment.Student = payment.Student;
                existingPayment.Course = payment.Course;
            }
        }
        public void DeletePayment(int id)
        {
            var payment = GetPaymentById(id);
            if (payment != null)
            {
                _studentPaymentList.Remove(payment);
                payment.Student.EnrolledCourses.Remove(payment.Course);
            }
        }
    }
}
