using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Proyecto_1.Models
{
    public class clsMatricula
    {
        [Key]
        public int IdMatricula { get; set; }
        public int IdEstudiante { get; set; }
        public int IdCursoCuatrimestre { get; set; }
        public DateTime FechaMatricula { get; set; }
    }
}