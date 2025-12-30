using DAL.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controler.Tables
{
    public class Licencia_controler
    {
        public static async Task<Licencia> Consultar(string db,string clave)
        {
            try
            {
                var cn = new ConnectionSQL();
                var query = $"select *from Licencia where clave={clave}";
                var result = await cn.EjecutarConsulta(db, query);
                if (!string.IsNullOrEmpty(result))
                {
                    var lista = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Licencia>>(result);
                    if (lista != null && lista.Count > 0)
                    {
                        return lista[0];
                    }
                    else
                    {
                        return new Licencia();
                    }
                }
                else
                {
                   return new Licencia();
                }
            }
            catch(Exception ex)
            {
                 string error = ex.Message;
                return new Licencia();
            }
        }
    }
}
