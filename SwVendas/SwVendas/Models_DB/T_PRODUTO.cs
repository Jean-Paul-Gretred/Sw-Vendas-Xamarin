using SQLite;
using System;

namespace SwVendas
{
    public class T_PRODUTO
    {
        [PrimaryKey, AutoIncrement]
        public string PR_COD { get; set; }
        public string UN_COD { get; set; }
        public string PR_DESCRICAO { get; set; }
        public string PR_DAT_ALTER { get; set; }
        public Decimal? VD_VLR_UNIT { get; set; }
        public string VD_QTD_EST { get; set; }
        public Decimal? PR_DESC_MAX { get; set; }
        public Decimal? VLR_AVISTA_TAB1 { get; set; }
        public string PR_COD_FOR { get; set; }
        public string PR_MOD_FOR { get; set; }
        public string PM_DAT_INICIO { get; set; }
        public string PM_DAT_FIM { get; set; }
        public Decimal? IM_VLR_UNIT { get; set; }
        public string DATA_ESTOQUE { get; set; }
        public string VD_COD_BAR { get; set; }
        public string PR_SAI_TAB_EXT { get; set; }
        public string VD_ETIQUETA { get; set; }
        public string GP_COD { get; set; }
        public string EMB_MASTER { get; set; }
        public Decimal? VLR_UNIT_ULT_COMPRA { get; set; }
        public string vD_VENDIDO_EXT { get; set; }
        public string DAT_CAD { get; set; }
        public Decimal? IM_VLR_UNIT2 { get; set; }
        //public string PR_COD { get; set; } // API
        //public string PR_DESCRICAO { get; set; } // API
        //public string PR_COD_FOR { get; set; }
        //public string PR_MOD_FOR { get; set; }
        //public string PR_ICMS { get; set; }
        //public string PR_CST { get; set; }
        //public string PR_DESC_MAX { get; set; }
        //public string PR_SAI_TAB { get; set; }
        //
        //public string SP_COD { get; set; }
        //public string PR_CLAS_IMP { get; set; }
        //public string PR_PER_LUCRO { get; set; }
        //public string PR_PES_SUJESTAO { get; set; }
        //public string CO_COD_CST { get; set; }
        //public string CT_COD_CST { get; set; }
        //public string PR_CLAS_FISCAL { get; set; }
        //public string PR_CUSTO_APRAZO { get; set; }
        //public string PR_CUSTO_AVISTA { get; set; }
        //public string IC_COD_ICMS { get; set; }
        //public string CO_COD_COMPRADOR { get; set; }
        //public string PR_DAT_VALIDADE { get; set; }
        //public string PR_IPI { get; set; }
        //public string PR_SAI_TAB_EXT { get; set; }
        //public string PR_PERC_APRAZO { get; set; }
        //public string PR_DAT_ALTER { get; set; } // API
        //public string NM_COD { get; set; }
        //public string PR_DAT_CAD { get; set; }
        //public string PR_COD_MESTRE { get; set; }
        //public string PR_SUB_TRIB_NAC { get; set; }
        //public string PR_PERC_MVA { get; set; }
        //public string PR_PERC_RBC { get; set; }
        //public string PR_QTD_DIAS_VALIDADE { get; set; }
        //public string PR_DAT_FABRICACAO { get; set; }
        //public string CT_COD_CSONS { get; set; }
        //public string TP_COD { get; set; }
        //public string CT_COD_CST_ENTRADA { get; set; }
        //public string PR_PERC_RBC_SAIDA { get; set; }
        //public string PR_OBS { get; set; }
        //public string TB_COD_IPEAD { get; set; }
        //public string CE_COD { get; set; }
        //public string EN_COD_PICK { get; set; }
        //public string PR_CAPACIDADE_PIC_UV { get; set; }
        //public string PR_LASTRO { get; set; }
        //public string PR_CAMADA { get; set; }
        //public string PR_RES_NIVEL_MIN { get; set; }
        //public string PR_RES_NIVEL_MAX { get; set; }
        //public string PR_ICMS_FCP { get; set; }
    }
}



