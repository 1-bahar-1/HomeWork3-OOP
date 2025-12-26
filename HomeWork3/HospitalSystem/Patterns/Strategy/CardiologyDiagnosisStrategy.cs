using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Strategy
{
    public class CardiologyDiagnosisStrategy :IDiagnosisStrategy
    {
        public string Diagnose(Patient patient, Doctor doctor)
        {
            // نمونه ساده از منطق تخصص قلب
            return $"Cardiology: Suspected hypertension for patient {patient.PatientId} by Dr.{doctor.DoctorId}";
        }

    }
}
