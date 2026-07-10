using Newtonsoft.Json;
using SwVendas.Models_Exibicao_Controle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas.API
{
    public class API_Vendedor
    {
        public static async Task<List<Models_API.T_VENDEDOR>> GetVendedor(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var PvJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<Models_API.T_VENDEDOR[]>(PvJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível obter os vendedores : " + response.StatusCode);
                    }
                }
            }
        }
        public static async Task<RetornoSimples> GetSaldoSucata(string URI)
        {
            var httpClient = new HttpClient();

            try
            {
                var response = await httpClient.GetAsync(URI);
                if (response.IsSuccessStatusCode)
                {
                    var UsuarioJsonString = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<RetornoSimples>(UsuarioJsonString);
                }
                else
                {
                    throw new Exception("Falha ao obter a sucata : " + response.StatusCode);
                }
            }
            catch (Exception)
            {
                RetornoSimples rt = new RetornoSimples();
                rt.retorno = "--";
                return rt;
            }

        }
    }
}
