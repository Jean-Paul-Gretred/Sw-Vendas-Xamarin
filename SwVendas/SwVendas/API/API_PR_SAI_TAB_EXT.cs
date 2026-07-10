using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_PR_SAI_TAB_EXT
    {
        public static async Task<List<Models_API.PR_SAI_TAB_EXT>> Get_PR_SAI_TAB_EXT(string URI)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    using (var response = await client.GetAsync(URI))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                            return JsonConvert.DeserializeObject<Models_API.PR_SAI_TAB_EXT[]>(ProdutoJsonString).ToList();
                        }
                        else
                        {
                            throw new Exception("Não foi possível obter PR_SAI_TAB_EXT : " + response.StatusCode);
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
