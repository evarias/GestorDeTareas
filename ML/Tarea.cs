using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Tarea
    {
        public int IdTarea { get; set; }

        [Required(ErrorMessage = "Nombre Requerido")]
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public ML.Prioridad Prioridad { get; set; }

        public  ML.Estado Estado { get; set; }

        public string FechaLimite { get; set; }

        [Range(0, 100, ErrorMessage = "El rango debe ser entre 0 y 100")]
        public int PorcentajeProgreso { get; set; }

        public List<object> Tareas { get; set; }
    }
}
