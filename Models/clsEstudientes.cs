using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto_1.Models
{
    public class clsEstudientes
    {
        [Key]
        public int IdEstudiante { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Provincia { get; set; }
        public string Canton { get; set; }
        public string Distrito { get; set; }
        public string Email { get; set; }
        public bool Activo { get; set; }



        public int IdCurso { get; set; }
        public int IdCuatrimestre { get; set; }
        public List<int> IdCursosSeleccionados { get; set; }
        public string CursoNombre { get; set; }
        public string CuatrimestreNombre { get; set; }
        public DateTime FechaMatricula { get; set; }
        public List<clsCurso> Cursos { get; set; }

    }
}