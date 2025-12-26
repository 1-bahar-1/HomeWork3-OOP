using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Services
{
    public class AdmissionService
    {
        private readonly Hospital _hospital;

        public AdmissionService(Hospital hospital)
        {
            _hospital = hospital;
        }

        public bool Admit(Patient patient, out string message)
        {
            return _hospital.AdmitPatient(patient, out message);
        }

        public bool Discharge(string patientId)
        {
            return _hospital.DischargePatient(patientId);
        }

    }
}
