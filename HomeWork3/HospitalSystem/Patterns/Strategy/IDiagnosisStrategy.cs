using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Strategy
{
    public interface IDiagnosisStrategy
    {
        string? Diagnose(Patient patient, Doctor doctor);


    }
}
