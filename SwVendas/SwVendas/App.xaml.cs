using System;
using Xamarin.Forms;
using System.IO;
using System.Globalization;
using System.Threading.Tasks;
using System.Collections.Generic;
using Xamarin.Essentials;
using SwVendas.Views;
using Android.Net.Wifi.Aware;
using System.Threading;
using SwVendas.Models_Exibicao_Controle;

namespace SwVendas
{
    public partial class App : Application
    {
        public static string AzureBackendUrl =
            DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5000" : "http://localhost:5000";
        public static bool UseMockDataStore = true;
        CreatingDB createDB = new CreatingDB();
        static DA_Database database;

        public static Models_Exibicao_Controle.Opcoes opc = new Models_Exibicao_Controle.Opcoes();
        public static List<Novidades> ListNovidades = new List<Novidades>();
        public static bool abrirPrincipal = true;
        public static List<T_VENDEDOR> t_vendedor = new List<T_VENDEDOR>();
        public static string sucata = "n";
        // INFORMAÇÕES DE COMPILAÇÃO -------------------------------------------------------------------
        // ---------------------------------------------------------------------------------------------
        public static string empresaCompilada = "";
        public static string EmpresaCompilada
        {
            get { return empresaCompilada; }
            set { empresaCompilada = value; }
        }

        // PARÂMETROS DE END POINTS _______________
        public static string pr_sai_tab_ext = ""; // recebe valor em InitializeComponent

        public static string Pr_sai_tab_ext
        {
            get { return pr_sai_tab_ext; }
            set { pr_sai_tab_ext = value; }
        }
        // ________________________________________

        public static string versao = "v6.0903";
        public static string Versao
        {
            get { return versao; }
            set { versao = value; }
        }

        public static string updateSequencia = "updt_060924";
        public static string UpdateSequencia
        {
            get { return updateSequencia; }
            set { updateSequencia = value; }
        }
        // ---------------------------------------------------------------------------------------------
        // ---------------------------------------------------------------------------------------------

        public static string nomeEmpresa = "";
        public static string NomeEmpresa
        {
            get { return nomeEmpresa; }
            set { nomeEmpresa = value; }
        }
        public static string img_Empresa = "logo.png";
        public static string Img_Empresa
        {
            get { return img_Empresa; }
            set { img_Empresa = value; }
        }

        public static string loginID = "";
        public static string LoginID
        {
            get { return loginID; }
            set { loginID = value; }
        }

        public static String nome_Empresa = "";
        public static String Nome_Empresa
        {
            get { return nome_Empresa; }
            set { nome_Empresa = value; }
        }

        // (FCG) - FUNÇÕES COMPLEMENTARES GLOBAIS
        public async static Task<string> cultInfo(Decimal? vlr)
        {

            try
            {
                CultureInfo pt = new CultureInfo("pt-BR");
                return string.Format(pt, "{0:C2}", vlr);
            }
            catch { return null; }
        }



        public App()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            InitializeComponent();

            //Services.SGE.CreateJSON();

            createDB.Database();
            try
            {
                DateTime data_ultima_att_fotos = new DateTime(2000, 1, 1);
                Database.Insert_Opcoes_Padrao(modo_server, nome_Empresa, pr_sai_tab_ext, data_ultima_att_fotos, "semloja", "n", "n");
            }
            catch (Exception)
            {

            }
            opc = database.Get_OPCOES_Especifica(1);
            Checa_Nome_Empresa();

            if (opc != null)
            {
                opc.nome_empresa = Nome_Empresa;

                if (opc.ip_ativo != null)
                {
                    if (opc.ip_ativo.Equals("Y"))
                    {
                        modo_server = opc.ip;
                        porta = Porta();
                        Checa_Nome_Empresa();
                        opc.nome_empresa = Nome_Empresa;

                    }
                }
            }
            Database.Update_Opcoes(opc);
            pr_sai_tab_ext = "S";
            Novidades vazio = new Novidades("");  // Objeto com a string vazia
            Novidades quinzeDias = new Novidades("15 dias");  // Objeto com a string "15 dias"
            Novidades trintaDias = new Novidades("30 dias");  // Objeto com a string "30 dias"                       
            ListNovidades = new List<Novidades> { quinzeDias, trintaDias, vazio };

