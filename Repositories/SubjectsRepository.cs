using UniversityMenuApp.Interface;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class SubjectsRepository : ISubjectsRepository
    {
        public IEnumerable<Subjets> GetAll()
        {
            return new List<Subjets>()
            {
                new Subjets { id = 1, name = 1},
                new Subjets { id = 2, name = 2},
                new Subjets { id = 3, name = 3},
            };
        }
    }
}