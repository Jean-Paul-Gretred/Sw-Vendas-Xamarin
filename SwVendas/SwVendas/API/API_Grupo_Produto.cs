using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_Grupo_Produto
    {
        public static async Task<List<T_GRUPO>> Get_GrupoProdutos(string URI)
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
                            return JsonConvert.DeserializeObject<T_GRUPO[]>(ProdutoJsonString).ToList();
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
