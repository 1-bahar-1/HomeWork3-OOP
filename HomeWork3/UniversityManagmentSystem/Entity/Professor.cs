using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagmentSystem.Entity
{
    public class Professor : Person
    {
        public string ProfessorID { get; set; }
        public string Subject { get; set; }
        public override string GetDetails()
        {
            return $"Professor - Name: {Name}, Age: {Age}, , ProfessorID: {ProfessorID}, Subject: {Subject}";
        }

    }
}
