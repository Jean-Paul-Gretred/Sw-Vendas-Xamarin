using Newtonsoft.Json;
using SwVendas.Models_API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_Produto
    {
        public static async Task<List<Models_API.T_PRODUTO_API>> GetProdutos(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<Models_API.T_PRODUTO_API[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível obter o produto : " + response.StatusCode);
                    }
                }
            }
        }
        //----------------------------------------------------------------------------------------------------------------
        public static async Task<Models_API.T_PRODUTO_API> GetProdutoById(string URI)
        {
            using (var client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(URI);
                if (response.IsSuccessStatusCode)
                {
                    var UsuarioJsonString = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Models_API.T_PRODUTO_API>(UsuarioJsonString);
                }
                else
                {
                    throw new Exception("Falha ao obter o produto : " + response.StatusCode);
                }
            }
        }

        
            public static async Task<List<Models_API.Ultimos_Pedidos>> GetUltimosPedidos(string URI)
            {
                using (var client = new HttpClient())
                {
                    using (var response = await client.GetAsync(URI))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                            return JsonConvert.DeserializeObject<Models_API.Ultimos_Pedidos[]>(ProdutoJsonString).ToList();
                        }
                        else
                        {
                            throw new Exception("Não foi possível obter os Pedidos : " + response.StatusCode);
                        }
                    }
                }
            }
        public static async Task<List<ExtratoSucata>> GetExtrato_Sucata(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<ExtratoSucata[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível Sucata:  " + response.StatusCode);
                    }
                }
            }
        }

        public static async Task<List<FinanceiroAtrasado>> GetFinanceiro_Atrasado(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<FinanceiroAtrasado[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível acesar o financeiro:  " + response.StatusCode);
                    }
                }
            }
        }
        public static async Task<List<ProdudoVendidoFornecedorFV>> GetProdutoVendidoFornecedorFV(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<ProdudoVendidoFornecedorFV[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível acesar os produtos do fornecedor:  " + response.StatusCode);
                    }
                }
            }
        }
    }
}
