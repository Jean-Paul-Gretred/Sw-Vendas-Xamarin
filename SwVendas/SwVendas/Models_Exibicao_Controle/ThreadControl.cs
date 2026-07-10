namespace SwVendas
{
    public class ThreadControl
    {
        // VARIÁVEIS PARA ESTRUTURAS DE CONTROLE
        /*
            Função variavel "saida":
            Definir tempo de vida das threads de espera.
            Threads de espera são threads de monitoramento que aguardam o usuário terminar determinadas funções,
            ou também para evitar o travamento de uma página durante algum processo.

            LOCAL:  HomePage
            MÉTODO: AtualizarPagina()
        */
        public bool cl { get; set; }
        public bool cp { get; set; }
        public bool fp { get; set; }
        public bool saida { get; set; }
        public bool atualiza { get; set; }
    }
}
