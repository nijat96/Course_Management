using Course_Management.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Course_Management.Helpers
{
    public static class StudentExtentions
    {
        public static string ToText(this Dictionary<Course, List<Student>> groupByCourse)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in groupByCourse)
            {
                sb.AppendLine(item.Key.Name);
                item.Value.ForEach(x=>sb.AppendLine(x.FullName));
            }
            return sb.ToString();
        }
    }
}
