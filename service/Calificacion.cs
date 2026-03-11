using UniversityMenuApp.Interface;
using UniversityMenuApp.Repositories;
using UniversityMenuApp.Models; 

namespace UniversityMenuApp.service
{
    public partial class Calificacion : IAlumnoNota
    {
        private readonly IStudentsInterface stdrepo;
        private readonly ISubjectsRepository sbjrepo;
        private readonly IAlumnoNota alurepo;

        public Calificacion(IStudentsInterface stdrepo, ISubjectsRepository sbjrepo, IAlumnoNota alurepo)
        {
            this.stdrepo = stdrepo;
            this.sbjrepo = sbjrepo;
            this.alurepo = alurepo;
        }
        public List<AlumnoNota> NotapAlumno(int idAlumno)
        {
            var alumnos = stdrepo.GetStudents();
            var materias = sbjrepo.GetSubjets();
            var notas = alurepo.GetAll();

            var resultado = (from nota in notas
                             join alumno in alumnos on nota.idAlumno equals alumno.Id
                             join materia in materias on nota.idAsignatura equals materia.idAsig
                             where alumno.Id == idAlumno
                             select nota).ToList();

            return resultado;
        }
        public double CalcularPromedio(int idAlumno)
        {
            var notas = alurepo.GetAll().Where(n => n.idAlumno == idAlumno).ToList();

            if (notas.Count == 0) return 0;

            return notas.Average(n => n.nota);
        }
        public void DoWork()
        {
        }

        public object GetAll()
        {
            throw new NotImplementedException();
        }

        public List<AlumnoNota> GetAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}