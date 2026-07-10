using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SwVendas.Models_API
{
    public class FinanceiroAtrasado
    {
        
            public string tV_COD { get; set; }
            public string vA_COD { get; set; }
            public string nuM_PARC { get; set; }
            public DateTime pR_DAT_VEN { get; set; }
            public float valoR_PARC_ATRASADO { get; set; }
        public string Valor_Convertido
        {
            get
            {
                return valoR_PARC_ATRASADO.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
        public string VA_DATA_Convertido
        {
            get
            {

                string dataFormatada = pR_DAT_VEN.ToString("dd/MM/yyyy");
                return dataFormatada;
            }
        }
        public string Venda_Convertido
        {
            get
            {

                string vendaFormatada = tV_COD + "-" + vA_COD;
                return vendaFormatada;
            }
        }

    }
   
}
