using UniversityMenuApp.Interface;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class StudentsRepository : IStudentsInterface
    {
        public IEnumerable<Student> GetAll()
            {
            return new List<Student>()
            {
                new Student { id = 1, idStudent = 1},
                new Student { id = 2, idStudent = 2},
                new Student { id = 3, idStudent = 3},
            };
        }
    }
}
