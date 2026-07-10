using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SwVendas.Models_API
{
    public class ProdudoVendidoFornecedorFV
    {
        public string VE_COD { get; set; }
        public string VE_NOME { get; set; }
        public string PR_COD { get; set; }
        public string UN_COD { get; set; }
        public float VD_QTD_EMB { get; set; }
        public string PR_DESCRIÇÃO { get; set; }
        public float QtD_TOTAL { get; set; }
        public float ValoR_UNIT_MEDIO { get; set; }
        public float ValoR_TOTAL_VENDA { get; set; }
        public string GP_COD { get; set; }
        public string GP_DESCRIÇÃO { get; set; }
        public string SP_COD { get; set; }
        public string SP_DESCRIÇÃO { get; set; }
        
        public string ValoR_UNIT_MEDIO_Convertido
        {
            get
            {
                return ValoR_UNIT_MEDIO.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
        public string ValoR_TOTAL_VENDA_Convertido
        {
            get
            {
                return ValoR_TOTAL_VENDA.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
    }
}
