using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using System.Threading;
using System.Threading.Tasks;
using SQLite;
using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using ZXing.Net.Mobile.Forms;
using SwVendas.Services;
using System.Collections.ObjectModel;
using Android.Widget;
using SwVendas.Models_Exibicao_Controle;

namespace SwVendas
{
    // OBSERVAÇÕES:
    // INFORMAÇÕES SOBRE App.Pvv. :
    // TIPO: T_PEDIDO_VENDA_VENDEDOR
    // FUNÇÃO: ARVAZENAR INFORMAÇÕES DO PEDIDO DURANTE O PROCESSO

    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PedidosPage : TabbedPage
    {
        public bool controleLogin = true;
        public List<Lista_PVV> pvvLista = new List<Lista_PVV>();
        
        public static ObservableCollection<Lista_PV> item_Adicionado_Lista;
        public static ObservableCollection<ImagensSource> Imagens = new ObservableCollection<ImagensSource>();
        List<T_PRODUTO> todosOsProdutos = new List<T_PRODUTO>();
        List<T_PRODUTO> todosOsProdutos_conta = new List<T_PRODUTO>();
        List<T_GRUPO> grupos = new List<T_GRUPO>();
        public List<Lista_PV> todos_os_produtos = new List<Lista_PV>();
        public T_GRUPO grupo_Selecionado = new T_GRUPO();
        public string sql = $"SELECT * FROM T_PRODUTO WHERE 1=1";
        public int offset = 0;
        public int aux = 0;
        bool modoBusca = false;
        public int Nov_dias = 0;
        // PEDIDO ***********************************************************************
        //public static T_PEDIDO_VENDA_VENDEDOR pedido = new T_PEDIDO_VENDA_VENDEDOR();
        //public static T_PEDIDO_VENDA_VENDEDOR Pedido
        //{
        //    get { return pedido; }
        //    set { pedido = value; }
        //}
        //*******************************************************************************

        public T_VENDEDOR_PS VP = new T_VENDEDOR_PS();

        string[] info_ultimo_pvv = new string[2];
        string pedCod = "";

        static string cod_vendedor = App.Database.GetLogin_Retorna_ID_NoAsync();

        public PedidosPage()
        {
            InitializeComponent();

            // SERÁ INICIADO AO FINAL DO TRANSPORTE AUTOMÁTICO, DESNECESSÁRIO
            // ACONTECER SE O TRANSPORTE AUTOMÁTICO ESTIVER ATIVADO.
            try
            {
                if (!TransporteDados.ThreadCrtlTrsprt_Iniciado)
                {
                    if (!Services.SGE.eliminador_Promocao_ativo)
                    {
                        new Thread(Services.SGE.Eliminar_Promocoes_Vencidas).Start();
                    }
                }
            }
            catch (Exception) { }

            mySearchBar_Item_Escolher.IsVisible = true;
            //stkl_BuscaEspecifica.IsVisible = true;

            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    sql = $"SELECT * FROM T_PRODUTO WHERE 1=1";
                    todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                    grupos = await App.Database.Get_GrupoProduto_Async();
                    T_GRUPO aux = new T_GRUPO();
                    aux.GP_DESCRIÇÃO = "SEM FILTRO";
                    grupo_Selecionado.GP_DESCRIÇÃO = "SEM FILTRO";
                    grupos.Insert(0, aux);
                    pkNovidades.ItemsSource = App.ListNovidades;
                    pkGrupo.ItemsSource = grupos;
                    lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                }catch (Exception) { }
            });

            if (!App.EditarPedido)
            {
                info_ultimo_pvv = PrepararPedido();
            }
            else
            {
                info_ultimo_pvv[0] = App.Cod_Pedido;
            }

            try
            {
                // reforço -----------------------------------
                App.Pedido.PV_COD = App.Cod_Pedido; // PV_COD;
                pedCod = App.Pedido.PV_COD;
            }
            catch (Exception) { }

            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    App.Pedido.PV_COD = info_ultimo_pvv[0]; // PV_COD;
                    CodPedVd.Text = "Cód Ped - " + App.Pedido.PV_COD;
                    pedCod = App.Pedido.PV_COD;
                    App.Pedido.TV_COD = controleLogin == true ? "2" : "- ";
                    CodTpVenda.Text = App.Pedido.TV_COD;
                }
                catch (Exception)
                {

                }

                try
                {
                    VP = await App.Database.Get_VendedorPS_Especifico_Async(cod_vendedor, "2");

                    if (VP == null) { VP = await App.Database.Get_VendedorPS_Especifico_Async("*", "2"); }

                    if (VP.VP_VALOR == "N")
                    {
                        Lista_PV.lbl_Desconto = "";
                        Lista_PV.lbl_perc_Desconto = "";
                    }
                }
                catch (Exception)
                {
                    //throw;
                }
            });

            try
            {
                new Thread(LOG).Start();
            }
            catch (Exception) { }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            pkBusca.SelectedIndex = 0;
            mySearchBar_Item_Escolher.Text = "";
            lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
            //VerificarCheckBox();
            // Reset the 'resume' id, since we just want to re-start here
            ((App)App.Current).ResumeAtTodoId = -1;

            //chkBox_checked.Source = "unchecked.png";
            //chcked = true;

            // PARÂMETROS VISUAIS *************************************
            Lista_PV.colorLBL = "Black";
            Lista_PV.isVisible = "False";
            // ********************************************************

            PegarVendedor();
            ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
            App.Pedido.TV_COD = controleLogin == true ? "2" : "- ";
            CodTpVenda.Text = App.Pedido.TV_COD;

            if (!App.EditarPedido)
            {
                info_ultimo_pvv = PrepararPedido(); // PV_COD
            }

            if (!App.EditarPedido)
            {
                CodCli.IsEnabled = true;
                btn_Cli.IsEnabled = true;
                App.Pedido.PV_COD = info_ultimo_pvv[0]; // PV_COD
                CodPedVd.Text = "Cód Ped - " + App.Pedido.PV_COD;
                pedCod = App.Pedido.PV_COD;
                AtualizarInfoPedido();
            }
            else
            {
                AtualizarInfoPedido();
                CodPedVd.Text = "Cód Ped - " + App.Cod_Pedido;
                pedCod = App.Pedido.PV_COD;
                App.Pedido = new T_PEDIDO_VENDA_VENDEDOR();
                App.Pedido = await App.Database.GetPVV_Especifico_FiltroVendedor_Async(App.Cod_Pedido, cod_vendedor);

                if (App.Pedido.PV_STATUS == "E")
                {
                    App.AvisoEdicao = false;
                    App.EditarPedido = false;

                    CodCli.Text = App.Pedido.CL_COD;
                    CodCli.IsEnabled = false;
                    btn_Cli.IsEnabled = false;
                    CondPag.Text = App.Pedido.V_CondicaoPagamento;
                    CondPag.IsEnabled = false;
                    btn_CondPag.IsEnabled = false;
                    FormPag.Text = App.Pedido.V_FormaPagamento;
                    FormPag.IsEnabled = false;
                    btn_FormPag.IsEnabled = false;
                    App.Observacao = App.Pedido.PV_OBS;
                    await DisplayAlert("SW Vendas", "Este pedido já foi enviado e não pode ser alterado.", "Ok");
                }
                else
                {
                    if (App.AvisoEdicao) { await DisplayAlert("SW Vendas", "Você está no modo EDITAR PEDIDO.\nSalve este pedido para começar um novo.", "Ok"); }
                    App.AvisoEdicao = true;

                    CodCli.Text = App.Pedido.CL_COD;
                    //CodCli.IsEnabled = false;
                    //btn_Cli.IsEnabled = false;
                    CondPag.Text = App.Pedido.V_CondicaoPagamento;
                    FormPag.Text = App.Pedido.V_FormaPagamento;
                    App.Observacao = App.Pedido.PV_OBS;
                }

                AtualizarInfoPedido();
                
                //App.EditarPedido = false;
            }

            

            //// ITEMS ADICIONADOS AO PEDIDO
            CarregarInformacoes(App.Pedido.PV_COD);

            
        }

     

        public void LOG()
        {
            try
            {
                Models_Exibicao_Controle.Opcoes opcs = new Models_Exibicao_Controle.Opcoes();
                opcs = App.Database.Get_OPCOES_Especifica(1);

                DateTime dtAgora = DateTime.Now;
                //DateTime dt_Log = new DateTime();

                string dt = dtAgora.ToString("yyyy-MM-dd HH:mm:ss");

               
                Services.SGE.LogSys(false, opcs, "LOG AUTOMÁTICO", cod_vendedor, pedCod, "", "", "Log automático", dt, "Envio automático.");
                //}

            }
            catch (Exception) { }
        }

        // ATUALIZA AS INFORMAÇÕES DO PEDIDO NA PÁGINA POR CHAMADA
        private void AtualizarInfoPedido()
        {
            App.Pvv = App.Pedido;

            //FormCL.Text = App.Pedido.CL_COD;
            //FormCP.Text = App.Pedido.CP_COD;
            //FormFP.Text = App.Pedido.FP_COD;
        }

        // AO SELECIONAR UM ITEM DA LISTA (ITENS JÁ ADICIONADOS AO PEDIDO)
        async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (App.Pedido.PV_STATUS == "E")
            {
                await DisplayAlert("SW Vendas", "Os itens de um pedido já enviado não podem ser alterados.", "Ok");
            }
            else
            {
                if (ListaItemAdicionado.SelectedItem != null)
                {
                    new Thread(Atualizar_Lista_Pedido_Corrente).Start(); // THREAD MÃE
                    Lista_PV produto = e.SelectedItem as Lista_PV;
                    Imagens = new ObservableCollection<ImagensSource>();
                    Imagens = await App.Database.Get_Todas_Fotos(produto.codigo_barra);
                    string valor_aux = produto.valor_exibicao;
                    if (produto.PromocaoValida == true)
                    {
                        valor_aux = produto.preco_promocional;
                    }
                    var detailPage = new DetalheProduto(false, CodCli.Text, App.Pedido.CP_COD, "2", pedCod, cod_vendedor, item_Adicionado_Lista.Count(), produto.codigo_produto, valor_aux, produto.perc_desc, produto.PromocaoValida, CondPag.Text.ToString(), produto.valor_reposicao, produto.unidade_produto, produto.valor_unitario.ToString("F2"));

                    detailPage.BindingContext = e.SelectedItem as Lista_PV;

                    ListaItemAdicionado.SelectedItem = null;
                    await Navigation.PushAsync(detailPage);
                }
            }
        }

        // AO SELECIONAR UM ITEM DA LISTA DE PRODUTOS (ITENS PARA ADD AO PEDIDO)
        async void OnListProductSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (ListItemEscolha.SelectedItem != null)
            {
                //new Thread(Atualizar_Lista_Pedido_Corrente).Start(); // THREAD MÃE
                Lista_PV produto = e.SelectedItem as Lista_PV;
                Imagens = new ObservableCollection<ImagensSource>();
                Imagens = await App.Database.Get_Todas_Fotos(produto.codigo_barra);
                string valor_aux = produto.valor_exibicao;
                if (produto.PromocaoValida == true)
                {
                    valor_aux = produto.preco_promocional;
                }
                var detailPage = new DetalheProduto(true, CodCli.Text, App.Pedido.CP_COD, "2", pedCod, cod_vendedor, item_Adicionado_Lista.Count(),produto.codigo_produto, valor_aux, produto.perc_desc, produto.PromocaoValida, CondPag.Text.ToString(), produto.valor_reposicao, produto.unidade_produto, produto.valor_unitario.ToString("F2"))
                {
                    BindingContext = produto
                };
                ListItemEscolha.SelectedItem = null;
                await Navigation.PushAsync(detailPage);
            }
        }

        public string PegarVendedor()
        {
            string[] info = App.Database.GetLogin_Retorna_ID_Nome();
            CodVddor.Text =  cod_vendedor + " - " + info[1]; // COD + NOME

            if(App.Pedido == null)
                App.Pedido = new T_PEDIDO_VENDA_VENDEDOR();

            App.Pedido.VE_COD = cod_vendedor; // COD
            AtualizarInfoPedido();

            return info[0];
        }

        public static T_CLIENTE cli = new T_CLIENTE();
        public static T_CLIENTE Cli
        {
            get { return cli; }
            set { cli = value; }
        }

        public static string cpCOD;
        public static string CpCOD
        {
            get { return cpCOD; }
            set { cpCOD = value; }
        }

        public static string fpCOD;
        public static string FpCOD
        {
            get { return fpCOD; }
            set { fpCOD = value; }
        }

        private async void AbrirListaCliente(object sender, EventArgs e)
        {
            new Thread(AtualizarPagina_CodCliente).Start();
            await Navigation.PushAsync(new ListaCliente_Pedidos());
        }

        

        private async void BuscarCondicaoPagamento(object sender, EventArgs e)
        {
            new Thread(AtualizarPagina_CodCondicaoPagamento).Start();
            await Navigation.PushAsync(new ListaCondicaoPagamento());
        }

        private async void BuscarFormaPagamento(object sender, EventArgs e)
        {
            new Thread(AtualizarPagina_CodFormaPagamento).Start();
            await Navigation.PushAsync(new ListaFormaPagamento());
            
           
        }

        void AtualizarPagina_CodCliente()
        {
            App.ThreadCtrl.cl = false;
            while (App.ThreadCtrl.cl == false)
            {
                Thread.Sleep(25);
            }
            
            Device.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    if (App.Cli.CL_COD != null && App.Cli.CL_COD != "")
                    {
                        CodCli.Text = App.Cli.CL_COD;
                        lbl_RazSocial.Text = App.Cli.CL_RAZ_SOCIAL;
                        if (App.Pedido != null)
                        {
                            App.Pedido.CL_COD = App.Cli.CL_COD;
                            App.Database.Update_PVV(App.Pedido);
                            AtualizarInfoPedido();
                        }

                        //AtualizarInfoPedido();
                    }
                }
                catch (Exception ex) { }
            });
        }
        //void AtualizarPagina_CodTipoVenda()
        //{
        //    App.ThreadCtrl.saida = false;
        //    while (App.ThreadCtrl.saida == false)
        //    {
        //        Thread.Sleep(500);
        //    }

        //    Device.BeginInvokeOnMainThread(() =>
        //    {
        //        if (App.Cli.CL_COD != null && App.Cli.CL_COD != "")
        //        {
        //            CodTpVenda.Text = App.Cli.CL_COD;
        //            if (App.Pedido != null)
        //            {
        //                App.Pedido.TV_COD = App.Cli.CL_COD;
        //            }
        //            AtualizarInfoPedido();
        //        }
        //    });
        //}
        void AtualizarPagina_CodCondicaoPagamento() // NECESSARIO REVISÃO
        {
            App.ThreadCtrl.cp = false;
            while (App.ThreadCtrl.cp == false)
            {
                Thread.Sleep(25);
            }

            Device.BeginInvokeOnMainThread(() =>
            {
                if (App.CpCod != null && App.CpCod != "")
                {
                    CondPag.Text = App.V_CondicaoPagamento;
                    if (App.Pedido != null)
                    {
                        App.Pedido.CP_COD = App.CpCod;
                        App.Database.Update_PVV(App.Pedido);
                        AtualizarInfoPedido();
                    }

                    //AtualizarInfoPedido();
                }
            });
        }
        void AtualizarPagina_CodFormaPagamento()
        {
            App.ThreadCtrl.fp = false;
            while (App.ThreadCtrl.fp == false)
            {
                Thread.Sleep(25);
            }

            Device.BeginInvokeOnMainThread(() =>
            {
                if (App.FpCod != null && App.FpCod != "")
                {
                    FormPag.Text = App.V_FormaPagamento; // ATUALIZA NA TELA
                    if (App.Pedido != null)
                    {
                        App.Pedido.FP_COD = App.FpCod; // ATUALIZA NO OBJETO PEDIDO
                        App.Database.Update_PVV(App.Pedido);
                        AtualizarInfoPedido();
                    }

                    //AtualizarInfoPedido();
                }
            });
        }

        private async void Click_SalvarPedido(object sender, EventArgs e)
        {
            SalvarPedido();
        }

        public async void SalvarPedido()
        {
            AtualizarInfoPedido();

            if (App.Pedido.CL_COD != "" && App.Pedido.CP_COD != "" && App.Pedido.FP_COD != "")
            {
                App.Pedido.VE_COD = await App.Database.GetLogin_Retorna_ID();
                //if (!CondPag.Text.Equals("8") && App.nomeEmpresa.Equals("Ponto Mágico"))
                //{

                //if (App.Pedido != null)
                //{
                // CHECA SE O PEDIDO ESTÁ VAZIO
                if (await App.Database.Checar_IPVV(App.Pedido.PV_COD) == 1) // 1 equivale a true, threads não trabalham com booleanos no momento
                {
                    App.Pedido.PV_OBS = App.Observacao;
                    App.Pedido.PV_PROCESSO = "S";
                    App.Pedido.PV_DATA = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                    try
                    {
                        if (App.Pedido.VE_COD.Equals("") || App.Pedido.VE_COD.Equals(null))
                        {
                            App.Pedido.VE_COD = App.LoginID;

                            if (App.LoginID.Equals("") || App.LoginID.Equals(null))
                            {
                                App.Pedido.VE_COD = App.Database.GetLogin_Retorna_ID_NoAsync();
                            }
                        }
                    }
                    catch (Exception) { }



                    App.Database.Update_PVV(App.Pedido);

                    
                    if (!App.EditarPedido)
                    {
                        await DisplayAlert("SW Vendas", "O Pedido foi gravado!", "Ok");

                        App.EditarPedido = false; // SE ESTIVER EM MODO EDITAR

                        App.Pedido.PV_COD = pedCod; // PV_COD

                        

                        pedCod = App.Pedido.PV_COD;
                        AtualizarInfoPedido(); // APENAS ATUALIZA O OBJETO, NECESSÁRIO PARA ALTERAR ITEM DO PEDIDO

                        Device.BeginInvokeOnMainThread(() =>
                        {
                            try
                            {
                                CodPedVd.Text = "Cód Ped - " + App.Pedido.PV_COD;

                                // RESET
                                CodCli.IsEnabled = true;
                                btn_Cli.IsEnabled = true;
                                CondPag.IsEnabled = true;
                                btn_CondPag.IsEnabled = true;
                                FormPag.IsEnabled = true;
                                btn_FormPag.IsEnabled = true;
                                CondPag.Text = "";
                                FormPag.Text = "";
                                CodCli.Text = "";
                                lbl_totalPedido.Text = "0,00";
                                lbl_RazSocial.Text = "";
                                ListaItemAdicionado.ItemsSource = "";

                                App.Observacao = "";

                                item_Adicionado_Lista = new ObservableCollection<Lista_PV>();
                            }
                            catch (Exception) { }
                        });

                       
                        PrepararPedido();
                    }
                    else
                    {
                        // ITEMS ADICIONADOS AO PEDIDO
                        await DisplayAlert("SW Vendas", "O Pedido foi gravado!", "Ok");


                        Device.BeginInvokeOnMainThread(() =>
                        {
                            try
                            {
                                App.EditarPedido = false;
                                CondPag.Text = "";
                                FormPag.Text = "";
                                CodCli.Text = "";
                                lbl_totalPedido.Text = "0,00";
                                lbl_RazSocial.Text = "";
                                ListaItemAdicionado.ItemsSource = "";
                                btn_Cli.IsEnabled = true;

                                App.Observacao = "";

                                App.Pedido = new T_PEDIDO_VENDA_VENDEDOR();
                                item_Adicionado_Lista = new ObservableCollection<Lista_PV>();

                                info_ultimo_pvv = PrepararPedido(); // PV_COD

                                CarregarInformacoes(info_ultimo_pvv[0]);
                            }
                            catch (Exception) { }
                        });

                    }


                   
                }
                else
                    await DisplayAlert("SW Vendas", "Por favor adicione items ao pedido!", "Ok");
                //}
                //else
                //{
                //    await DisplayAlert("SW Vendas", "A condição de pagamento 8 só pode ser liberado pela Ponto Mágico.\nFavor escolher um outro código e adicionar uma observação solicitando que o pedido seja realizado com a condição 8 de pagamento.", "Ok");
                //}
                //}
                //else
                //{
                //    PrepararPedido();
                //}
            }
            else
                await DisplayAlert("SW Vendas", "Para concluír o pedido é necessário informar os códigos de cliente, condição de pagamento e forma de pagamento! Por favor verifique as informações!", "Ok");
        }


        public string[] PrepararPedido()
        {
            // [0] == pedido.PV_COD
            // [1] == pedido.PV_PROCESSO
            string[] info = new string[2];

            List<T_PEDIDO_VENDA_VENDEDOR> pvv_preparo = App.Database.GetPVV_UltimoRegistro_No_Async();

            try
            {
                if (pvv_preparo[0].PV_PROCESSO == "C") // PEDIDO PARA SER EDITADO
                {
                    info[0] = pvv_preparo[0].PV_COD;
                    //info[1] = "S";
                    info[1] = pvv_preparo[0].PV_PROCESSO;
                    pedCod = info[0];
                }
                else // NOVO PEDIDO
                {
                    //info[0] = (CorretorSequencia()).ToString();
                    info[0] = CheckPV_Cod();
                    //info[1] = "C";
                    info[1] = pvv_preparo[0].PV_PROCESSO;
                    pedCod = info[0];
                }

                //info[1] = pvv_preparo[0].PV_PROCESSO;
                GravarPedido(info, cod_vendedor);

                AtualizarInfoPedido();
            }
            catch (Exception)
            {
                
            }

            return info;
        }

        int CorretorSequencia()
        {
            List<T_PEDIDO_VENDA_VENDEDOR> pvv = App.Database.GetPVV_NoAsync();

            int newCod = 0;

            foreach (var itemPVV in pvv)
            {
                if (newCod < Convert.ToInt32(itemPVV.PV_COD) && itemPVV.PV_PROCESSO.Equals("S"))
                {
                    newCod = Convert.ToInt32(itemPVV.PV_COD);
                }
            }

            return (newCod + 1);
        }

        async void GravarPedido(string[] info, string veCod)
        {
            // GRAVAÇÃO EM SEQUENCIA DE PEDIDO
            if (info[1] == "S" || info[1] == null)
            {
                App.Pedido.PV_DATA = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                App.Pedido.PV_COD = info[0];
                App.Pedido.VE_COD = cod_vendedor;
                App.Pedido.TV_COD = "2";
                App.Pedido.CL_COD = "";
                App.Pedido.PV_COD_SERVIDOR = "";
                App.Pedido.CP_COD = "";
                App.Pedido.FP_COD = "";
                App.Pedido.PV_OBS = "O vendedor não adicionou observações!";
                App.Pedido.PV_FRETE_POR_CONTA = "1";
                App.Pedido.NA_COD = "5.102";

                App.Pedido.PV_PROCESSO = "C";

                if (App.Pedido.VE_COD.Equals(""))
                {
                    App.Pedido.VE_COD = GetUSER();
                }

                App.Database.Insert_PVV(App.Pedido);
            }
            else
            {
                App.Pedido = App.Database.GetPVV_Especifico_NoAsync(pedCod);
            }
        }

        public string CheckPV_Cod() // 14:17 15/04/21 MIGRATE TO DA_Database
        {
            SQLiteConnection sqliteconnection;
            const string DbFileName = "BSIG2_LITE.db3";
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();
            //cria o arquivo
            var arquivo = pasta.CreateFile(DbFileName, CreationCollisionOption.OpenIfExists);
            //ABRE O BD
            sqliteconnection = new SQLiteConnection(arquivo.Path);

            List<T_PEDIDO_VENDA_VENDEDOR> cod = sqliteconnection.Query<T_PEDIDO_VENDA_VENDEDOR>("SELECT rowid, * FROM T_PEDIDO_VENDA_VENDEDOR");

            return (cod.Last().rowid + 1).ToString();
        }

        public string GetUSER() // 14:17 16/04/21 MIGRATE TO DA_Database
        {
            List<T_VENDEDOR> ve = App.Database.GetVendedorNoAsync();

            return ve.First().VE_COD;
        }

        // ATUALIZA A LISTA A CADA INTERVALO DE TEMPO DA THREAD ENQUANDO O USUÁRIO ADICIONA ITENS AO PEDIDO
        void Atualizar_Lista_Pedido_Corrente()
        {
            while (true)
            {
                Thread.Sleep(500);
                try
                {
                    if (App.ThreadCtrl.atualiza == true)
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            item_Adicionado_Lista = await App.Database.Get_Info_Item_Pedido(App.Pedido.PV_COD);

                            foreach (var item in item_Adicionado_Lista)
                            {
                                if (Convert.ToDouble(item.qtd_estoque) < 0)
                                {
                                    item.colorItem = "LightGray";
                                }
                            }

                            ClearLBL();

                            if (item_Adicionado_Lista.Count != 0)
                            {
                                lbl_totalPedido.Text = await App.cultInfo((decimal)item_Adicionado_Lista[item_Adicionado_Lista.Count - 1].total_pedido);
                                ListaItemAdicionado.ItemsSource = item_Adicionado_Lista;
                            }
                            else
                            {
                                ListaItemAdicionado.ItemsSource = "";
                                lbl_totalPedido.Text = "0,00";
                            }
                            //BindingContext = lpv;
                            App.ThreadCtrl.atualiza = false; // BARRA A ATUALIZAÇÃO PARA DIMINUIR O TRABALHO EM MEMÓRIA
                        });
                        break;
                    }
                }
                catch { }
                
            }
        }

        async void CarregarInformacoes(string cod)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                CodPedVd.Text = "Cód Ped - " + cod;
                pedCod = App.Pedido.PV_COD;

                if (!App.EditarPedido && App.Pedido.PV_STATUS != "E")
                {
                    App.Pedido = await App.Database.GetPVV_Especifico_FiltroVendedor_Async(info_ultimo_pvv[0], cod_vendedor);
                }

                if (App.Pedido != null)
                {
                    CodCli.Text = App.Pedido.CL_COD;
                    CondPag.Text = App.Pedido.V_CondicaoPagamento;
                    FormPag.Text = App.Pedido.V_FormaPagamento;

                    App.Observacao = App.Pedido.PV_OBS;

                    T_CLIENTE cli = await App.Database.GetCliente_EspecificoAsync(App.Pedido.CL_COD);
                    if (cli != null)
                    {
                        lbl_RazSocial.Text = cli.CL_RAZ_SOCIAL;
                    }
                }

                // ITEMS ADICIONADOS AO PEDIDO
                item_Adicionado_Lista = await App.Database.Get_Info_Item_Pedido(cod); // DESCONTO ACONTECE AQUI

                foreach (var item in item_Adicionado_Lista)
                {
                    try
                    {
                        if (Convert.ToDouble(item.qtd_estoque) < 0)
                        {
                            item.colorItem = "LightGray";
                        }
                    }
                    catch (Exception)
                    {
                        item.colorItem = "LightGray";
                    }
                }

                if (item_Adicionado_Lista.Count != 0)
                {
                    lbl_totalPedido.Text = await App.cultInfo((decimal)item_Adicionado_Lista[item_Adicionado_Lista.Count - 1].total_pedido);
                    ListaItemAdicionado.ItemsSource = item_Adicionado_Lista;
                }
            });
        }

        public void ClearLBL() // LIMPA LABELS DE DESCONTO SE NECESSÁRIO
        {
            try
            {
                if (VP != null)
                {
                    if (VP.VP_VALOR == "N")
                    {
                        foreach (var item in item_Adicionado_Lista)
                        {
                            item.valor_com_desconto = "";
                            item.perc_desc = "";
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async void MySearchBar_Item_Escolher_SearchButtonPressed(object sender, EventArgs e)
        {
            string searchText = "";
            if (sender is Xamarin.Forms.SearchBar searchBar)
            {
                searchText = searchBar.Text;

            }

            ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
            string picker = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            await Scroll.ScrollToAsync(0, 0, true);
            if (CodCli.Text != null)
                sql = $"WITH TEMP1 AS (   SELECT " +
                    $" T_ITEM_PROMOCAO.PR_COD," +
                    $" T_ITEM_PROMOCAO.UN_COD," +
                    $" MAX(T_PROMOCAO.PM_COD) AS PM_COD" +
                    $" FROM" +
                    $" T_PROMOCAO" +
                    $" INNER JOIN" +
                    $" T_ITEM_PROMOCAO ON T_PROMOCAO.PM_COD = T_ITEM_PROMOCAO.PM_COD" +
                    $" WHERE 1=1" +
                    $"  AND strftime('%Y-%m-%d', 'now') BETWEEN PM_DAT_INICIO AND PM_DAT_FIM " +
                    $" AND (instr(',' || PM_VALIDADE_CL || ',', ',' || '"+CodCli.Text+"' || ',') > 0 OR ifnull(PM_VALIDADE_CL, '') = '')"+
                    $"  GROUP BY" +
                    $"  T_ITEM_PROMOCAO.PR_COD, T_ITEM_PROMOCAO.UN_COD" +
                    $" ) " +
                    $" SELECT" +
                    $" T1.*," +
                    $" T2.IM_VLR_UNIT AS IM_VLR_UNIT2 " +
                    $" FROM" +
                    $" T_PRODUTO AS T1" +
                    $" LEFT JOIN (" +
                    $" SELECT" +
                    $" TIP.PR_COD," +
                    $" TIP.UN_COD," +
                    $" IM_VLR_UNIT" +
                    $" FROM" +
                    $" T_ITEM_PROMOCAO AS TIP" +
                    $" INNER JOIN" +
                    $" T_PROMOCAO AS TPM ON TIP.PM_COD = TPM.PM_COD" +
                    $" INNER JOIN" +
                    $" TEMP1 ON TIP.PM_COD = TEMP1.PM_COD" +
                    $" AND TIP.PR_COD = TEMP1.PR_COD" +
                    $" AND TIP.UN_COD = TEMP1.UN_COD" +
                    $" WHERE 1=1" +
                    $" AND strftime('%Y-%m-%d', 'now') BETWEEN PM_DAT_INICIO AND PM_DAT_FIM " +
                    $" AND (instr(',' || PM_VALIDADE_CL || ',', ',' || '" + CodCli.Text + "' || ',') > 0 OR ifnull(PM_VALIDADE_CL, '') = '')" +
                    $" ) AS T2 ON T1.PR_COD = T2.PR_COD" +
                    $" AND T1.UN_COD = T2.UN_COD";
            


            try
            {
                if (picker == null || picker == "")
                {
                    await DisplayAlert("SW Vendas", "Selecione um filtro de consulta!", "Ok");

                }
                else
                {

                    if (picker == "Cód. produto")
                    {
                        
                        sql = sql + $" WHERE 1=1 AND VD_VENDIDO_EXT != 'N' ";
                        offset = 0;
                        ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                        ObservableCollection<Lista_PV> listaux = await App.Database.Get_Item_Pedido_CodProduto(searchText);
                        if (listaux.Count() > 0)
                        {
                            ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            lbl_qtdProd.Text = "Qtd Produtos: " + listaux.Count();
                            sql =sql + $" AND PR_COD =" + searchText;
                            //sql = sql + $" AND VD_VENDIDO_EXT != 'N' ";
                        }
                        else
                        {
                            await DisplayAlert("SW Vendas", "Produto não encontrado", "Ok");
                        }
                    }
                    else
                    {
                        ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                        //await DisplayAlert("SW Vendas", "ESPIRIQUITI DE BERTO!", "Ok");

                        string sArgumento = "";
                        Opcoes opc = App.Database.Get_OPCOES_Especifica(1);
                        sql = sql + $" WHERE 1=1 AND PR_SAI_TAB_EXT = 'S'";
                        if (grupo_Selecionado.GP_DESCRIÇÃO == "SEM FILTRO") { }
                        else
                        {
                            sql = sql + $" AND GP_COD = '{grupo_Selecionado.GP_COD}' ";
                        }
                        if (opc.estq_zerado == "n")
                        {
                            sql = sql + $" AND VD_QTD_EST > '0' ";
                        }
                        if (chkBox_PM.IsChecked == true)
                        {
                            sql = sql + $" AND T2.IM_VLR_UNIT IS NOT NULL ";
                        }
                        sql = sql + $" AND VD_VENDIDO_EXT != 'N' ";
                        offset = 0;
                        if (searchText.Length == 1)
                        {
                            if (Nov_dias == 15)
                            {
                                sql = sql + $" AND DAT_CAD BETWEEN DATEADD(day, -15, GETDATE()) AND GETDATE()";

                            }
                            else if (Nov_dias == 30)
                            {
                                sql = sql + $" AND DAT_CAD BETWEEN DATEADD(day, -30, GETDATE()) AND GETDATE()";

                            }
                            sql = sql + $" ORDER BY PR_DESCRICAO ASC ";
                            ProdutosPage.item_Para_Adicionar_Lista = await App.Database.Get_Busca_Produtos(sql, offset);
                            todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                            lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                            if (ProdutosPage.item_Para_Adicionar_Lista.Count() > 0)
                            {
                                //modoBusca = true;

                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }
                            else
                            {
                                await DisplayAlert("SwVendas", "Nenhum Produto encontrado!", "OK");

                                ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }

                        }
                        else
                        {

                            if (picker == "Nome do produto")
                            {
                                string[] a1 = searchText.Split(' ');
                                foreach (var itema1 in a1)
                                {
                                    sArgumento = '%' + itema1 + '%';
                                    sArgumento = sArgumento.Replace("%<", "");
                                    sArgumento = sArgumento.Replace(">%", "");

                                    if (sArgumento == "")
                                        sql = sql + $" AND PR_DESCRICAO IS NULL ";
                                    else
                                        sql = sql + $" AND PR_DESCRICAO LIKE '{sArgumento}' COLLATE LATIN1_GENERAL_CI_AI ";
                                }
                                sql = sql + $" ORDER BY PR_DESCRICAO ASC ";
                            }
                            else if (picker == "Marca")
                            {
                                string[] a1 = searchText.Split(' ');
                                foreach (var itema1 in a1)
                                {
                                    sArgumento = '%' + itema1 + '%';
                                    sArgumento = sArgumento.Replace("%<", "");
                                    sArgumento = sArgumento.Replace(">%", "");

                                    if (sArgumento == "")
                                        sql = sql + $" AND PR_COD_FOR IS NULL ";
                                    else
                                        sql = sql + $" AND PR_COD_FOR LIKE '{sArgumento}' COLLATE LATIN1_GENERAL_CI_AI ";
                                }
                                sql = sql + $" ORDER BY PR_DESCRICAO ASC ";

                            }
                            else if (picker == "Referência")
                            {
                                string[] a1 = searchText.Split(' ');
                                foreach (var itema1 in a1)
                                {
                                    sArgumento = '%' + itema1 + '%';
                                    sArgumento = sArgumento.Replace("%<", "");
                                    sArgumento = sArgumento.Replace(">%", "");

                                    if (sArgumento == "")
                                        sql = sql + $" AND PR_MOD_FOR IS NULL ";
                                    else
                                        sql = sql + $" AND PR_MOD_FOR LIKE '{sArgumento}' COLLATE LATIN1_GENERAL_CI_AI ";
                                }
                                sql = sql + $" ORDER BY PR_DESCRICAO ASC ";

                            }

                            ProdutosPage.item_Para_Adicionar_Lista = await App.Database.Get_Busca_Produtos(sql, offset);
                            todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                            lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                            if (ProdutosPage.item_Para_Adicionar_Lista.Count() > 0)
                            {
                                //modoBusca = true;

                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }
                            else
                            {
                                await DisplayAlert("SwVendas", "Nenhum Produto encontrado!", "OK");

                                ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }
                        }
                    }
                    try
                    {
                        todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                        lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                    }
                    catch { }
                }
            }
            catch (Exception ex) { }

            Nov_dias = 0;
        }

        private void chkBox_PM_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            EventArgs a = new EventArgs();
            string picker1 = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            if (picker1 != null && picker1 != "" && mySearchBar_Item_Escolher.Text != "" && mySearchBar_Item_Escolher != null)
            {
                MySearchBar_Item_Escolher_SearchButtonPressed(mySearchBar_Item_Escolher.Text, a);
            }

        }

        public async void OpenPopup(object sender, EventArgs e)
        {
            //await PopupNavigation.PushAsync(new PopUp_ObservacaoPage());
            await Navigation.PushModalAsync(new ObservacaoPage(App.Pedido));
        }

       

        bool controleBusca = true;
        private void Btn_Mudar_Clicked(object sender, EventArgs e)
        {
            if (controleBusca == false)
            {
                mySearchBar_Item_Escolher.IsVisible = true;
                //stkl_BuscaEspecifica.IsVisible = true;
                controleBusca = true;
                //btn_Mudar.Text = "Busca Rápida";
            }
            else
            {
                mySearchBar_Item_Escolher.IsVisible = false;
                //stkl_BuscaEspecifica.IsVisible = false;
                controleBusca = false;
                //btn_Mudar.Text = "Busca Específica (Código)";
                //ListItemEscolha.ItemsSource = item_Para_Adicionar_Lista;
            }
        }

        
        //**********************************************************************************************************

        
      

        private async void ListItemEscolha_ItemAppearing(object sender, ItemVisibilityEventArgs e)
        {

            aux++;
            if (aux == 19)
            {
                ProdutosPage.item_Para_Adicionar_Lista = await App.Database.LoadLoadMoreItems2(e.Item as Lista_PV, sql);
                aux = 0;
                ListItemEscolha.ItemsSource = null;
            }
            ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;

        }

        private async void BuscarPorCodigoDeBarras(object sender, EventArgs e)
        {
            var ScannerPage = new ZXingScannerPage();


            ScannerPage.OnScanResult += (result) =>
            {
                // Parar de escanear
                ScannerPage.IsScanning = false;

                Device.BeginInvokeOnMainThread(async () =>
                {
                    //status = true;
                    await Navigation.PopAsync();
                ObservableCollection<Lista_PV> lista_PVs = new ObservableCollection<Lista_PV>();
                    try { 
                    
                        lista_PVs = await App.Database.Get_Item_Pedido_CodBarra(result.Text);
                        await Navigation.PopAsync();
                        Imagens = new ObservableCollection<ImagensSource>();
                        Imagens = await App.Database.Get_Todas_Fotos(lista_PVs[0].codigo_barra);
                        string valor_aux = lista_PVs[0].valor_exibicao;
                        if (lista_PVs[0].PromocaoValida == true)
                        {
                            valor_aux = lista_PVs[0].preco_promocional;
                        }
                        if (lista_PVs.Count() > 0)
                        {
                            

                                Lista_PV pv = new Lista_PV();

                            var detailPage = new DetalheProduto(true, CodCli.Text, App.Pedido.CP_COD, "2", pedCod, cod_vendedor, item_Adicionado_Lista.Count(), lista_PVs[0].codigo_produto, valor_aux, lista_PVs[0].perc_desc, lista_PVs[0].PromocaoValida, CondPag.Text.ToString(), lista_PVs[0].valor_reposicao, lista_PVs[0].unidade_produto, lista_PVs[0].valor_unitario.ToString("F2"))
                            {
                                BindingContext = lista_PVs[0]
                            };
                            ListItemEscolha.SelectedItem = null;
                            await Navigation.PushAsync(detailPage);
                            
                        }
                        else
                        {
                            await DisplayAlert("SwVendas", "Nenhum produto encontrado!", "Ok");
                        }
                    }
                    catch {
                        await DisplayAlert("SwVendas", "Erro ao Scanear Produto!", "Ok");
                        await Navigation.PopAsync();
                    }

                });
            };

            await Navigation.PushAsync(ScannerPage);
        }
        private void pkBusca_SelectedIndexChanged(object sender, EventArgs e)
        {
            var picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                mySearchBar_Item_Escolher.Placeholder = (string)picker.ItemsSource[selectedIndex];
            }
        }

        private void pkGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            var picker = (Picker)sender;
            grupo_Selecionado = (T_GRUPO)picker.SelectedItem;
            

        }

        private void btn_busca_Clicked(object sender, EventArgs e)
        {
            EventArgs a = new EventArgs();
            string picker2 = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            if (picker2 != null && picker2 != "" && mySearchBar_Item_Escolher.Text != "" && mySearchBar_Item_Escolher != null)
            {
                MySearchBar_Item_Escolher_SearchButtonPressed(mySearchBar_Item_Escolher.Text, a);
            }
        }

        private void RefreshView_Refreshing(object sender, EventArgs e)
        {
            EventArgs a = new EventArgs();

            string picker2 = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            if (picker2 != null && picker2 != "" && mySearchBar_Item_Escolher.Text != "" && mySearchBar_Item_Escolher != null)
            {
                MySearchBar_Item_Escolher_SearchButtonPressed(mySearchBar_Item_Escolher.Text, a);
            }
            Thread.Sleep(2000);
            ((RefreshView)sender).IsRefreshing = false;

        }

        private void pkNovidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            EventArgs a = new EventArgs();
            var picker = (Xamarin.Forms.Picker)sender;
            Novidades grupo_Selecionado = (Novidades)picker.SelectedItem;
            if (grupo_Selecionado.Dias == "15 dias")
            {
                Nov_dias = 15;
            }
            else if (grupo_Selecionado.Dias == "30 dias")
            {
                Nov_dias = 30;
            }
            else
            {
                Nov_dias = 0;
            }
            Xamarin.Forms.SearchBar searchBar = new Xamarin.Forms.SearchBar();
            searchBar.Text = ".";
            MySearchBar_Item_Escolher_SearchButtonPressed(searchBar, a);
            pkNovidades.SelectedIndex = 2;
        }
    }
}