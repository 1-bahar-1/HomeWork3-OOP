using HospitalSystem.Entity;
using HospitalSystem.Exceptions;
using HospitalSystem.Patterns.Factory;
using HospitalSystem.Patterns.Singleton;
using HospitalSystem.Services;

namespace HospitalSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Singleton Hospital
            var hospital = HospitalProvider.Current.Instance;

            // Rooms
            hospital.AddRoom(new Room("101", 2));
            hospital.AddRoom(new Room("102", 1));

            // Factory
            var factory = new PersonFactorycs();

            // Doctors
            var doc1 = factory.CreateDoctor("D-001", "Dr. Sara", 40, "NID-987", "Cardiology");
            var doc2 = factory.CreateDoctor("D-002", "Dr. Ali", 38, "NID-654", "Neurology");

            hospital.AddDoctor(doc1);
            hospital.AddDoctor(doc2);

            // Patients
            var p1 = factory.CreatePatient("P-100", "Reza", 30, "NID-123");
            var p2 = factory.CreatePatient("P-101", "Mina", 27, "NID-456");
            var p3 = factory.CreatePatient("P-102", "Sahar", 22, "NID-789");

            // Admission service
            var admission = new AdmissionService(hospital);

            // Admit patients
            TryAdmit(admission, p1);
            TryAdmit(admission, p2);
            TryAdmit(admission, p3); // ممکن است ظرفیت پر شود

            // Diagnose
            doc1.Diagnose(p1);
            doc2.Diagnose(p2);

            Console.WriteLine($"Patient {p1.PatientId} history count: {p1.MedicalHistory.Count}");
            Console.WriteLine($"Patient {p2.PatientId} history count: {p2.MedicalHistory.Count}");

            // Discharge
            var discharged = admission.Discharge("P-100");
            Console.WriteLine(discharged ? "patient P-100 was discharged" : "patient not found");

            // Try assign to a full room explicitly to see exception
            try
            {
                var room101 = hospital.Rooms.Find(r => r.RoomNumber == "101");
                if (room101 != null)
                {
                    room101.AssignPatient(factory.CreatePatient("P-103", "Nima", 19, "NID-222"));
                    room101.AssignPatient(factory.CreatePatient("P-104", "Arash", 21, "NID-333")); // احتمالاً پر می‌شود
                    room101.AssignPatient(factory.CreatePatient("P-105", "Ava", 25, "NID-444"));   // پرتاب استثنا
                }
            }
            catch (RoomFullException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }
        private static void TryAdmit(AdmissionService admission, Patient p)
        {
            try
            {
                var ok = admission.Admit(p, out var msg);
                Console.WriteLine(msg);
            }
            catch (RoomFullException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

    }
}