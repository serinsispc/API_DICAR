using DAL.Models.Tables;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controler.Tables
{
    public class RutaActualizacionEquipo_controler
    {
        public static async Task<RutaActualizacionEquipo> Consultar(string db, string NombreEquipo)
        {
            try
            {
                var cn = new ConnectionSQL();
                var query = $"select *from RutaActualizacionEquipo where nombre_equipo_local={NombreEquipo}";
                var resultado = await cn.EjecutarConsulta(db, query);
                if (resultado != null)
                {
                    return JsonConvert.DeserializeObject<RutaActualizacionEquipo>(resultado);
                }
                else
                {
                    return new RutaActualizacionEquipo();
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return new RutaActualizacionEquipo();
            }
        }
    }
}
