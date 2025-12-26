using HospitalSystem.Entity;
using HospitalSystem.Patterns.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Factory
{
    public class PersonFactorycs : IPersonFactory
    {
        public Patient CreatePatient(string patientId, string name, int age, string nationalId)
        {
            return new Patient(patientId, name, age, nationalId);
        }

        public Doctor CreateDoctor(string doctorId, string name, int age, string nationalId, string specialization)
        {
            var strategy = StrategySelector.FromSpecialization(specialization);
            return new Doctor(doctorId, name, age, nationalId, specialization, strategy);
        }

    }
}
