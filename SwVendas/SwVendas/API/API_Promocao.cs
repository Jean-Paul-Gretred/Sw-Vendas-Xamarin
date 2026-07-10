using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_Promocao
    {
        public static async Task<List<T_PROMOCAO>> Get_Promocoes(string URI)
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
                            return JsonConvert.DeserializeObject<T_PROMOCAO[]>(ProdutoJsonString).ToList();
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

        public static async Task<List<T_ITEM_PROMOCAO>> Get_Item_Promocoes(string URI)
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
                            return JsonConvert.DeserializeObject<T_ITEM_PROMOCAO[]>(ProdutoJsonString).ToList();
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
