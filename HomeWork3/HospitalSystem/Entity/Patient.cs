using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Entity
{
    public class Patient : Person
    {
        public string PatientId { get; set; }
        public List<string> MedicalHistory { get; } = new();

        public Patient(string patientId, string name, int age, string nationalId)
            : base(name, age, nationalId)
        {
            PatientId = patientId;
        }

        public void AddToMedicalHistory(string diagnosis)
        {
            if (!string.IsNullOrWhiteSpace(diagnosis))
            {
                MedicalHistory.Add(diagnosis);
            }
        }

        public override string GetDetails()
        {
            return base.GetDetails() + $", PatientId: {PatientId}, HistoryCount: {MedicalHistory.Count}";
        }

    }
}
