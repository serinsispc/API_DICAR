using DAL.Models.Tables;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace DAL.Controler.Tables
{
    public class ReporteActualizacionEquipo_controler
    {
        public static async Task<ReporteActualizacionEquipo> Consultar(
            string db,
            string NombreEquipo,
            string NombreVersion)
        {
            try
            {
                var cn = new ConnectionSQL();

                // Escapamos comillas simples por seguridad
                var nombreEquipoSafe = (NombreEquipo ?? string.Empty).Replace("'", "''");
                var nombreVersionSafe = (NombreVersion ?? string.Empty).Replace("'", "''");

                var query = $@"
                    SELECT *
                    FROM ReporteActualizacionEquipo
                    WHERE nombre_equipo_actualizado = '{nombreEquipoSafe}'
                      AND nombre_version_actualizado = '{nombreVersionSafe}';
                ";

                var resultado = await cn.EjecutarConsulta(db, query);

                if (!string.IsNullOrWhiteSpace(resultado))
                {
                    // Siguiendo tu mismo patrón que en RutaActualizacionEquipo
                    return JsonConvert.DeserializeObject<ReporteActualizacionEquipo>(resultado);
                }
                else
                {
                    return new ReporteActualizacionEquipo();
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return new ReporteActualizacionEquipo();
            }
        }
    }
}
