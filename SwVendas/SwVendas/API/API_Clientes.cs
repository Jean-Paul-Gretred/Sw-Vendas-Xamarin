using Newtonsoft.Json;
using SwVendas.Models_API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_Clientes
    {
        // CLIENTE
        public static async Task<List<T_CLIENTE>> GetClientes(string URI)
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
                            return JsonConvert.DeserializeObject<T_CLIENTE[]>(ProdutoJsonString).ToList();
                        }
                        else { 
                            throw new Exception("Não foi possível obter clientes : " + response.StatusCode); 
                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        // CONTATO
        public static async Task<List<T_CONTATO_CLIENTE>> GetClientes_Contato(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T_CONTATO_CLIENTE[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível obter clientes (CONTATO) : " + response.StatusCode);
                    }
                }
            }
        }

        // ENDEREÇO
        public static async Task<List<T_END_CLIENTE>> GetClientes_Endereco(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T_END_CLIENTE[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível obter clientes (ENDEREÇO): " + response.StatusCode);
                    }
                }
            }
        }
       
    }
}
