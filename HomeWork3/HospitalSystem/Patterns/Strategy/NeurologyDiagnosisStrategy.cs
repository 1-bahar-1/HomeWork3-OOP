using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Strategy
{
    public class NeurologyDiagnosisStrategy :IDiagnosisStrategy
    {
        public string Diagnose(Patient patient, Doctor doctor)
        {
            return $"Neurology: Possible migraine for patient {patient.PatientId} by Dr.{doctor.DoctorId}";
        }

    }
}
