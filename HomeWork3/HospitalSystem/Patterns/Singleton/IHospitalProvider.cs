using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Singleton
{
    public interface IHospitalProvider
    {
        Hospital Instance { get; }

    }
}
