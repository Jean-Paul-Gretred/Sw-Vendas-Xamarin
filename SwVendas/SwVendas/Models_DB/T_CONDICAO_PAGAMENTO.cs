using System;

namespace SwVendas
{
    public class T_CONDICAO_PAGAMENTO
    {
        public string CP_COD { get; set; }
        public string CP_DESCRICAO { get; set; }
        public string CP_PAGA_ADICIONAL1 { get; set; }
        public string CP_VENDIDO { get; set; }
        public string CP_PERC_APRAZO { get; set; }
        public string CP_PERC_AF { get; set; }
        public Double? CP_DESC_MAX { get; set; }
        public string CP_VLR_MINIMO { get; set; }
        public string CP_CLAS { get; set; }
        public string CP_VENDIDO_OFFLINE { get; set; }
        public string CP_VENDIDO_PDV { get; set; }
        public string CP_DAT_ALTER { get; set; }
        public string V_CondicaoPagamento
        {
            get
            {
                return CP_COD + " - " + CP_DESCRICAO; 
            }
        }
    }
}
