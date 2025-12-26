using HospitalSystem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Patterns.Singleton
{
    public class HospitalProvider :IHospitalProvider
    {
        private static readonly Lazy<HospitalProvider> _lazy = new(() => new HospitalProvider());


        public static HospitalProvider Current => _lazy.Value;

        public Hospital Instance { get; }

        private HospitalProvider()
        {
            // می‌توانید نام بیمارستان را از تنظیمات بخوانید
            Instance = new Hospital("Central Hospital");
        }

    }
}
