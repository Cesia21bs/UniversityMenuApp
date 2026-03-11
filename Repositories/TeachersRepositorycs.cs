using UniversityMenuApp.Interface;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class TeachersRepository : ITeachersInterface
    {
        private static readonly List<Teacher> _teachers = new();

        public IEnumerable<Teacher> GetAll() => _teachers;

        public void Add(Teacher teacher)
        {
            teacher.id = _teachers.Count + 1;
            _teachers.Add(teacher);
        }
    }
}
