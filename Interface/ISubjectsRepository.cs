using UniversityMenuApp.Models;

namespace UniversityMenuApp.Interface
{
    public interface ISubjectsRepository
    {
        IEnumerable<Subjets> GetAll();
        object GetSubjets();
    }
}
