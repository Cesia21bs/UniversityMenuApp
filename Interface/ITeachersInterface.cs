using UniversityMenuApp.Models;

namespace UniversityMenuApp.Interface
{
    public interface ITeachersInterface
    {
        IEnumerable<Teacher> GetAll();
        void Add(Teacher teacher);
    }
}
