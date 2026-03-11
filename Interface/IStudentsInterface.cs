using UniversityMenuApp.Models;

namespace UniversityMenuApp.Interface
{
    public interface IStudentsInterface
    {
        IEnumerable<Student> GetAll();
        object GetStudents();
    }
}