            App.Current.MainPage = new AppShell();


            //    // PARA FAZER UM APDATE BASTA ACRESCENTAR DENTRO DA FUNÇÃO
            //    // OS PROCESSOS DESEJADOS E PASSAR O PARÂMETRO +1 PARA
            //    // ELE SEJA EXECUTADO UMA ÚNICA VEZ
            //    await Update_DB("updt_090421");
            //});






        }


        public static void Checa_Nome_Empresa()
        {
            if (modo_server == "ddnsgrcpm.ddns.net" || modo_server == "pm2022connv2.ddns.net") { nome_Empresa = "Ponto Mágico"; }
            else if (modo_server == "bbcdistx19sw.ddns.net") { nome_Empresa = "BBC Distribuidora"; }
            else if (modo_server == "swsoftware.ddns.net" || modo_server == "192.168.3.2") { nome_Empresa = "SW"; }
            else if (modo_server == "186.235.193.201" || modo_server == "192.168.15.110") { nome_Empresa = "JPK"; }
            else if (modo_server == "focoswappforce24221.ddns.net") { nome_Empresa = "Corradi Foco"; }
            else if (modo_server == "Montmor.ddns.net" || modo_server == "192.168.0.31") { nome_Empresa = "Montmor"; }
            else if (modo_server == "flashx23x1.ddns.net" || modo_server == "192.168.0.3") { nome_Empresa = "Flash"; }
            else if (modo_server == "somax241.ddns.net" || modo_server == "192.168.100.60") { nome_Empresa = "Soma"; }
            else if (modo_server == "179.184.216.66" || modo_server == "192.168.15.9") { nome_Empresa = "MarioAtacado"; }
            else if (modo_server == "impactox23x2.ddns.net" || modo_server == "192.168.0.8") { nome_Empresa = "Impacto"; }

        }

        public static void checa_Imagem_Empresa(Opcoes opc)
        {
            if (opc.nome_empresa == "JPK")
            {


                App.Img_Empresa = "JPK.png";
            }
            else if (opc.nome_empresa == "SW")
            {
                App.Img_Empresa = "LogoNova.jpg";
            }
            else if (opc.nome_empresa == "Soma")
            {
                App.Img_Empresa = "Soma15.png";
            }
            else if (opc.nome_empresa == "Flash")
            {
                App.Img_Empresa = "LogoFlash.jpg";
            }
            else if (opc.nome_empresa == "Montmor")
            {
                App.Img_Empresa = "logoMontmor.jpeg";
            }
            else if (opc.nome_empresa == "Impacto")
            {
                App.Img_Empresa = "LogoImpacto.png";
            }
            else if (opc.nome_empresa == "MarioAtacado")
            {
                App.Img_Empresa = "LogoMarioAtacado.jpg";
            }
            else
            {
                App.Img_Empresa = "sem_foto.png";
            }

        }

        protected override void OnStart()
        {
            // Handle when your app starts
        }

        protected override void OnSleep()
        {
            // Handle when your app sleeps
        }

        protected override void OnResume()
        {
            // Handle when your app resumes
        }

