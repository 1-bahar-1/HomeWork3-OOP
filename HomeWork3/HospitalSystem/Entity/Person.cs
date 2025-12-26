using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Entity
{
    public abstract class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string NationalId { get; set; }

        protected Person(string name, int age, string nationalId)
        {
            Name = name;
            Age = age;
            NationalId = nationalId;
        }

        public virtual string GetDetails()
        {
            return $"Name: {Name}, Age: {Age}, NationalId: {NationalId}";
        }

    }
}
