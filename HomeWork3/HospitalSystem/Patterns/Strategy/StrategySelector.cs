using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Strategy
{
    public class StrategySelector
    {
        public static IDiagnosisStrategy FromSpecialization(string specialization)
        {
            return specialization?.ToLower() switch
            {
                "cardiology" => new CardiologyDiagnosisStrategy(),
                "neurology" => new NeurologyDiagnosisStrategy(),
                _ => new GeneralDiagnosisStrategy()
            };
        }

    }
}
