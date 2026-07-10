using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwVendas
{
    public class API_SequenciaAutomatica
    {
        public static async Task<T_SEQUENCIA_AUTOMATICA> GetSeqAuto(string URI)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(URI);
            if (response.IsSuccessStatusCode)
            {
                var UsuarioJsonString = await response.Content.ReadAsStringAsync();
                App.StatusCode = (int)response.StatusCode;
                return JsonConvert.DeserializeObject<T_SEQUENCIA_AUTOMATICA>(UsuarioJsonString);
            }
            return new T_SEQUENCIA_AUTOMATICA();
        }
    }
}
