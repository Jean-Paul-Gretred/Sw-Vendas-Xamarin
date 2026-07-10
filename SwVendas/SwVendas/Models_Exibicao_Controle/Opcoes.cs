using SQLite;
using System;

namespace SwVendas.Models_Exibicao_Controle
{
    public class Opcoes
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }
        public int transporte_tempo { get; set; }
        public string transporte_ativo { get; set; }
        public string data_transporte { get; set; }
        public string ddns { get; set; }
        public string ip { get; set; }
        public string ip_ativo { get; set; }
        public string nome_empresa { get; set; }
        public string log_data { get; set; }
        public string update_controle { get; set; }
        public string data_util { get; set; }
        public int download_foto_controle { get; set; }
        public string pr_sai_tab { get; set; }
        public string data_ultima_att_fotos { get; set; }
        public string loja_controle { get; set; }
        public string estq_zerado { get; set; }
        public string sucata { get; set; }
    }
}
