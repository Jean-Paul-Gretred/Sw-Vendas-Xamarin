namespace SwVendas.Models_Exibicao_Controle
{
    public class Cliente_Detalhes
    {
        // INFORMAÇÕES
        public string cl_cod        { get; set; }
        public string cl_raz_social { get; set; }
        public string cl_cgc        { get; set; }
        public string cl_dat_cad    { get; set; }

        // ENDEREÇO
        public string ec_logradouro { get; set; }
        public string uf_sigla      { get; set; }
        public string ci_nome       { get; set; }
        public string ba_nome       { get; set; }
        public string ec_cep        { get; set; }
        public string ec_numero     { get; set; }
        public string ec_complemento { get; set; }

        // CONTATO
        public string cc_nome       { get; set; }
        public string cc_tel        { get; set; }
        public string cc_email      { get; set; }
    }
}
