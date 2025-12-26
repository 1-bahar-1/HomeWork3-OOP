using HospitalSystem.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Entity
{
    public class Room
    {
        public string RoomNumber { get; }
        public int Capacity { get; }
        public List<Patient> Patients { get; } = new();

        public Room(string roomNumber, int capacity)
        {
            RoomNumber = roomNumber;
            Capacity = capacity;
        }

        public void AssignPatient(Patient patient)
        {
            if (Patients.Count >= Capacity)
                throw new RoomFullException($"Room {RoomNumber} is full.");

            if (Patients.Any(p => p.PatientId == patient.PatientId))
                return; // Already assigned

            Patients.Add(patient);
        }

        public void RemovePatient(string patientId)
        {
            var p = Patients.FirstOrDefault(x => x.PatientId == patientId);
            if (p != null) Patients.Remove(p);
        }

        public bool HasCapacity() => Patients.Count < Capacity;
    }

}

