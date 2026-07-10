using Java.Net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_Pedido_Venda
    {
        public static async Task<List<T_PEDIDO_VENDA>> GetPedidoVenda(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var PvJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T_PEDIDO_VENDA[]>(PvJsonString).ToList();
                    }
                    else
                    {
                        throw new Exception("Não foi possível obter o produto : " + response.StatusCode);
                    }
                }
            }
        }

        public static async Task<List<ConsultaPedidoVendaNoServidor>> GetConsultaPedidoVendaNoServidor(string URI)
        {
            using (var client = new HttpClient())
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var PvJsonString = await response.Content.ReadAsStringAsync();

                        List<ConsultaPedidoVendaNoServidor> cpvs = JsonConvert.DeserializeObject<ConsultaPedidoVendaNoServidor[]>(PvJsonString).ToList();
                        List<ConsultaPedidoVendaNoServidor> cpvs2 = new List<ConsultaPedidoVendaNoServidor>();

                        Decimal? total = 0;

                        foreach (var item in cpvs)
                        {
                            total += item.VALOR_PV;

                            cpvs2.Add(new ConsultaPedidoVendaNoServidor
                            {
                                TV_COD = item.TV_COD,
                                PV_COD = item.PV_COD,
                                PV_DATA = Convert.ToDateTime(item.PV_DATA).ToString("dd/MM/yyyy"),
                                CL_COD = item.CL_COD,
                                CL_RAZ_SOCIAL = item.CL_RAZ_SOCIAL,
                                VALOR_PV = item.VALOR_PV,
                                VE_NOME = item.VE_NOME,
                                PV_STATUS = item.PV_STATUS,
                                VALOR_PV_EXIBICAO = await App.cultInfo(item.VALOR_PV),
                                VALOR_TOTAL = await App.cultInfo(total)
                            });
                        }

                        return cpvs2;
                    }
                    else
                    {
                        throw new Exception("Não foi possível obter o produto : " + response.StatusCode);
                    }
                }
            }
        }

        public static async Task<bool> Enviar_Pedido(string URI, T_PEDIDO_VENDA pv)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var serializedUsuario = JsonConvert.SerializeObject(pv);
                    var content = new StringContent(serializedUsuario, Encoding.UTF8, "application/json");
                    var result = await client.PostAsync(URI, content);

                    string retorno = await result.Content.ReadAsStringAsync();
                    App.StatusCode = (int)result.StatusCode;
                }
            }
            catch (Exception)
            {
                
            }

            if (App.StatusCode >= 200 && App.StatusCode <= 207)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static async Task<bool> Enviar_Email(string URI)
        {
            using (var httpClient = new HttpClient())
            {
                // Define o método HTTP para GET (por padrão).
                var request = new HttpRequestMessage(HttpMethod.Get, URI);

                // Envia a requisição.
                HttpResponseMessage response = await httpClient.SendAsync(request);

                // Verifica se a requisição foi bem-sucedida (código de status 200).
                if (response.IsSuccessStatusCode)
                {
                    //Console.WriteLine("Requisição GET enviada com sucesso.");
                    return true;
                }
                else
                {
                    Console.WriteLine($"A requisição GET falhou com código de status: {response.StatusCode}");
                    return false;
                }
            }
        }
        public static async Task<byte[]> BuscarRelatorio(string uri)
        {
            using (var httpClient = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Get, uri);

                HttpResponseMessage response = await httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    // Conteúdo do PDF em bytes
                    var pdfBytes = await response.Content.ReadAsByteArrayAsync();

                    // Se veio vazio, trata como erro
                    if (pdfBytes == null || pdfBytes.Length == 0)
                        return null;

                    return pdfBytes;
                }
                else
                {
                    Console.WriteLine($"A requisição GET falhou com código de status: {response.StatusCode}");
                    return null;
                }
            }
        }

        public static async Task<bool> Enviar_Itens_Pedido(string URI, List<ItemPedidoVenda> ipvv)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var serializedUsuario = JsonConvert.SerializeObject(ipvv);
                    var content = new StringContent(serializedUsuario, Encoding.UTF8, "application/json");
                    var result = await client.PostAsync(URI, content);
                    App.StatusCode = (int)result.StatusCode;
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
