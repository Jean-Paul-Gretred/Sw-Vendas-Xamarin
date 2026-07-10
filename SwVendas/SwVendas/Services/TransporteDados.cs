using SwVendas.Models_Exibicao_Controle;
using SwVendas.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;
using static Android.Provider.ContactsContract.CommonDataKinds;

namespace SwVendas
{
    public class TransporteDados
    {
        static List<Models_API.T_PRODUTO_API> transporte_produtos;
        static List<T_VENDEDOR_PS> transporte_parametros;
        static List<T_CLIENTE> transporte_clientes;
        static T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

        static List<Models_API.T_CONDICAO_PAGAMENTO> transporte_CondicaoPagamento;
        static List<Models_API.T_FORMA_PAGAMENTO> transporte_FormaPagamento;
        static List<T_CONDICAO_PAGAMENTO> cp = new List<T_CONDICAO_PAGAMENTO>();
        static List<T_FORMA_PAGAMENTO> fp = new List<T_FORMA_PAGAMENTO>();
        
        static List<T_CONTATO_CLIENTE> transporte_Contato_Cliente = new List<T_CONTATO_CLIENTE>();
        static List<T_END_CLIENTE> transporte_Endereco_Cliente = new List<T_END_CLIENTE>();
        static List<T_GRUPO> transporte_Grupo_Produto = new List<T_GRUPO>();
        static List<T_PROMOCAO> transporte_Promocao = new List<T_PROMOCAO>();
        static List<T_ITEM_PROMOCAO> transporte_Item_Promocao = new List<T_ITEM_PROMOCAO>();
        static List<Models_API.PR_SAI_TAB_EXT> transporte_PR_SAI_TAB_EXT = new List<Models_API.PR_SAI_TAB_EXT>();
        static string data = "";

        // VARIÁVEIS CONTROLADORAS ***************************************************************************************
        public static bool autoTranporte = true;
        public static bool AutoTranporte
        {
            get { return autoTranporte; }
            set { autoTranporte = value; }
        }

        /// <summary>
        /// 0 == NEUTRO
        /// 1 == TRANSPORTE EXTRA (CONDIÇÃO E FORMA PAGAMENTO, PARÂMETROS, ETC...)
        /// 2 == TRANSPORTE CLIENTES
        /// 3 == TRANSPORTE PRODUTOS
        /// </summary>
        public static int ordenacao = -1;
        public static int Ordenacao
        {
            get { return ordenacao; }
            set { ordenacao = value; }
        }

        public static string rotulo = "";
        public static string Rotulo
        {
            get { return rotulo; }
            set { rotulo = value; }
        }

        public static string rotulo_Auto = "";
        public static string Rotulo_Auto
        {
            get { return rotulo_Auto; }
            set { rotulo_Auto = value; }
        }

        public static string status = "";
        public static string Status
        {
            get { return status; }
            set { status = value; }
        }

        public static string percent = "0";
        public static string Percent
        {
            get { return percent; }
            set { percent = value; }
        }

        public static string percent_Auto = "";
        public static string Percent_Auto
        {
            get { return percent_Auto; }
            set { percent_Auto = value; }
        }

        public static string barra = " ";
        public static string Barra
        {
            get { return barra; }
            set { barra = value; }
        }

        public static bool threadCrtlTrsprt_ControleInterface = true;
        public static bool ThreadCrtlTrsprt_ControleInterface
        {
            get { return threadCrtlTrsprt_ControleInterface; }
            set { threadCrtlTrsprt_ControleInterface = value; }
        }

        // INDICA SE O TRANSPORTE ESTÁ EM ANDAMENTO
        public static bool threadCrtlTrsprt_Iniciado = false;
        public static bool ThreadCrtlTrsprt_Iniciado
        {
            get { return threadCrtlTrsprt_Iniciado; }
            set { threadCrtlTrsprt_Iniciado = value; }
        }

        public static bool sleepToInsert = false;
        public static bool SleepToInsert
        {
            get { return sleepToInsert; }
            set { sleepToInsert = value; }
        }

        public static bool labelExtra = false;
        public static bool LabelExtra
        {
            get { return labelExtra; }
            set { labelExtra = value; }
        }

        //// *************************************************************************************************************

        public static void RersetVarivaveis()
        {
            Barra = " ";
            Status = "";
            Percent = "0";
            Rotulo_Auto = Percent_Auto = Rotulo = "";
        }

        // PEGAR ULTIMA DATA DO SERVIDOR?
        public static async void AtualizarChecagem()
        {
            ThreadCrtlTrsprt_ControleInterface = true; // START THREAD HOMEPAGE
            ThreadCrtlTrsprt_Iniciado = true;
            labelExtra = true;
            RersetVarivaveis();

            Ordenacao = -1;
            // PARA PRODUTOS
            tat.data = "2000/01/01 00:00:00";
            tat.data_check = "2000/01/01 00:00:00";

            // PARA T_PRODUTO ********************************************************************************************
            tat.tabela = "T_PRODUTO";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);

