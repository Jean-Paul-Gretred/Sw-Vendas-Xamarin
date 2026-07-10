using Newtonsoft.Json;
using SwVendas.Models_Exibicao_Controle;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SwVendas.API
{
    class API_Server
    {
        public static async Task<Models_API.SERVER> GetServer(string URI)
        {
            var httpClient = new HttpClient();

            try
            {
                var response = await httpClient.GetAsync(URI);
                if (response.IsSuccessStatusCode)
                {
                    var UsuarioJsonString = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Models_API.SERVER>(UsuarioJsonString);
                }
                else
                {
                    throw new Exception("Falha ao obter o server : " + response.StatusCode);
                }
            }
            catch (Exception)
            {
                return null;
            }

        }
        public static async Task<RetornoSimples> GetParametro(string URI)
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
                    throw new Exception("Falha ao obter o parametro : " + response.StatusCode);
                }
            }
            catch (Exception)
            {
                RetornoSimples rt = new RetornoSimples();
                rt.retorno = "n";
                return rt;
            }

        }
    }
}
