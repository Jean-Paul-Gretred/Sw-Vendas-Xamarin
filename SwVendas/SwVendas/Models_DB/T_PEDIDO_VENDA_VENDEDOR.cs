using System;
using System.Runtime.CompilerServices;

namespace SwVendas
{
    public class T_PEDIDO_VENDA_VENDEDOR
    {
        public int      rowid { get; set; }
        public string   VE_COD { get; set; }
        public string   TV_COD { get; set; }
        public string   PV_COD { get; set; }
        public string   PV_DATA { get; set; }
        public string   CL_COD { get; set; }
        public string   CP_COD { get; set; }
        public decimal  PV_PERC_DESC { get; set; }
        public decimal  PV_VLR_DESC { get; set; }
        public string   FP_COD { get; set; }
        public String   CC_NUM { get; set; }
        public String   PV_OBS { get; set; }
        public String   PV_STATUS { get; set; }
        public String   VE_COD_CONF { get; set; }
        public int      PV_QTD_VOLUME { get; set; }
        public String   PV_DESC_VOLUME { get; set; }
        public String   PV_COD_SERVIDOR { get; set; }
        public String   PV_NOM_CLIENTE { get; set; }
        public string   PV_FRETE_POR_CONTA { get; set; }
        public decimal  PV_VLR_FRETE { get; set; }
        public string   NA_COD { get; set; }
        public string   PV_PROCESSO { get; set; }
        public string V_CondicaoPagamento
        {
            get
            {
                try
                {
                    T_CONDICAO_PAGAMENTO cp = App.Database.Get_CondicaoPagamento_EspecificaNoAsync(CP_COD);
                    return cp.CP_COD + " - " + cp.CP_DESCRICAO;
                }catch (Exception ex)
                {
                    return "";
                }
            }
        }
        public string V_FormaPagamento
        {
            get
            {
                try
                {
                    T_FORMA_PAGAMENTO fp = App.Database.Get_FormaPagamento_EspecificaNoAsync(FP_COD);
                    return fp.FP_COD + " - " + fp.FP_DESCRICAO;
                }
                catch (Exception ex)
                {
                    return "";
                }
            }
        }
    }
}