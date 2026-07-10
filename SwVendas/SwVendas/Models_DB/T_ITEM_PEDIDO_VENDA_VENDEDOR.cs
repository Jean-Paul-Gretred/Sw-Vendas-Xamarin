using System;
namespace SwVendas
{
    public class T_ITEM_PEDIDO_VENDA_VENDEDOR
    {
        public string VE_COD { get; set; }
        public string TV_COD { get; set; }
        public string PV_COD { get; set; }
        public int IP_ITEM { get; set; }
        public string PR_COD { get; set; }
        public string UN_COD { get; set; }
        public Decimal IP_QTD_PEDIDA { get; set; }
        public Decimal? IP_QTD_ATENDIDA { get; set; }
        public Decimal? IP_VLR_UNIT { get; set; }
        public Decimal? IP_PERC_DESC { get; set; }
        public Decimal? IP_VLR_DESC { get; set; }
        public Decimal? IP_QTD_CONFERIDA { get; set; }
        public string PR_COD_KIT { get; set; }
        public Decimal? IP_VLR_UNIT_INFO { get; set; }
        
    }
}
