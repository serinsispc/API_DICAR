using DAL.Models.Views;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controler.Views
{
    public class V_Proveedor_controler
    {
        public static async Task<List<V_Proveedor>> Lista(string db)
        {
            try
            {
                var cn = new ConnectionSQL();
                var query = "SELECT * FROM V_Proveedor";
                var lista = await cn.EjecutarConsulta(db, query, true);
                return JsonConvert.DeserializeObject<List<V_Proveedor>>(lista);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
