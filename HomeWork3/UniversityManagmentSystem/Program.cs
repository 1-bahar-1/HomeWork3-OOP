using UniversityManagmentSystem.Entity;

namespace UniversityManagmentSystem
{
    class Program
    {
        static void Main(string[] args)
        {

            List<Person> people = new List<Person>
        {
            new Student   { Name = "Ali"  , Age = 20, StudentID   = "93888", Major   = "Chemistry" },
            new Student   { Name = "Bahar", Age = 25, StudentID   = "76429", Major   = "Computer Science" },
            new Professor { Name = "Negin", Age = 40, ProfessorID = "98643", Subject = "Physics" }
        };


            foreach (var person in people)
            {
                Console.WriteLine(person.GetDetails());
            }
        }
    }

}
