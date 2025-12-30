using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models.Tables
{
    public class ReporteActualizacionEquipo
    {
        public int id_reposte_actualizacion_equipo { get; set; }
        public Nullable<System.DateTime> fecha_actualizacion_equipo { get; set; }
        public Nullable<System.TimeSpan> hora_actualizacion_equipo { get; set; }
        public string nombre_equipo_actualizado { get; set; }
        public string nombre_version_actualizado { get; set; }
    }
}
