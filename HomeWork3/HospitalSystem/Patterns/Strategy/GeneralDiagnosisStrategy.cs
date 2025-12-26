using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Strategy
{
    public  class GeneralDiagnosisStrategy :IDiagnosisStrategy
    {
        public string Diagnose(Patient patient, Doctor doctor)
        {
            return $"General: Common cold suspected for patient {patient.PatientId} by Dr.{doctor.DoctorId}";
        }

    }
}
