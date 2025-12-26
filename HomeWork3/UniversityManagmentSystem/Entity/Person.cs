using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagmentSystem.Entity
{
    public class Person
    {
        public string Name { get; set; }
        public Int16 Age { get; set; }
        public virtual string GetDetails()
        {
            return $"Name: {Name}, Age: {Age}";
        }

    }
}
