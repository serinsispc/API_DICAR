using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models.Tables
{
    public class RutaActualizacionEquipo
    {
        public int id_ruta_equipo_local { get; set; }
        public string nombre_equipo_local { get; set; }
        public string ruta_aplicaion_actualizacion { get; set; }
        public string ruta_carpeta_actualizacion { get; set; }
        public string ruta_facturas { get; set; }
        public string rutaImagen { get; set; }
        public string rutaArchivos { get; set; }
        public string rutaTutoriales { get; set; }
    }
}
