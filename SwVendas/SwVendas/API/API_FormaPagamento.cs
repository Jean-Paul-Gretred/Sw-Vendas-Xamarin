using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_FormaPagamento
    {
        public static async Task<List<Models_API.T_FORMA_PAGAMENTO>> Get_FormasPagamento(string URI)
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
                            return JsonConvert.DeserializeObject<Models_API.T_FORMA_PAGAMENTO[]>(ProdutoJsonString).ToList();
                        }
                        else
                        {
                            throw new Exception("Não foi possível obter formas de pagamento : " + response.StatusCode);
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
