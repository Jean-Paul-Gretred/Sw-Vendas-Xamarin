using System;

namespace SwVendas
{
    public class T_PEDIDO_VENDA
    {
        public string TV_COD { get; set; }
        public string PV_COD { get; set; }
        public string PV_DATA { get; set; }
        public string CL_COD { get; set; }
        public string VE_COD { get; set; }
        public string CP_COD { get; set; }
        public Decimal? PV_PERC_DESC { get; set; }
        public Decimal? PV_VLR_DESC { get; set; }
        public string FP_COD { get; set; }
        public string CC_NUM { get; set; }
        public string PV_OBS { get; set; }
        public string PV_STATUS { get; set; }
        public string VE_COD_CONF { get; set; }
        public int? PV_QTD_VOLUME { get; set; }
        public string PV_DESC_VOLUME { get; set; }
        public string PV_NOM_CLIENTE { get; set; }
        public string PV_FRETE_POR_CONTA { get; set; }
        public Decimal? PV_VLR_FRETE { get; set; }
        public string VE_COD_AUX { get; set; }
        public string PV_DAT_ENVIO { get; set; }
        public string NA_COD { get; set; }
        public string IT_COD { get; set; }
        public string PV_COD_RASTREIO { get; set; }
    }
}
