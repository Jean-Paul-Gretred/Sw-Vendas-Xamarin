using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SwVendas.API
{
    public class API_Fotos
    {
        public static async Task<List<Models_API.Foto>> GetFotos(string URI)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    var response = await client.GetAsync(URI);
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<Models_API.Foto[]>(ProdutoJsonString).ToList();
                    }
                    else { throw new Exception("Não foi possível obter as fotos : " + response.StatusCode); }
                }
                catch (Exception)
                {
                    return new List<Models_API.Foto>();
                }
            }
        }
        public static async Task<int> GetNumeroFotos(string URI)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    var response = await client.GetAsync(URI);
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<int>(ProdutoJsonString);
                    }
                    else { throw new Exception("Não foi possível obter o numero de fotos : " + response.StatusCode); }
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }
    }
}
