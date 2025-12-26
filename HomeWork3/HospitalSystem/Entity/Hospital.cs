using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalSystem.Entity
{
    public class Hospital
    {
        public string Name { get; }
        public List<Doctor> Doctors { get; } = new();
        public List<Room> Rooms { get; } = new();

        internal Hospital(string name)
        {
            Name = name;
        }

        public void AddDoctor(Doctor doctor) => Doctors.Add(doctor);
        public void AddRoom(Room room) => Rooms.Add(room);

        public bool AdmitPatient(Patient patient, out string message)
        {
            var room = Rooms.FirstOrDefault(r => r.HasCapacity());
            if (room == null)
            {
                message = "The capacity is complate!";
                return false;
            }

            room.AssignPatient(patient);
            message = $"Patient added to room {room.RoomNumber} ";
            return true;
        }

        public bool DischargePatient(string patientId)
        {
            foreach (var room in Rooms)
            {
                var before = room.Patients.Count;
                room.RemovePatient(patientId);
                if (room.Patients.Count < before)
                    return true;
            }
            return false;
        }

    }
}