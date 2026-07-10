using System;
using System.ComponentModel;

namespace SwVendas
{
    public class Lista_PVV
    {
        public string tipoVenda { get; set; }
        public string codigo { get; set; }
        public string emiss { get; set; }
        public string cliente_Cod { get; set; }
        public string razao_Social { get; set; }
        public decimal vlr_Venda { get; set; }
        public string vlr_Venda_Representacao { get; set; }
        public string vendedor { get; set; }
        public string status { get; set; }
        public string cod_Ped_Serv { get; set; }

        // DATA PARA COMPARAÇÃO E FILTRAGEM
        public DateTime? pv_data { get; set; }
    }
}
