namespace SwVendas
{
    public class T_FORMA_PAGAMENTO
    {
        public string FP_COD { get; set; }
        public string FP_DESCRICAO { get; set; }
        public string FP_VENDIDO { get; set; }
        public string FP_GARANTIDO { get; set; }
        public string FP_DAT_ALTER { get; set; }
        public string V_FormaPagamento
        {
            get
            {
                return FP_COD + " - " + FP_DESCRICAO;
            }
        }
    }
}
