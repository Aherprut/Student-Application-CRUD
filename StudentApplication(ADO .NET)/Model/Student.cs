using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApplication_ADO_.NET_.Model
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Marks { get; set; }

        public override string ToString()
        {
            return $"Name: {Name}, Marks: {Marks}";
        }
    }
}
