using DAL.Models.Tables;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAL.Controler.Tables
{
    public class VersionSoftware_controler
    {
        public static async Task<int> UltimaVersion(string db)
        {
            try
            {
                var cn = new ConnectionSQL();

                // Sacamos el máximo id_versionsoftware. Si no hay registros, devolvemos 0.
                var query = @"
                    SELECT ISNULL(MAX(id_versionsoftware), 0) AS UltimaVersion
                    FROM VersionSoftware;
                ";

                var resultado = await cn.EjecutarConsulta(db, query);

                if (string.IsNullOrWhiteSpace(resultado))
                    return 0;

                // Asumiendo que EjecutarConsulta devuelve un DataTable serializado a JSON
                // Ej: [ { "UltimaVersion": 5 } ]
                var filas = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(resultado);

                if (filas != null && filas.Count > 0 &&
                    filas[0].ContainsKey("UltimaVersion") &&
                    filas[0]["UltimaVersion"] != null)
                {
                    if (int.TryParse(filas[0]["UltimaVersion"].ToString(), out int valor))
                        return valor;
                }

                return 0;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                // No mostramos MessageBox aquí porque esto es capa DAL/servidor
                return 0;
            }
        }

        public static async Task<VersionSoftware> Consultar(string db, int VersionActual)
        {
            try
            {
                var cn = new ConnectionSQL();

                // Como VersionActual es int, no hay riesgo de inyección
                var query = $@"
                    SELECT *
                    FROM VersionSoftware
                    WHERE id_versionsoftware = {VersionActual};
                ";

                var resultado = await cn.EjecutarConsulta(db, query);

                if (!string.IsNullOrWhiteSpace(resultado))
                {
                    // Mantengo el MISMO patrón que ya usas en RutaActualizacionEquipo_controler
                    return JsonConvert.DeserializeObject<VersionSoftware>(resultado);
                }
                else
                {
                    // Sin registros → objeto vacío (puedes cambiarlo a null si prefieres)
                    return new VersionSoftware();
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                // No mostramos MessageBox aquí; esto es capa servidor
                return new VersionSoftware();
            }
        }
    }
}
