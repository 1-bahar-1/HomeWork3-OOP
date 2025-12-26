using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Factory
{
    public interface IPersonFactory
    {
        Patient CreatePatient(string patientId, string name, int age, string nationalId);
        Doctor CreateDoctor(string doctorId, string name, int age, string nationalId, string specialization);
    }
}
