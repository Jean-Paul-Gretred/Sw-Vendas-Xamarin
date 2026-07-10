using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_Estoque
    {
        public static async Task<List<Models_API.T_ESTOQUE>> Get_Estoque_Completo(string URI)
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
                            return JsonConvert.DeserializeObject<Models_API.T_ESTOQUE[]>(ProdutoJsonString).ToList();
                        }
                        else
                        {
                            throw new Exception("Não foi possível obter o estoque : " + response.StatusCode);
                        }
                    }
                }
                catch (Exception) { return null; }
            }
        }

        //----------------------------------------------------------------------------------------------------------------
        public static async Task<Models_API.T_ESTOQUE> Get_Estoque(string URI)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(URI);
                    if (response.IsSuccessStatusCode)
                    {
                        var UsuarioJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<Models_API.T_ESTOQUE>(UsuarioJsonString);
                    }
                    else
                    {
                        throw new Exception("Falha ao obter o estoque : " + response.StatusCode);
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
