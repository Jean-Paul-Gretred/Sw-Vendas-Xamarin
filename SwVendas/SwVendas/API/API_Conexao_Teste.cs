using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas.API
{
    class API_Conexao_Teste
    {
        public static async Task<List<Models_API.Conexao_Teste>> Get_Conexao(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<Models_API.Conexao_Teste[]>(ProdutoJsonString).ToList();
                    }
                    else { throw new Exception("Não foi possível obter clientes : " + response.StatusCode); }
                }
            }
        }

        public static async Task<bool> Teste_Conexao(string URI)
        {
            var client = new HttpClient();
            try
            {
                var response = await client.GetAsync(URI);

                if (response.IsSuccessStatusCode) { return true; }
                else { return false; } // CONSEGUIU CONEXÃO MAS HOUVE ERRO, NUM != 200.
            }
            catch (Exception)
            {
                return false; // TOTALMENTE SEM CONEXÃO.
            }
        }
    }
}
