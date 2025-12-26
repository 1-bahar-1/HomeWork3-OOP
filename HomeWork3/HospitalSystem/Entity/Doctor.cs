using HospitalSystem.Patterns.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Entity
{
    public class Doctor : Person
    {
        public string DoctorId { get; set; }
        public string Specialization { get; set; }

        private IDiagnosisStrategy _diagnosisStrategy;

        public Doctor(string doctorId, string name, int age, string nationalId, string specialization, IDiagnosisStrategy strategy)
            : base(name, age, nationalId)
        {
            DoctorId = doctorId;
            Specialization = specialization;
            _diagnosisStrategy = strategy;
        }

        public void SetStrategy(IDiagnosisStrategy strategy)
        {
            _diagnosisStrategy = strategy;
        }

        public void Diagnose(Patient patient)
        {
            var diagnosis = _diagnosisStrategy?.Diagnose(patient, this);
            if (!string.IsNullOrWhiteSpace(diagnosis))
            {
                patient.AddToMedicalHistory(diagnosis);
            }

        }
        public override string GetDetails()
        {
            return base.GetDetails() + $", DoctorId: {DoctorId}, Specialization: {Specialization}";
        }

    }
}