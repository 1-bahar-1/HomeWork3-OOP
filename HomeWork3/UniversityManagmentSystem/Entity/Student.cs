using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagmentSystem.Entity
{
    public class Student : Person
    {
        public string StudentID { get; set; }
        public string Major { get; set; }

        public override string GetDetails()
        {
            return $"Student - Name: {Name}, Age: {Age}, StudentID: {StudentID}, Major: {Major}";
        }


    }
}