        public static DA_Database Database
        {
            get
            {
                if (database == null)
                {
                    database = new DA_Database(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "BSIG2_LITE.db3"));
                }
                return database;
            }
        }

        public static async Task<bool> Update_DB(string param)
        {
            try
            {




                if (opc.update_controle != param || opc.update_controle == null)
                {
                    opc.update_controle = param;
                    database.Update_Opcoes(opc);




                    



                }
            }
            catch (Exception)
            {

            }

            return true;
        }

        public int ResumeAtTodoId { get; set; }
        // *******************************************************************
        // STRING DE MENSAGEM OCULTA

        public static string mdgOculta = "";
        public static string MdgOculta
        {
            get { return mdgOculta; }
            set { mdgOculta = value; }
        }

        // PONTE RETORNANDO TABELA DE CLIENTE DE UMA PAGE PARA OUTRA
        // NECESSARIO VERIFICAR (CONCENTRAÇÃO INTERROMPIDA)
        public static T_CLIENTE cli = new T_CLIENTE();
        public static T_CLIENTE Cli
        {
            get { return cli; }
            set { cli = value; }
        }

        public static string codCli = "";
        public static string CodCli
        {
            get { return codCli; }
            set { codCli = value; }
        }

        public static string fpCod = "";
        public static string FpCod
        {
            get { return fpCod; }
            set { fpCod = value; }
        }

        public static string cpCod = "";
        public static string CpCod
        {
            get { return cpCod; }
            set { cpCod = value; }
        }
        public static string v_FormaPagamento = "";
        public static string V_FormaPagamento
        {
            get { return v_FormaPagamento; }
            set { v_FormaPagamento = value; }
        }

        public static string v_CondicaoPagamento = "";
        public static string V_CondicaoPagamento
        {
            get { return v_CondicaoPagamento; }
            set { v_CondicaoPagamento = value; }
        }

        // *******************************************************************
        // PONTE DE INFORMAÇÕES DO PEDIDO CORRENTE

        public static T_PEDIDO_VENDA_VENDEDOR pvv = new T_PEDIDO_VENDA_VENDEDOR();
        public static T_PEDIDO_VENDA_VENDEDOR Pvv
        { // USADO PARA SABER SE O PEDIDO ESTÁ EM MODO DE EDIÇÃO OU SE PODE SER DELETADO
            get { return pvv; }
            set { pvv = value; }
        }

        public static T_PEDIDO_VENDA_VENDEDOR pedido = new T_PEDIDO_VENDA_VENDEDOR();
        public static T_PEDIDO_VENDA_VENDEDOR Pedido
        { // USADO CRIAÇÃO DP PEDIDO
            get { return pedido; }
            set { pedido = value; }
        }

        // *******************************************************************
        // CONTROLE EDITAR PEDIDO
        public static bool ediatrPedido = false;
        public static bool EditarPedido
        {
            get { return ediatrPedido; }
            set { ediatrPedido = value; }
        }

        public static bool avisoEdicao = false;
        public static bool AvisoEdicao
        {
            get { return avisoEdicao; }
            set { avisoEdicao = value; }
        }

        public static string cod_Pedido = "";
        public static string Cod_Pedido
        {
            get { return cod_Pedido; }
            set { cod_Pedido = value; }
        }
        // *******************************************************************
        // ADICIONAL DO PEDIDO
        public static string observacao = "";
        public static string Observacao
        {
            get { return observacao; }
            set { observacao = value; }
        }
        // *******************************************************************


        // PONTE DE ACESSO PARA CONTROLES
        public static ThreadControl tControl = new ThreadControl();

        public static ThreadControl ThreadCtrl
        {
            get { return tControl; }
            set { tControl = value; }
        }

        // *******************************************************************
        // WEB API ***********************************************************
        // *******************************************************************

        public static int statusCode = 0;
        public static int StatusCode
        {
            get { return statusCode; }
            set { statusCode = value; }
        }
        // *******************************************************************
        // CONTROLE DE TRANSPORTE POR TEMPO E EXECUÇÃO AUTOMATICA CONTROLADA POR THREAD

        public static DateTime ctrlTempo = DateTime.Now;
        public static DateTime CtrlTempo
        {
            get { return ctrlTempo; }
            set { ctrlTempo = value; }
        }

        public static bool threadMae_HomePage = false;
        public static bool ThreadMae_HomePage
        {
            get { return threadMae_HomePage; }
            set { threadMae_HomePage = value; }
        }

        public static List<T_CLIENTE> clientes_do_server = new List<T_CLIENTE>();
        public static List<T_CLIENTE> Clientes_do_server
        {
            get { return clientes_do_server; }
            set { clientes_do_server = value; }
        }

        // WEB API URIs

        // ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        // SW ***********************
        //public static string modo_server = "192.168.3.2"; // ALTERNAR PARA MODO IP
        //public static string modo_server = "swsoftwarex23x1.ddns.net"; // ALTERNAR PARA MODO DDNS
        //public static string modo_server = "2804:6e7c:80bc:4700:1a0a:7f42:60c3:2f4e"; // ALTERNAR PARA MODO DDNS


        // JPK **********************
        //public static string modo_server = "192.168.15.110"; // ALTERNAR PARA MODO IP
        //public static string modo_server = "jpkdistx25.ddns.net"; // ALTERNAR PARA MODO DDNS

        // SOMA *************************************
        //public static string modo_server = "somax241.ddns.net"; // ALTERNAR PA
        // soma **********************
        //public static string modo_server = "192.168.100.60"; // ALTERNAR PARA MODO IP


        // IMPACTO **********************
        //public static string modo_server = "192.168.0.8"; // ALTERNAR PARA MODO IP
        //public static string modo_server = "impactox23x2.ddns.net"; // ALTERNAR PARA MODO DDNS

        // FLASH **********************
        //public static string modo_server = "192.168.0.3"; // ALTERNAR PARA MODO IP
        //public static string modo_server = "flashx23x1.ddns.net"; // ALTERNAR PARA MODO DDNS


        // Montmor ******************
        public static string modo_server = "192.168.15.110"; // ALTERNAR PARA MODO IP
        //public static string modo_server = "Montmor.ddns.net"; // ALTERNAR PARA MODO DDNS


        public static string Modo_server
        {
            get { return modo_server; }
            set { modo_server = value; }
        }

        // PORTAS ATUAIS 8081, 34567
        public static string porta = Porta();

        static string Porta()
        {
            if (modo_server == "192.168.15.110" || modo_server == "JPK")
            {
                return "8081";
            }
            else if (modo_server == "swsoftware.ddns.net" || modo_server == "192.168.3.2")
            {
                return "8085";
            }
            else if (modo_server == "Montmor.ddns.net" || modo_server == "192.168.0.31")
            {

                return "8083";

            }
            else if (modo_server == "somax241.ddns.net" || modo_server == "192.168.100.60")
            {

                return "8081";


            }
            else if ( modo_server == "192.168.15.9"|| modo_server == "marioatacado")
            {

                return "8082";


            }
            else if (modo_server == "impactox23x2.ddns.net" || modo_server == "192.168.0.8")
            {

                return "8083";

            }
            else if (modo_server == "flashx23x1.ddns.net" || modo_server == "192.168.0.3")
            {

                return "8083";

            }
            else
            {
                return "8081";
            }
        }

        // ENTRADA
        public static string uri_Servidor { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/Servidor"; } }
        public static string uri_SequenciaAutomatica { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/SeqAuto/T_PEDIDO_VENDA.2"; } }
        public static string uri_ParametroSistema { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/ParametroSistema/"; } }
        public static string uri_Produtos_Por_Data { get { return "http://" + modo_server + ":" + Porta() + "/api/Produto/SaiTabExt/DatAlter/"; } }
        public static string uri_TodosProdutos_Por_Data = "http://" + modo_server + ":" + Porta() + "/api/Produto/SaiTabExt/";
        public static string uri_Att_PR_SAI_TAB_EXT { get { return "http://" + modo_server + ":" + Porta() + "/api/Produto/Status/SaiTabExt/DatAlter/"; } }
        public static string uri_Clientes_Por_Vendedor { get { return "http://" + modo_server + ":" + Porta() + "/api/Cliente/Vendedor/DatAlter/"; } }
        public static string uri_Clientes_Todos { get { return "http://" + modo_server + ":" + Porta() + "/api/Cliente"; } }
        public static string uri_Clientes_Contato { get { return "http://" + modo_server + ":" + Porta() + "/api/ContatoCliente/Vendedor/DatAlter/"; } }
        public static string uri_Clientes_Endereco { get { return "http://" + modo_server + ":" + Porta() + "/api/EndCliente/Vendedor/DatAlter/"; } }

        public static string uri_ConsultaPedidosNoServicor { get { return "http://" + modo_server + ":" + Porta() + "/api/PedidoVenda/Vendedor/Periodo/"; } }
        public static string uri_Vendedores { get { return "http://" + modo_server + ":" + Porta() + "/api/Vendedor"; } }
        public static string uri_Vendedores_PS { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/VendedorPS/DatAlter/"; } }
        public static string uri_Extrato_Sucata { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/ConsultaExtratoSucataCliente/"; } }
        public static string uri_Saldo_Sucata { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/SaldoSucataCliente_Vendedor/"; } }
        public static string uri_saldo_financeiro { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/SaldoVencidoCliente_Vendedor/"; } }
        public static string uri_financeiro_atrasado { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/ConsultaFinanceiroAtrasadoClienteFV/"; } }
        public static string uri_produto_vendido_fornecedor { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/ProdutoVendidoFornecedorFV/"; } }

        public static string uri_Vendedores_PS2 { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/VendedorPS"; } }
        public static string uri_CondicaoPagamento { get { return "http://" + modo_server + ":" + Porta() + "/api/CondicaoPagamento/DatAlter/"; } }
        public static string uri_FormaPagamento { get { return "http://" + modo_server + ":" + Porta() + "/api/FormaPagamento/DatAlter/"; } }
        public static string uri_Estoque { get { return "http://" + modo_server + ":" + Porta() + "/api/Produto/Estoque/"; } }
        public static string uri_Estoque_Completo { get { return "http://" + modo_server + ":" + Porta() + "/api/Produto/Estoque"; } }
        public static string uri_Grupo_Produto { get { return "http://" + modo_server + ":" + Porta() + "/api/GrupoProduto/DatAlter/"; } }
        public static string uri_Ultimos_pedidos { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/ProdutoVendidoCliente/"; } }
        public static string uri_promocao { get { return "http://" + modo_server + ":" + Porta() + "/api/Promocao"; } }
        public static string uri_promocao_dtalter { get { return "http://" + modo_server + ":" + Porta() + "/api/Promocao/DatAlter/"; } }
        public static string uri_item_promocao { get { return "http://" + modo_server + ":" + Porta() + "/api/ItemPromocao"; } }
        public static string uri_item_promocao_dtalter { get { return "http://" + modo_server + ":" + Porta() + "/api/ItemPromocao/DatAlter/"; } }
        // IMAGENS
        public static string uri_imagem_produto { get { return "http://" + modo_server + ":" + Porta() + "/api/FotoProduto/CodBar/"; } }
        public static string uri_fotos_atualizadas { get { return "http://" + modo_server + ":" + Porta() + "/api/FotoProduto/DatAlter/Pagina/"; } }
        public static string uri_Numero_fotos_atualizadas { get { return "http://" + modo_server + ":" + Porta() + "/api/FotoProduto/QtdFoto/DatAlter/"; } }



        // SEQUENCIA AUTOMATICA DO CLIENTE **************************************************************************************************************************
        public static string linkSqCli;
        public static string LinkSqCli { get { return linkSqCli; } set { linkSqCli = value; } }
        public static string uri_SequenciaAutomaticaCliente { get { return "http://" + modo_server + ":" + Porta() + "/api/Consulta/ObterCodCliente/" + LinkSqCli; } } // FALTANDO
        // **********************************************************************************************************************************************************

        // SAIDA
        public static string uri_Envio_PedidosVendas { get { return "http://" + modo_server + ":" + Porta() + "/api/PedidoVenda"; } }
        public static string uri_Envio_ItemPedidoVendas { get { return "http://" + modo_server + ":" + Porta() + "/api/ItemPedidoVenda/TodosItens"; } }
        public static string uri_Envio_SinalImpressao { get { return "http://" + modo_server + ":" + Porta() + "/api/PedidoVenda/UpdatePvStatusImprimir/"; } }
        public static string uri_envio_Relatorio_email { get { return "http://" + modo_server + ":" + Porta() + "/api/PedidoVenda/ExportarPV_EnviarEmailPDF/"; } }
        public static string uri_buscar_Relatorio { get { return "http://" + modo_server + ":" + Porta() + "/api/PedidoVenda/ExportarPV_BuscarPDF/"; } }
        
    }
}