            // +++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            // PARA AS DEMAIS TABELAS
            tat.data = "2000/01/01 00:00:00";
            tat.data_check = "2000/01/01 00:00:00";
            // PARA T_CLIENTE ********************************************************************************************
            tat.tabela = "T_CLIENTE";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);
            // PARA T_GRUPO ********************************************************************************************
            tat.tabela = "T_GRUPO";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);
            // PARA T_VENDEDOR_PS ****************************************************************************************
            tat.tabela = "T_VENDEDOR_PS";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);
            // PARA T_PROMOCAO ****************************************************************************************
            tat.data = "2000/01/01 00:00:00";
            tat.data_check = "2000/01/01 00:00:00";
            tat.tabela = "T_PROMOCAO";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);
            // PARA T_ITEM_PROMOCAO ****************************************************************************************
            tat.data = "2000/01/01 00:00:00";
            tat.data_check = "2000/01/01 00:00:00";
            tat.tabela = "T_ITEM_PROMOCAO";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);
            // PARA T_CLIENTE ********************************************************************************************
            tat.tabela = "T_FORMA_PAGAMENTO";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);

            // PARA T_VENDEDOR_PS ****************************************************************************************
            tat.tabela = "T_CONDICAO_PAGAMENTO";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);

            // PARA T_END_CLIENTE ****************************************************************************************
            tat.tabela = "T_END_CLIENTE";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);
            tat.data = "2000/01/01 00:00:00";
            tat.data_check = "2000/01/01 00:00:00";
            // PARA T_CONTATO_CLIENTE ************************************************************************************
            tat.tabela = "T_CONTATO_CLIENTE";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);
            // PARA T_PR_SAI_TAB_EXT ************************************************************************************
            tat.tabela = "T_PR_SAI_TAB_EXT";
            // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
            await App.Database.Insert_Atualizacao_Tabelas(tat);

            // ATUALIZANDO ULTIMA CHECAGEM
            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_FORMA_PAGAMENTO");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_FORMA_PAGAMENTO";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_CONDICAO_PAGAMENTO");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_CONDICAO_PAGAMENTO";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_VENDEDOR_PS");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_VENDEDOR_PS";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_CLIENTE");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_CLIENTE";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PROMOCAO");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_PROMOCAO";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_ITEM_PROMOCAO");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_ITEM_PROMOCAO";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_PRODUTO";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_END_CLIENTE");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_END_CLIENTE";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_GRUPO");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_GRUPO";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_CONTATO_CLIENTE");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_CONTATO_CLIENTE";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PR_SAI_TAB_EXT");
            tat.data_check = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            tat.tabela = "T_PR_SAI_TAB_EXT";
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            Rotulo_Auto = Status = "Conectando...";

            BuscarFiltrar_PARAM();
        }

        static int totalProdutos = 0, totalClientes = 0, totalParametros = 0, totalCP = 0, totalFP = 0,totalPromo = 0, totalIPromo = 0 , totalContatosCli = 0, totalEnderecosCli = 0, totalGrupos =0;

        public static async void BuscarFiltrar_PARAM()
        {
            try
            {
                Rotulo_Auto = Status = "Conectando...";
                DateTime dtComparacao = new DateTime();
                // **************************************** BUSCA T_VENDEDOR_PS *******************************************************
                // ********************************************************************************************************************
                ordenacao = 1;
                //Rotulo_Auto = Rotulo = "Buscando Parêmetros...";
                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_VENDEDOR_PS");
                dtComparacao = Convert.ToDateTime(tat.data);

                data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss");


                transporte_parametros = await API_Vendedor_PS.GetVendedor_PS(App.uri_Vendedores_PS + data);

                // ********************************************* ORDENAÇÃO ************************************************************
                transporte_parametros = transporte_parametros.OrderBy(tr => tr.VP_DAT_ALTER).ToList();
                // ********************************************************************************************************************
                ordenacao = -1;
                totalParametros = transporte_parametros.Count();

                new Thread(TransportarDados_Parametros).Start();
            }
            catch (Exception)
            {
                
            }

            // LOGIN AUTOMÁTICO
            if (App.Database.GetLogin_Automatico() == true)
            {
                BuscarFiltrar_Dados();
            }
            else
            {
                ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false;
                Rotulo_Auto = "Aguardando transporte automático";
            }
        }

        public static async void BuscarFiltrar_Dados()
        {
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true; // START THREAD HOMEPAGE
            Rotulo_Auto = Status = "Conectando...";

            // ------------------------------------------------------------------------------------------------------------------------------------
            // BUSCANDO TABELA INDICADORA DE COM QUAL EMPRESA SE ESTÁ TABALHANDO ------------------------------------------------------------------

            //CheckEmpresa();

            // FIM DA CHECAGEM DA EMPRESA ---------------------------------------------------------------------------------------------------------
            // ------------------------------------------------------------------------------------------------------------------------------------

            Thread.Sleep(1000);
            DateTime dtComparacao = new DateTime();
            // FILTRO PARA FORMAS E CONDIÇÕES DE PAGAMENTO ------------
            // **************************************** BUSCA FORMAS DE PAGAMENTO *************************************************
            // ********************************************************************************************************************
            Thread.Sleep(1000);
            //ordenacao = 2;
            Rotulo_Auto = Rotulo = "Buscando Formas de Pagamento...";
            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_FORMA_PAGAMENTO");
            dtComparacao = Convert.ToDateTime(tat.data);

            data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

            try
            {
                transporte_FormaPagamento = await API_FormaPagamento.Get_FormasPagamento(App.uri_FormaPagamento + data);

               

                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_FormaPagamento.Count() + " formas pag. encontrados!";
                totalFP = transporte_FormaPagamento.Count();
            }
            catch (Exception)
            {
                MsgErro();
            }
            // FILTRO PARA PROMOCOES ------------
            // **************************************** BUSCA Promoçoes *************************************************
            // ********************************************************************************************************************
            Thread.Sleep(1000);
            //ordenacao = 2;
            Rotulo_Auto = Rotulo = "Buscando Promocoes...";
            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PROMOCAO");
            dtComparacao = Convert.ToDateTime(tat.data);

            data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

            try
            {
                transporte_Promocao = await API_Promocao.Get_Promocoes(App.uri_promocao_dtalter + data);



                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_Promocao.Count() + " promoçoes encontradas!";
                totalPromo = transporte_Promocao.Count();
            }
            catch (Exception)
            {
                MsgErro();
            }
            // ********************************************************************************************************************
            // ********************************************************************************************************************
            // FILTRO PARA Itens PROMOCOES ------------
            // **************************************** BUSCA  Itens Promoçoes *************************************************
            // ********************************************************************************************************************
            Thread.Sleep(1000);
            //ordenacao = 2;
            Rotulo_Auto = Rotulo = "Buscando itens Promocoes...";
            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_ITEM_PROMOCAO");
            dtComparacao = Convert.ToDateTime(tat.data);

            data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

            try
            {
                transporte_Item_Promocao = await API_Promocao.Get_Item_Promocoes(App.uri_item_promocao_dtalter + data);



                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_Item_Promocao.Count() + " itens promoçao encontrados!";
                totalIPromo = transporte_Item_Promocao.Count();
            }
            catch (Exception)
            {
                MsgErro();
            }
            // ********************************************************************************************************************
            // ********************************************************************************************************************
            // **************************************** BUSCA CONDIÇÕES DE PAGAMENTO **********************************************
            // ********************************************************************************************************************
            Thread.Sleep(1500);
            //ordenacao = 2;
            Rotulo_Auto = Rotulo = "Buscando Cond. de Pagamento...";
            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_CONDICAO_PAGAMENTO");
            dtComparacao = Convert.ToDateTime(tat.data);

            data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

            try
            {
                transporte_CondicaoPagamento = await API_CondicaoPagamento.Get_CondicoesPagamento(App.uri_CondicaoPagamento + data);

               

                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_CondicaoPagamento.Count() + " cond. pag. encontrados!";
                totalCP = transporte_CondicaoPagamento.Count();
            }
            catch (Exception)
            {
                //MsgErro();
            }
            // ........................................................................................................................
            // ........................................................................................................................
            // ........................................................................................................................

            labelExtra = false;
            // FILTRO CLIENTES E PRODUTOS
            try
            {
                // **************************************** BUSCA CLIENTES ************************************************************
                // ********************************************************************************************************************
                Thread.Sleep(1000);
                ordenacao = 2;
                Rotulo_Auto = Rotulo = "Buscando Clientes...";
                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_CLIENTE");
                dtComparacao = Convert.ToDateTime(tat.data);

                data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

                transporte_clientes = await API_Clientes.GetClientes(App.uri_Clientes_Por_Vendedor + App.LoginID + "/" + data);

                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_clientes.Count() + " clientes encontrados!";


              

                // ********************************************************************************************************************
                // ********************************************************************************************************************
                // **************************************** BUSCA GRUPOS ************************************************************
                // ********************************************************************************************************************
                Thread.Sleep(1000);
                ordenacao = 5;
                Rotulo_Auto = Rotulo = "Buscando Grupos de produtos...";
                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_GRUPO");
                dtComparacao = Convert.ToDateTime(tat.data);

                data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

                transporte_Grupo_Produto= await API_Grupo_Produto.Get_GrupoProdutos(App.uri_Grupo_Produto+data);

                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_Grupo_Produto.Count() + " grupos encontrados!";

                // ********************************************************************************************************************
                // ********************************************************************************************************************
                // **************************************** BUSCA PR_SAI_TAB_EXT ************************************************************
                // ********************************************************************************************************************
                Thread.Sleep(1000);
                
                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PR_SAI_TAB_EXT");
                dtComparacao = Convert.ToDateTime(tat.data);

                data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");
                //data = "2001-01-01 00:00:00";
                transporte_PR_SAI_TAB_EXT = await API_PR_SAI_TAB_EXT.Get_PR_SAI_TAB_EXT(App.uri_Att_PR_SAI_TAB_EXT + data);

                Thread.Sleep(1000);
                
                // ********************************************************************************************************************
                // ********************************************************************************************************************
                // **************************************** BUSCA PRODUTOS ************************************************************
                // ********************************************************************************************************************
                Thread.Sleep(1000);
                ordenacao = 3;
                Rotulo_Auto = Rotulo = "Buscando Produtos...";
                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
                dtComparacao = Convert.ToDateTime(tat.data);

                // PEGA A DATA DE INICIO
                data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

                //PUXAR DO LINK NOVO PARA PUXAR POR DATA DO WEB API->DESFAZER METODO ANTIGO
                try
                {
                    transporte_produtos = await API_Produto.GetProdutos(App.uri_Produtos_Por_Data + App.Pr_sai_tab_ext + "/" + data);
                }
                catch (Exception)
                {

                }

            Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_produtos.Count() + " produtos encontrados!";
                // ********************************************************************************************************************
                // ********************************************************************************************************************

                // **************************************** BUSCA CONTATO CLIENTE *****************************************************
                // ********************************************************************************************************************
                Thread.Sleep(1000);
                ordenacao = 4;
                Rotulo_Auto = Rotulo = "Buscando Contatos de clientes...";
                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_CONTATO_CLIENTE");
                dtComparacao = Convert.ToDateTime(tat.data);

                // PEGA A DATA DE INICIO
                data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

                try
                {
                    // WEB API
                    transporte_Contato_Cliente = await API_Clientes.GetClientes_Contato(App.uri_Clientes_Contato + App.LoginID + "/" + data);

                }
                catch (Exception)
                {
                    
                }
                
                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_Contato_Cliente.Count() + " contatos encontrados!";
                // ********************************************************************************************************************
                // ********************************************************************************************************************

                // **************************************** BUSCA ENDEREÇO CLIENTE ****************************************************
                // ********************************************************************************************************************
                Thread.Sleep(1000);
                ordenacao = 6;
                Rotulo_Auto = Rotulo = "Buscando Endereços dos clientes...";
                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_END_CLIENTE");
                dtComparacao = Convert.ToDateTime(tat.data);

                // PEGA A DATA DE INICIO
                data = dtComparacao.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

                try
                {
                    // WEB API
                    string uriEndCli = (App.uri_Clientes_Endereco + App.LoginID + "/" + data).ToString();
                    transporte_Endereco_Cliente = await API_Clientes.GetClientes_Endereco(uriEndCli);

                }
                catch (Exception)
                {

                }
                
                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = transporte_Endereco_Cliente.Count() + " endereços encontrados!";
                // ********************************************************************************************************************
                // ********************************************************************************************************************

                // ********************************************* ORDENAÇÃO ************************************************************
                transporte_clientes = transporte_clientes.OrderBy(tr => tr.CL_DAT_ALTER).ToList();
                transporte_produtos = transporte_produtos.OrderBy(tr => tr.PR_DAT_ALTER).ToList();
                transporte_CondicaoPagamento = transporte_CondicaoPagamento.OrderBy(cp => cp.CP_DAT_ALTER).ToList();
                transporte_FormaPagamento = transporte_FormaPagamento.OrderBy(fp => fp.FP_DAT_ALTER).ToList();
                transporte_Contato_Cliente = transporte_Contato_Cliente.OrderBy(cc => cc.CC_DAT_ALTER).ToList();
                transporte_Grupo_Produto = transporte_Grupo_Produto.OrderBy(gp => gp.GP_DAT_ALTER).ToList();
                transporte_Endereco_Cliente = transporte_Endereco_Cliente.OrderBy(ec => ec.EC_DAT_ALTER).ToList();
                transporte_Promocao = transporte_Promocao.OrderBy(pm => pm.PM_DAT_ALTER).ToList();
                transporte_Item_Promocao = transporte_Item_Promocao.OrderBy(im => im.IM_DAT_ALTER).ToList();
                Thread.Sleep(1000);
                Rotulo_Auto = Status = "Conexão Concluída!";
                // ********************************************************************************************************************
                ordenacao = -1;

                if (transporte_FormaPagamento.Count() > 0 && fp.Count() < transporte_FormaPagamento.Count())
                    new Thread(TransportarDados_FormasPagamento).Start();
                else if (transporte_CondicaoPagamento.Count() > 0 && cp.Count() + 1 <= transporte_CondicaoPagamento.Count())
                    new Thread(TransportarDados_CondicoesPagamento).Start();
                else if (transporte_clientes.Count() > 0)
                    new Thread(TransportarDados_Clientes).Start();
                else
                {
                    ordenacao = 1;
                    Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
                    Rotulo_Auto = Rotulo = "Não há novos Clientes!";
                    Percent = "100";
                    Percent_Auto = "100%";
                    if (transporte_produtos.Count() > 0)
                        new Thread(TransportarDados_Produtos).Start();
                    else if (transporte_Contato_Cliente.Count() != 0)
                        new Thread(TransportarDados_ContatosClientes).Start();
                    else if (transporte_Endereco_Cliente.Count() != 0)
                        new Thread(TransportarDados_EnderecosClientes).Start();
                    else if (transporte_Grupo_Produto.Count() >0)
                        new Thread(TransportarDados_GrupoProdutos).Start();
                    else
                    {
                        //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                        ordenacao = 0;
                        Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
                        Percent = "100";
                        Percent_Auto = "100%";
                        Status = "Transporte concluído.";

                        Rotulo_Auto = Rotulo = "Não há novas informações.";
                        Thread.Sleep(1500);
                        Rotulo_Auto = "Transporte concluído.";

                        Thread.Sleep(1000);
                        //TransportarImagens();

                        //ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // PARAR THREAD HOMEPAGE
                    }
                    //App.Database.Close();
                }

                totalClientes = transporte_clientes.Count();
                totalGrupos = transporte_Grupo_Produto.Count();
                totalProdutos = transporte_produtos.Count();
                totalContatosCli = transporte_Contato_Cliente.Count();
                totalEnderecosCli = transporte_Endereco_Cliente.Count();
            }
            catch (Exception)
            {
                //Device.BeginInvokeOnMainThread(() => { btnTransporte.IsEnabled = true; });
                MsgErro();
            }
        }

        public static void CheckEmpresa()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                if (!App.nomeEmpresa.Equals("Ponto Mágico")) // EVITA O PROCESSO REPETITIVO
                {
                    try
                    {
                        transporte_clientes = await API_Clientes.GetClientes(App.uri_Clientes_Por_Vendedor + "500" + "/" + "2019-07-01T16:37:00");

                        if (transporte_clientes[0].CL_COD.Equals("1") && transporte_clientes[0].CL_RAZ_SOCIAL.Equals("PONTO MAGICO COMERCIAL EIRELI - ME"))
                        {
                            App.nomeEmpresa = "Ponto Mágico";
                            App.opc.nome_empresa = App.nomeEmpresa;

                            App.Database.Update_Opcoes(App.opc);

                            // Obs: processo de deleção de condições de pagamento inadequadas está em SGE.
                        }
                        else
                        {
                            App.nomeEmpresa = "";
                        }

                        transporte_clientes = new List<T_CLIENTE>();
                    }
                    catch (Exception)
                    {
                        App.nomeEmpresa = "";
                    }
                }
            });
        }

        static async void TransportarDados_Parametros()
        {
            Ordenacao = 1;
            //ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true; // START THREAD HOMEPAGE
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_VENDEDOR_PS";
            T_VENDEDOR_PS prmt = new T_VENDEDOR_PS();

            Thread.Sleep(1000);

            DateTime dt = new DateTime();
            foreach (var itemPrmt in transporte_parametros)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);

                dt = Convert.ToDateTime(itemPrmt.VP_DAT_ALTER);
                itemPrmt.VP_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                dt = Convert.ToDateTime(itemPrmt.VP_DAT_ALTER);
                itemPrmt.VP_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                prmt = itemPrmt;
                await App.Database.Insert_Or_Update_Parametros_Async(prmt);

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);

                t++;
            }

           
        }

        // **********************************************************************************************************************************************
        // **********************************************************************************************************************************************

        static async void TransportarDados_FormasPagamento()
        {
            labelExtra = true;
            RersetVarivaveis();
            Ordenacao = 1;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true; // START THREAD HOMEPAGE
            int t = 0, percent = 0;
            decimal p = 0.00M;

            tat.tabela = "T_FORMA_PAGAMENTO";

            T_FORMA_PAGAMENTO fp = new T_FORMA_PAGAMENTO();

            Rotulo_Auto = Status = "Transporte em Andamento";
            Thread.Sleep(1000);
            Percent = "0";
            Percent_Auto = "";
            Rotulo_Auto = "Formas Pag.: ";
            Rotulo = t + " formas Pag. de " + totalFP;

            DateTime dt = new DateTime();
            foreach (var fpList in transporte_FormaPagamento)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);

                dt = Convert.ToDateTime(fpList.FP_DAT_ALTER);
                fpList.FP_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                fp.FP_COD = fpList.FP_COD;
                fp.FP_DESCRICAO = fpList.FP_DESCRIÇÃO;
                fp.FP_VENDIDO = fpList.FP_VENDIDO;
                fp.FP_GARANTIDO = fpList.FP_GARANTIDO;
                fp.FP_DAT_ALTER = fpList.FP_DAT_ALTER;

                await App.Database.Insert_Or_Update_FormaPagamento_Async(fp);

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);

                // CALCULO PORCENTAGEM -> LEMBRAR DE TRABALHAR EM VALORES TOTAIS MENORES QUE 100
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalFP / 100) + p;
                    if (t != 0)
                    {
                        if (totalFP <= 100) { percent += 100 / totalFP; Barra += "|"; }
                        else { percent++; Barra += "|"; }
                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " formas pag. de " + totalFP;
            }

            //tat.data = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff");
            //App.Database.Update_Atualizacao_Tabelas(tat);
            Rotulo = totalFP + " forma pag. adicionados!";

            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            labelExtra = false;

            if (totalFP != 0)
            {
                await AjusteData(totalFP, "T_FORMA_PAGAMENTO");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1500);
            // FORMAS DE PAGAMENTO
            if (transporte_CondicaoPagamento.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_CondicoesPagamento).Start();
            }
            // CLIENTES
            else if (transporte_clientes.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Clientes).Start();
            }
            // CONTATOS CLIENTES
            else if (transporte_Contato_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_ContatosClientes).Start();
            }
            // GRUPOS
            else if (transporte_Grupo_Produto.Count() > 0)
            {
                ordenacao = 5;
                Percent_Auto = "100%";
                new Thread(TransportarDados_GrupoProdutos).Start();
            }
            // ENDEREÇOS CLIENTES
            else if (transporte_Endereco_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_EnderecosClientes).Start();
            }
            // PROMOCAO
            else if (transporte_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Promocao).Start();
            }
            // ITEM PROMOCAO
            else if (transporte_Item_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Itens_Promocao).Start();
            }
            // PRODUTOS
            else if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                ordenacao = 0;
                Percent_Auto = "100%";
                Status = "Transporte concluído.";

                Rotulo_Auto = Rotulo = "Não há novas informações.";
                Thread.Sleep(1000);
                Rotulo_Auto = "Transporte concluído.";

                Thread.Sleep(1000);
               
            }

           
        }

        // **********************************************************************************************************************************************
        // **********************************************************************************************************************************************

        static async void TransportarDados_CondicoesPagamento()
        {
            labelExtra = true;
            RersetVarivaveis();
            Ordenacao = 1;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true; // START THREAD HOMEPAGE
            int t = 0, percent = 0;
            decimal p = 0.00M;

            tat.tabela = "T_CONDICAO_PAGAMENTO";

            T_CONDICAO_PAGAMENTO cp = new T_CONDICAO_PAGAMENTO();

            Rotulo_Auto = Status = "Transporte em Andamento";
            Thread.Sleep(1000);
            Percent = "0";
            Percent_Auto = "";
            Rotulo_Auto = "Condições Pag.: ";
            Rotulo = t + " condições Pag. de " + totalCP;

            DateTime dt = new DateTime();
            foreach (var cpList in transporte_CondicaoPagamento)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);

              

                dt = Convert.ToDateTime(cpList.CP_DAT_ALTER);
                cpList.CP_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                cp.CP_COD = cpList.CP_COD;
                cp.CP_DESCRICAO = cpList.CP_DESCRIÇÃO;
                cp.CP_PAGA_ADICIONAL1 = cpList.CP_PAGA_ADICIONAL1;
                cp.CP_VENDIDO = cpList.CP_VENDIDO;
                cp.CP_PERC_APRAZO = cpList.CP_PERC_APRAZO;
                cp.CP_PERC_AF = cpList.CP_PERC_AF;
                cp.CP_DESC_MAX = cpList.CP_DESC_MAX;
                cp.CP_VLR_MINIMO = cpList.CP_VLR_MINIMO;
                cp.CP_CLAS = cpList.CP_CLAS;
                cp.CP_VENDIDO_OFFLINE = cpList.CP_VENDIDO_OFFLINE;
                cp.CP_VENDIDO_PDV = cpList.CP_VENDIDO_PDV;
                cp.CP_DAT_ALTER = cpList.CP_DAT_ALTER;

                await App.Database.Insert_Or_Update_CondPagamento_Async(cp);

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);

                // CALCULO PORCENTAGEM -> LEMBRAR DE TRABALHAR EM VALORES TOTAIS MENORES QUE 100
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalCP / 100) + p;
                    if (t != 0)
                    {
                        if (totalCP <= 100) { percent += 100 / totalCP; Barra += "|"; }
                        else { percent++; Barra += "|"; }
                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " condiç. pag. de " + totalCP;
            }

            Rotulo = totalCP + " condiç. pag. adicionados!";

            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            labelExtra = false;

            if (totalCP != 0)
            {
                await AjusteData(totalCP, "T_CONDICAO_PAGAMENTO");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1000);
            // CLIENTES
            if (transporte_clientes.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Clientes).Start();
            }
            // CONTATOS CLIENTES
            else if (transporte_Contato_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_ContatosClientes).Start();
            }
            // GRUPOS PROD
            else if (transporte_Grupo_Produto.Count() > 0)
            {
                ordenacao = 5;
                Percent_Auto = "100%";
                new Thread(TransportarDados_GrupoProdutos).Start();
            }
            // ENDEREÇOS CLIENTES
            else if (transporte_Endereco_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_EnderecosClientes).Start();
            }
            // PROMOCAO
            else if (transporte_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Promocao).Start();
            }
            // ITEM PROMOCAO
            else if (transporte_Item_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Itens_Promocao).Start();
            }
            // PRODUTOS
            else if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                

                ordenacao = 0;
                Percent_Auto = "100%";
                Status = "Transporte concluído.";

                Rotulo_Auto = Rotulo = "Não há novas informações.";
                Thread.Sleep(1000);
                Rotulo_Auto = "Transporte concluído.";

                Thread.Sleep(1000);
                
            }

            
        }

        // **********************************************************************************************************************************************
        // **********************************************************************************************************************************************

        static async void TransportarDados_Clientes()
        {
            RersetVarivaveis();
            Ordenacao = 2;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true; // START THREAD HOMEPAGE
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_CLIENTE";
            T_CLIENTE clt = new T_CLIENTE();

            totalClientes = transporte_clientes.Count();

            Rotulo_Auto = Status = "Transporte em Andamento";
            Thread.Sleep(1000);
            Percent = "0";
            Percent_Auto = "";
            Rotulo_Auto = "Clientes: ";
            Rotulo = t + " clientes de " + totalClientes;

            DateTime dt = new DateTime();
            foreach (var cl in transporte_clientes)
            {
                // LIMITADOR DE VELOCIDADE
                clt = new T_CLIENTE();
                Thread.Sleep(30);

                dt = Convert.ToDateTime(cl.CL_DAT_CAD);
                cl.CL_DAT_CAD = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                dt = Convert.ToDateTime(cl.CL_DAT_ALTER);
                cl.CL_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                clt = cl;

                clt.CL_DESC_MAX = cl.CL_DESC_MAX;

                await App.Database.Insert_Or_Update_Cliente_Async(clt);

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);

                // CALCULO PORCENTAGEM -> LEMBRAR DE TRABALHAR EM VALORES TOTAIS MENORES QUE 100
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalClientes / 100) + p;
                    if (t != 0)
                    {
                        if (totalClientes <= 100) { percent += 100 / totalClientes; Barra += "|"; }
                        else { percent++; Barra += "|"; }
                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " clientes de " + totalClientes;
            }

            
            Rotulo = totalClientes + " clientes adicionados!";

            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            if (totalClientes != 0)
            {
                await AjusteData(totalClientes, "T_CLIENTE");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1500);
            // CONTATOS CLIENTES
            if (transporte_Contato_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_ContatosClientes).Start();
            }
            else if (transporte_Grupo_Produto.Count() > 0)
            {
                ordenacao = 5;
                Percent_Auto = "100%";
                new Thread(TransportarDados_GrupoProdutos).Start();
            }
            // ENDEREÇOS CLIENTES
            else if (transporte_Endereco_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_EnderecosClientes).Start();
            }
            // PROMOCAO
            else if (transporte_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Promocao).Start();
            }
            // ITEM PROMOCAO
            else if (transporte_Item_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Itens_Promocao).Start();
            }
            // PRODUTOS
            else if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                ordenacao = 0;
                Percent_Auto = "100%";
                Status = "Transporte concluído.";

                Rotulo_Auto = Rotulo = "Não há novos informações.";
                Thread.Sleep(1000);
                Rotulo_Auto = "Transporte concluído.";
                ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // STOP THREAD HOMEPAGE

                //App.Database.Close();
            }

            //App.Database.Close();
        }

        static async void TransportarDados_ContatosClientes()
        {
            RersetVarivaveis();
            Ordenacao = 4;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true;
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_CONTATO_CLIENTE";
            T_CONTATO_CLIENTE cc = new T_CONTATO_CLIENTE();

            Percent = "0";
            Percent_Auto = "0";
            Thread.Sleep(1000);
            Rotulo_Auto = Status = "Transporte em Andamento";

            totalContatosCli = transporte_Contato_Cliente.Count();

            Thread.Sleep(1500);
            Rotulo_Auto = "Contatos Clientes: ";
            Rotulo = t + " contatos de clientes de " + totalContatosCli;
            Percent = "0";
            DateTime dt = new DateTime();

            //int teste = 0;

            foreach (var item in transporte_Contato_Cliente)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);

                cc = item;
                dt = Convert.ToDateTime(item.CC_DAT_ALTER);
                cc.CC_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);
                await App.Database.Insert_Or_Update_ContatoCliente_Async(cc);

                // CALCULO PORCENTAGEM
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalContatosCli / 100) + p;
                    if (t != 0)
                    {
                        if (totalContatosCli <= 100) { percent += 100 / totalContatosCli; Barra += "|"; }
                        else { percent++; Barra += "|"; }

                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " contatos de clientes de " + totalContatosCli;
            }

            

            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            if (totalContatosCli != 0)
            {
                await AjusteData(totalContatosCli, "T_CONTATO_CLIENTE");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1500);
            // grupo
             if (transporte_Grupo_Produto.Count() > 0)
            {
                ordenacao = 5;
                Percent_Auto = "100%";
                new Thread(TransportarDados_GrupoProdutos).Start();
            }
             //endereço
            else if (transporte_Endereco_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_EnderecosClientes).Start();
            }
            // PROMOCAO
            else if (transporte_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Promocao).Start();
            }
            // ITEM PROMOCAO
            else if (transporte_Item_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Itens_Promocao).Start();
            }
            // PRODUTOS
            else if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                Rotulo_Auto = Status = "Transporte concluído.";
                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = totalContatosCli + " contatos de clientes adicionados!";

                Thread.Sleep(1000);
                //TransportarImagens();

                ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // STOP THREAD HOMEPAGE
            }
        }
        static async void TransportarDados_GrupoProdutos()
        {
            RersetVarivaveis();
            Ordenacao = 5;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true;
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_GRUPO";
            T_GRUPO gp = new T_GRUPO();

            Percent = "0";
            Percent_Auto = "0";
            Thread.Sleep(1000);
            Rotulo_Auto = Status = "Transporte em Andamento";

            totalGrupos = transporte_Grupo_Produto.Count();

            Thread.Sleep(1000);
            Rotulo_Auto = "Grupos Produtos: ";
            Rotulo = t + " Grupos Produtos " + totalGrupos;
            Percent = "0";
            DateTime dt = new DateTime();

            foreach (var item in transporte_Grupo_Produto)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);
                gp = item;
                dt = Convert.ToDateTime(item.GP_DAT_ALTER);
                gp.GP_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);
                await App.Database.Insert_Or_Update_GrupoProduto_Async(gp);

                // CALCULO PORCENTAGEM
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalGrupos / 100) + p;
                    if (t != 0)
                    {
                        if (totalGrupos <= 100) { percent += 100 / totalGrupos; Barra += "|"; }
                        else { percent++; Barra += "|"; }

                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " Grupos de Produtos " + totalGrupos;
            }

           

            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            if (totalGrupos != 0)
            {
                await AjusteData(totalGrupos, "T_GRUPO");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1500);
            if (transporte_Endereco_Cliente.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_EnderecosClientes).Start();
            }
            // PROMOCAO
            else if (transporte_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Promocao).Start();
            }
            // ITEM PROMOCAO
            else if (transporte_Item_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Itens_Promocao).Start();
            }
            // PRODUTOS
            else if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                Rotulo_Auto = Status = "Transporte concluído.";
                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = totalGrupos + " Grupo de Produtos adicionados!";

                Thread.Sleep(1000);
                //TransportarImagens();

                ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // STOP THREAD HOMEPAGE
            }
        }

        // **********************************************************************************************************************************************
        // **********************************************************************************************************************************************
        static async void TransportarDados_EnderecosClientes()
        {
            RersetVarivaveis();
            Ordenacao = 6;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true;
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_END_CLIENTE";
            T_END_CLIENTE ec = new T_END_CLIENTE();

            Percent = "0";
            Percent_Auto = "0";
            Thread.Sleep(1000);
            Rotulo_Auto = Status = "Transporte em Andamento";

            totalEnderecosCli = transporte_Endereco_Cliente.Count();

            Thread.Sleep(1000);
            Rotulo_Auto = "Endereços de clientes: ";
            Rotulo = t + " endereços de clientes de " + totalProdutos;
            Percent = "0";
            DateTime dt = new DateTime();

            foreach (var item in transporte_Endereco_Cliente)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);

                dt = Convert.ToDateTime(item.EC_DAT_ALTER);
                ec.EC_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

                ec = item;

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);
                await App.Database.Insert_Or_Update_EnderecoCliente_Async(ec);

                // CALCULO PORCENTAGEM
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalEnderecosCli / 100) + p;
                    if (t != 0)
                    {
                        if (totalEnderecosCli <= 100) { percent += 100 / totalEnderecosCli; Barra += "|"; }
                        else { percent++; Barra += "|"; }

                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " endereços de clientes de " + totalEnderecosCli;
            }

           

            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            if (totalEnderecosCli != 0)
            {
                await AjusteData(totalEnderecosCli, "T_END_CLIENTE");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1500);
            // PROMOCAO
            if (transporte_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Promocao).Start();
            }
            // ITEM PROMOCAO
            else if (transporte_Item_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Itens_Promocao).Start();
            }
            
            // PRODUTOS
            else if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                Rotulo_Auto = Status = "Transporte concluído.";
                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = totalEnderecosCli + " endereços de clientes adicionados!";

                Thread.Sleep(1000);
                //TransportarImagens();

                ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // STOP THREAD HOMEPAGE
            }
        }
        // **********************************************************************************************************************************************
        // **********************************************************************************************************************************************
        static async void TransportarDados_Promocao()
        {
            RersetVarivaveis();
            Ordenacao = 7;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true;
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_PROMOCAO";
            T_PROMOCAO pm = new T_PROMOCAO();

            Percent = "0";
            Percent_Auto = "0";
            Thread.Sleep(1000);
            Rotulo_Auto = Status = "Transporte em Andamento";

            totalPromo = transporte_Promocao.Count();

            Thread.Sleep(1000);
            Rotulo_Auto = "Promoçoes: ";
            Rotulo = t + " Promoçoes de " + totalPromo;
            Percent = "0";
            DateTime dt = new DateTime();

            foreach (var item in transporte_Promocao)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);

                pm = item;

                if (item.PM_DAT_ALTER != null)
                {
                    dt = Convert.ToDateTime(item.PM_DAT_ALTER);
                    pm.PM_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                }
                if (item.PM_DAT_INICIO != null)
                {
                    dt = Convert.ToDateTime(item.PM_DAT_INICIO);
                    pm.PM_DAT_INICIO = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                }
                if (item.PM_DAT_FIM != null)
                {
                    dt = Convert.ToDateTime(item.PM_DAT_FIM);
                    pm.PM_DAT_FIM = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                }

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                await App.Database.Update_Atualizacao_Tabelas(tat);
                await App.Database.Insert_Or_Update_Promocao_Async(pm);

                // CALCULO PORCENTAGEM
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalPromo / 100) + p;
                    if (t != 0)
                    {
                        if (totalPromo <= 100) { percent += 100 / totalPromo; Barra += "|"; }
                        else { percent++; Barra += "|"; }

                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " promocoes de " + totalPromo;
            }



            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            if (totalPromo != 0)
            {
                await AjusteData(totalPromo, "T_PROMOCAO");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1500);
            // ITEM PROMOCAO
             if (transporte_Item_Promocao.Count() > 0)
            {
                ordenacao = 1;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Itens_Promocao).Start();
            }
            // PRODUTOS
            else if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                Rotulo_Auto = Status = "Transporte concluído.";
                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = totalPromo + " promocoes adicionados!";

                Thread.Sleep(1000);
                //TransportarImagens();

                ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // STOP THREAD HOMEPAGE
            }
        }
        // **********************************************************************************************************************************************
        // **********************************************************************************************************************************************
        static async void TransportarDados_Itens_Promocao()
        {
            RersetVarivaveis();
            Ordenacao = 8;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true;
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_ITEM_PROMOCAO";
            T_ITEM_PROMOCAO im = new T_ITEM_PROMOCAO();

            Percent = "0";
            Percent_Auto = "0";
            Thread.Sleep(1000);
            Rotulo_Auto = Status = "Transporte em Andamento";

            totalIPromo = transporte_Item_Promocao.Count();

            Thread.Sleep(1000);
            Rotulo_Auto = "Itens Promoçoes: ";
            Rotulo = t + " Itens Promoçoes de " + totalIPromo;
            Percent = "0";
            DateTime dt = new DateTime();

            foreach (var item in transporte_Item_Promocao)
            {
                // LIMITADOR DE VELOCIDADE
                Thread.Sleep(30);

                im = item;

                if (item.IM_DAT_ALTER != null)
                {
                    dt = Convert.ToDateTime(item.IM_DAT_ALTER);
                    im.IM_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                }

                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                
                await App.Database.Update_Atualizacao_Tabelas(tat);
                await App.Database.Insert_Or_Update_Itens_Promocao_Async(im);

                // CALCULO PORCENTAGEM
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalIPromo / 100) + p;
                    if (t != 0)
                    {
                        if (totalIPromo <= 100) { percent += 100 / totalIPromo; Barra += "|"; }
                        else { percent++; Barra += "|"; }

                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " itens promocoes de " + totalIPromo;
            }



            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";

            if (totalIPromo != 0)
            {
                await AjusteData(totalIPromo, "T_ITEM_PROMOCAO");
            }

            // INICIO TRANSPORTE DE OUTROS TRANSPORTES ++++++++++++++++++++++++++
            Thread.Sleep(1500);
            // PRODUTOS
            if (transporte_produtos.Count() > 0)
            {
                ordenacao = 3;
                Percent_Auto = "100%";
                new Thread(TransportarDados_Produtos).Start();
            }
            else
            {
                //new Thread(Services.SGE.DeletarCondicoesPagamentoInadequadas).Start(); // desativar em 15/01/2020

                Rotulo_Auto = Status = "Transporte concluído.";
                Thread.Sleep(1000);
                Rotulo_Auto = Rotulo = totalIPromo + " itens promocoes adicionados!";

                Thread.Sleep(1000);
                //TransportarImagens();

                ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // STOP THREAD HOMEPAGE
            }
        }

        // **********************************************************************************************************************************************
        // **********************************************************************************************************************************************

        static async void TransportarDados_Produtos()
        {
            RersetVarivaveis();
            Ordenacao = 3;
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = true;
            int t = 0, percent = 0;
            decimal p = 0.00M;
            tat.tabela = "T_PRODUTO";
            T_PRODUTO pr = new T_PRODUTO();
            
            Percent = "0";
            Percent_Auto = "0";
            Thread.Sleep(1000);
            Rotulo_Auto = Status = "Transporte em Andamento";

            totalProdutos = transporte_produtos.Count();

            Thread.Sleep(1000);
            Rotulo_Auto = "Produtos: ";
            Rotulo = t + " produtos de " + totalProdutos;
            Percent = "0";
            DateTime dt = new DateTime();
            DateTime dt_pm = new DateTime();

            DateTime dataLimite = new DateTime();
            dataLimite = DateTime.Now;

            

            foreach (var item in transporte_produtos)
            {
                // LIMITADOR DE VELOCIDADE
                //Thread.Sleep(150);

                if (item.PR_DAT_ALTER != null)
                {
                    dt = Convert.ToDateTime(item.PR_DAT_ALTER);
                    pr.PR_DAT_ALTER = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                }

                pr.PR_COD = item.PR_COD;                
                pr.UN_COD = item.UN_COD;
                pr.PR_DESCRICAO = item.PR_DESCRIÇÃO; // MOTIVO DA TRAMA!
                pr.VD_VLR_UNIT = item.VD_VLR_UNIT;
                pr.VD_QTD_EST = item.VD_QTD_EST;

                pr.PR_DESC_MAX = item.PR_DESC_MAX;
                pr.VLR_AVISTA_TAB1 = item.VLR_AVISTA_TAB1;

                pr.PR_COD_FOR = item.PR_COD_FOR;
                pr.PR_MOD_FOR = item.PR_MOD_FOR;

                pr.VD_COD_BAR = item.VD_COD_BAR;
                pr.PR_SAI_TAB_EXT = item.PR_SAI_TAB_EXT;
                pr.VD_ETIQUETA = item.VD_ETIQUETA;
                pr.GP_COD = item.GP_COD;
                pr.EMB_MASTER = item.EMB_MASTER;
                pr.VLR_UNIT_ULT_COMPRA = item.VLR_UNIT_ULT_COMPRA;
                tat.data = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");
                pr.vD_VENDIDO_EXT = item.vD_VENDIDO_EXT;
                pr.DAT_CAD = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                pr.IM_VLR_UNIT2 = null;
                // DATABASE
                await App.Database.Update_Atualizacao_Tabelas(tat);


                try
                {
                    await App.Database.Insert_Or_Update_ProdutoAsync(pr);
                }
                catch (Exception)
                {
                    
                }

                // CALCULO PORCENTAGEM
                if (p <= t && percent <= 100)
                {
                    p = ((decimal)totalProdutos / 100) + p;
                    if (t != 0)
                    {
                        if (totalProdutos <= 100) { percent += 100 / totalProdutos; Barra += "|"; }
                        else { percent++; Barra += "|"; }

                        Percent = percent.ToString();
                        Percent_Auto = percent.ToString() + "%";
                    }
                }

                t++;
                Rotulo = t + " produtos de " + totalProdutos;
            }
            
            tat.tabela = "T_PR_SAI_TAB_EXT";
            if (transporte_PR_SAI_TAB_EXT.Count() > 0)
            {
                foreach (var item in transporte_PR_SAI_TAB_EXT)
                {
                    pr = await App.Database.GetProduto_EspecificoAsync(item.pR_COD);
                    if (pr != null)
                    {


                        pr.PR_SAI_TAB_EXT = item.pR_SAI_TAB_EXT;
                        try
                        {
                            await App.Database.Insert_Or_Update_ProdutoAsync(pr);
                        }
                        catch (Exception)
                        {

                        }
                    }

                    

                }


                    tat.data = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

                // DATABASE
                await App.Database.Update_Atualizacao_Tabelas(tat);
            }
            

            Barra = "||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||";
            Percent = "100"; Percent_Auto = "100%";
            Rotulo_Auto = Status = "Transporte concluído.";
            Thread.Sleep(1000);
            Rotulo_Auto = Rotulo = totalProdutos + " produtos adicionados!";

            if (totalProdutos != 0)
            {
                await AjusteData(totalProdutos, "T_PRODUTO");
            }

            Thread.Sleep(1000);
            

            Opcoes opc = new Opcoes();
            opc = App.Database.Get_OPCOES_Especifica(1);

            opc.data_transporte = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            App.Database.Update_Opcoes(opc);
            ThreadCrtlTrsprt_Iniciado = false;
            
            Rotulo_Auto = Status = "Transporte concluído.";
        }

        

        private static async Task<bool> AjusteData(int cont, string tabelaNome)
        {
            DateTime dt = new DateTime();

            // ATUALIZANDO ÚLTIMA CHECAGEM
            tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync(tabelaNome);
            tat.data = AjusteDT(tat.data);
            App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

            return true;
        }

        public static string AjusteDT(string dt_ajuste)
        {
            DateTime dt = new DateTime();

            dt = Convert.ToDateTime(dt_ajuste);
            dt = dt.AddMilliseconds(1);

            dt_ajuste = dt.ToString("yyyy-MM-dd HH:mm:ss.fff");

            return dt_ajuste;
        }

        static async void MsgErro()
        {
            Rotulo = "";
            Rotulo_Auto = Status = " Erro de conexão!";
            ThreadCrtlTrsprt_Iniciado = ThreadCrtlTrsprt_ControleInterface = false; // STOP THREAD HOMEPAGE
        }
    }
}
