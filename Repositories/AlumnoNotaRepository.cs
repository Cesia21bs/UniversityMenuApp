using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class AlumnoNotaRepository : IAlumnoNota
    {
        public List<Models.AlumnoNota> GetAllAsync()
        {
            return new List<Models.AlumnoNota>()
            {
                        new Models.AlumnoNota { idAlumno = 1, idMateria = 1, nota = 100 },
                        new Models.AlumnoNota { idAlumno = 1, idMateria = 3, nota = 80 },
                        new Models.AlumnoNota { idAlumno = 2, idMateria = 2, nota = 95 },
                        new Models.AlumnoNota { idAlumno = 3, idMateria = 3, nota = 70 },
            };
        }

        object IAlumnoNota.GetAll()
        {
            return GetAll();
        }

        private object GetAll()
        {
            throw new NotImplementedException();
        }
    }
 }

