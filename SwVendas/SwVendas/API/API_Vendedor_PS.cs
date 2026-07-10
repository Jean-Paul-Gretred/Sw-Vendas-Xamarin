using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_Vendedor_PS
    {
        public static async Task<List<T_VENDEDOR_PS>> GetVendedor_PS(string URI)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    using (var response = await client.GetAsync(URI))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            var PvJsonString = await response.Content.ReadAsStringAsync();
                            return JsonConvert.DeserializeObject<T_VENDEDOR_PS[]>(PvJsonString).ToList();
                        }
                        else
                        {
                            return null;
                            //throw new Exception("Não foi possível obter os vendedoresPS : " + response.StatusCode);
                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }
    }
}
