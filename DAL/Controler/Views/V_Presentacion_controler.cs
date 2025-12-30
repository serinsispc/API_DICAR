using DAL.Models.Views;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controler.Views
{
    public class V_Presentacion_controler
    {
        public static async Task<List<V_Presentacion>> Lista(string db)
        {
            try
            {
                var cn = new ConnectionSQL();
                var query = "SELECT * FROM V_Presentacion";
                var result = await cn.EjecutarConsulta(db, query, true);
                return JsonConvert.DeserializeObject<List<V_Presentacion>>(result);
            }
            catch(Exception ex)
            {
                string error = ex.Message;
                return new List<V_Presentacion>();
            }
        }
    }
}
