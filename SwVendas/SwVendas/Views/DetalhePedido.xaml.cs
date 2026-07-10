using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.IO;
using Xamarin.Essentials;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]

    public partial class DetalhePedido : ContentPage
    {
        string pv_cod = "";
        T_PEDIDO_VENDA_VENDEDOR pvv = new T_PEDIDO_VENDA_VENDEDOR();
        T_PEDIDO_VENDA pv = new T_PEDIDO_VENDA();
        LOGADO logado = new LOGADO();
        T_VENDEDOR_PS VP2 = new T_VENDEDOR_PS();
        private bool checagemReenvio = false;

        public DetalhePedido()
        {
            InitializeComponent();

            try
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    pv_cod = lbl_PV_COD.Text;

                    logado = await App.Database.GetLoginFIXO_ID_Async(1);
                    pvv = await App.Database.GetPVV_EspecificoAsync(pv_cod);

                    if (!(pvv.PV_STATUS == null || pvv.PV_STATUS.Equals("")) || !(pvv.PV_COD_SERVIDOR == null || pvv.PV_COD_SERVIDOR.Equals("") || pvv.PV_COD_SERVIDOR.Equals("null") || pvv.PV_COD_SERVIDOR.Equals("Null"))) 
                    { 
                        btn_Enviar.Text = "Reenviar"; 
                        checagemReenvio = true; 
                    }
                    // RECARREGANDO INFORMAÇÕES DA TELA (BINDING AS VEZES MOSTRA UM VALOR ANTERIOR AOS PROCESSOS REALIZADOS ABAIXO AO SAIR E ENTRAR NA TELA)
                    string atualizacaoValorFinal = "";
                    decimal atualizacaoVlrVenda = await App.Database.Get_PrecoTotal_IPVV(pv_cod);
                    atualizacaoValorFinal = await App.cultInfo(atualizacaoVlrVenda);


                    if (!txt_valorTotal.Text.Equals(atualizacaoValorFinal))
                    {
                        //await DisplayAlert("SwVendas", "Havia um erro de duplicidade de itens neste pedido e o valor final foi corrigido de " + txt_valorTotal.Text + " para " + novoValorFinal + ".", "Ok");
                        txt_valorTotal.Text = atualizacaoValorFinal;
                    }

                    // ELIMINANDO ITENS REPETIDOS --------------------------------------------------------------------------
                    List<T_ITEM_PEDIDO_VENDA_VENDEDOR> ipvvLista = new List<T_ITEM_PEDIDO_VENDA_VENDEDOR>();

                    ipvvLista = await App.Database.Get_IPVV_Atual_Async(pv_cod);

                    int maiorIpItem = 0;

                    ipvvLista = ipvvLista.OrderBy(ipv => ipv.PR_COD).ToList(); // PARA PEGAR ITENS REPETIDOS

                    string itemAnterior = "";
                    List<T_ITEM_PEDIDO_VENDA_VENDEDOR> itensRepetidos = new List<T_ITEM_PEDIDO_VENDA_VENDEDOR>();

                    foreach (var item in ipvvLista)
                    {
                        if (item.PR_COD.Equals(itemAnterior))
                        {
                            itensRepetidos.Add(item);
                        }

                        if (maiorIpItem < item.IP_ITEM)
                        {
                            maiorIpItem = item.IP_ITEM;
                        }

                        itemAnterior = item.PR_COD;
                    }

                    foreach (var itemRepetido in itensRepetidos)
                    {
                        ipvvLista.Remove(itemRepetido);
                        await App.Database.Delete_ItemVenda_Async(itemRepetido);
                    }

                    if (itensRepetidos.Count() > 0 || maiorIpItem != ipvvLista.Count()) // SE MAIOR QUE 0 É PORQUE PRECISA REORDENAR
                    {
                        string novoValorFinal = "";

                        ipvvLista = ipvvLista.OrderBy(ipv => ipv.IP_ITEM).ToList(); // VOLTANDO ORDENAÇÃO ORIGINAL

                        foreach (var item in ipvvLista)
                        {
                            item.IP_ITEM = item.IP_ITEM * -1;
                            await App.Database.Update_IPVV_IPItem_Async(item);
                        }

                        int i = 0;

                        foreach (var item in ipvvLista)
                        {
                            ipvvLista[i].IP_ITEM = i + 1;

                            await App.Database.Update_IPVV_IPItem_Async(ipvvLista[i]);

                            i++;
                        }

                        // RECARREGANDO INFORMAÇÕES DA TELA
                        decimal vlrVenda = (decimal)await App.Database.Get_PrecoTotal_IPVV(pv_cod);
                        novoValorFinal = await App.cultInfo(vlrVenda);

                        if (!txt_valorTotal.Text.Equals(novoValorFinal))
                        {
                            await DisplayAlert("SwVendas", "Havia um erro de duplicidade de itens neste pedido e o valor final foi corrigido de " + txt_valorTotal.Text + " para " + novoValorFinal + ".", "Ok");
                            txt_valorTotal.Text = novoValorFinal;
                        }


                    }
                    
                    pvv = await App.Database.GetPVV_EspecificoAsync(pv_cod);

                    DateTime dtPedido = Convert.ToDateTime(pvv.PV_DATA);
                    DateTime dtNow = DateTime.Now;

                    Double h = dtNow.Subtract(dtPedido).TotalHours;

                    if (h >= 168 && pvv.PV_STATUS != "E")
                    {
                        var result = await this.DisplayAlert("SwVendas", "Este pedido já tem mais de 7 dias e está vencido. \nVocê gostaria de renová-lo?", "Sim", "Não");
                        if (result)
                        {
                            //pvv.PV_DATA = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"); // usar o esquema de pegar data na internet
                            pvv.PV_DATA = DateTime.Now.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff"); // usar o esquema de pegar data na internet

                            try
                            {
                                App.Database.Update_PVV(pvv);
                                DateTime d = Convert.ToDateTime(pvv.PV_DATA);
                                lbl_dataEmiss.Text = d.ToString("dd-MM-yyyy");
                                await this.DisplayAlert("SwVendas", "Pedido renovado com sucesso!", "Ok");
                            }
                            catch (Exception)
                            {

                            }
                        }
                    }
                    if (checagemReenvio) // PARA RESOLVER PROBLEMA DE PEDIDOS QUE PEGAM CÓD DO SERVIDOR MAS TEM FALHA NO ENVIO
                    {
                        //lbl_statusT.Text = "Fazendo tentativa de reenvio...";
                        string dataIni = "";
                        string dataFim = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                        List<ConsultaPedidoVendaNoServidor> cpvs = new List<ConsultaPedidoVendaNoServidor>();
                        List<T_PEDIDO_VENDA_VENDEDOR> pvvLista = await App.Database.GetPVVAsync();
                        T_PEDIDO_VENDA_VENDEDOR pvvAlvo = new T_PEDIDO_VENDA_VENDEDOR();

                        string confirma_SRV_Cod = "", confirma_CL_Cod = "";
                        bool reset = true;

                        foreach (var pvvLocal in pvvLista)
                        {
                            if (pv_cod == pvvLocal.PV_COD && pvvLocal.PV_COD_SERVIDOR != "")
                            {
                                confirma_SRV_Cod = pvvLocal.PV_COD_SERVIDOR;
                                confirma_CL_Cod = pvvLocal.CL_COD;
                                pvvAlvo = pvvLocal;
                                //DECREMENTANDO 1 DIA EM UMA DATA
                                dataIni = Convert.ToDateTime(pvvLocal.PV_DATA).Subtract(TimeSpan.FromDays(1)).ToString("yyyy-MM-dd");

                                break;
                            }
                        }

                        string codVendedor = await App.Database.GetLogin_Retorna_ID();
                        string LINK = App.uri_ConsultaPedidosNoServicor + codVendedor + "/" + dataIni + "/" + dataFim;

                        cpvs = await API_Pedido_Venda.GetConsultaPedidoVendaNoServidor(LINK);

                        foreach (var pvvServer in cpvs)
                        {
                            if (confirma_SRV_Cod == pvvServer.PV_COD && confirma_CL_Cod == pvvServer.CL_COD)
                            {
                                reset = false;
                                break;
                            }
                        }

                        // RESET PEDIDO
                        if (reset)
                        {
                            //lbl_statusT.Text = "Reenvio autorizado!";

                            pvvAlvo.PV_COD_SERVIDOR = "";
                            pvvAlvo.PV_STATUS = "";
                            pvv.PV_COD_SERVIDOR = "";
                            pvv.PV_STATUS = "";
                            await App.Database.Update_PVV_Async(pvvAlvo);
                        }
                        else
                        {
                            btn_Enviar.IsEnabled = false;
                            btn_Enviar.IsVisible = false;
                        }

                        string stop = "";
                    }
                    
                });

            }
            catch (Exception) { }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // Reset the 'resume' id, since we just want to re-start here
            ((App)App.Current).ResumeAtTodoId = -1;


            
        }

        async void OnDismissButtonClicked(object sender, EventArgs e)
        {
            //App.ThreadCtrl.atualiza = false; // MATANDO A THREAD "REFRESH" EM HOMEPAGE
            await Navigation.PopAsync();
        }
        protected override bool OnBackButtonPressed()
        {


            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PopAsync();
            });


            return true;
        }
        async void OnEnviarButtonClicked(object sender, EventArgs e)
        {
            try
            {
                btn_Enviar.IsEnabled = false;

                //if (checagemReenvio) // PARA RESOLVER PROBLEMA DE PEDIDOS QUE PEGAM CÓD DO SERVIDOR MAS TEM FALHA NO ENVIO
                //{
                //    lbl_statusT.Text = "Fazendo tentativa de reenvio...";
                //    string dataIni = "";
                //    string dataFim = DateTime.Now.AddDays(1).ToString("yyyy/MM/dd");
                //    List<ConsultaPedidoVendaNoServidor> cpvs = new List<ConsultaPedidoVendaNoServidor>();
                //    List<T_PEDIDO_VENDA_VENDEDOR> pvvLista = await App.Database.GetPVVAsync();
                //    T_PEDIDO_VENDA_VENDEDOR pvvAlvo = new T_PEDIDO_VENDA_VENDEDOR();

                //    string confirma_SRV_Cod = "", confirma_CL_Cod = "";
                //    bool reset = true;

                //    foreach (var pvvLocal in pvvLista)
                //    {
                //        if (pv_cod == pvvLocal.PV_COD && pvvLocal.PV_COD_SERVIDOR != "")
                //        {
                //            confirma_SRV_Cod = pvvLocal.PV_COD_SERVIDOR;
                //            confirma_CL_Cod = pvvLocal.CL_COD;
                //            pvvAlvo = pvvLocal;
                //            //DECREMENTANDO 1 DIA EM UMA DATA
                //            dataIni = Convert.ToDateTime(pvvLocal.PV_DATA).Subtract(TimeSpan.FromDays(1)).ToString("yyyy/MM/dd");

                //            break;
                //        }
                //    }

                //    string codVendedor = await App.Database.GetLogin_Retorna_ID();
                //    string LINK = App.uri_ConsultaPedidosNoServicor + codVendedor  + "/" + dataIni + "/" + dataFim;

                //    cpvs = await API_Pedido_Venda.GetConsultaPedidoVendaNoServidor(LINK);

                //    foreach (var pvvServer in cpvs)
                //    {
                //        if(confirma_SRV_Cod == pvvServer.PV_COD && confirma_CL_Cod == pvvServer.CL_COD)
                //        {
                //            reset = false;
                //            break;
                //        }
                //    }

                //    // RESET PEDIDO
                //    if (reset)
                //    {
                //        lbl_statusT.Text = "Reenvio autorizado!";

                //        pvvAlvo.PV_COD_SERVIDOR = "";
                //        pvvAlvo.PV_STATUS = "";
                //        pvv.PV_COD_SERVIDOR = "";
                //        pvv.PV_STATUS = "";
                //        await App.Database.Update_PVV_Async(pvvAlvo);
                //    }

                //    string stop = "";
                //}

                //if (pvv.PV_STATUS == null)
                //{
                List<T_ITEM_PEDIDO_VENDA_VENDEDOR> ipvv = await App.Database.Get_IPVV_Atual_Async(pv_cod);

                int controleEnvioPorEstoque = await ChecarEstoque(ipvv);
                VP2 = await App.Database.Get_VendedorPS_Especifico_Async(App.LoginID, "4");
                if (VP2 == null) { VP2 = await App.Database.Get_VendedorPS_Especifico_Async("*", "4"); }

                // RESTAURA A ESTRUTURA DO OBJETO PARA EVITAR ERRO FATAL
                if (VP2 == null) { VP2 = new T_VENDEDOR_PS(); }

                if (controleEnvioPorEstoque == 1  | VP2.VP_VALOR == "S")
                    
                {
                    List<ItemPedidoVenda> ipv = new List<ItemPedidoVenda>();

                    pv = new T_PEDIDO_VENDA();

                    T_SEQUENCIA_AUTOMATICA seqauto = new T_SEQUENCIA_AUTOMATICA();

                    if (pvv.PV_COD_SERVIDOR == null || pvv.PV_COD_SERVIDOR.Equals("") || pvv.PV_COD_SERVIDOR.Equals("null") || pvv.PV_COD_SERVIDOR.Equals("Null"))
                    {
                        lbl_statusT.Text = "Solicitando código ao servidor.";
                        seqauto = await API_SequenciaAutomatica.GetSeqAuto(App.uri_SequenciaAutomatica);
                    }
                    else
                    {
                        seqauto.SA_NUMERO = pvv.PV_COD_SERVIDOR;

                        
                    }

                    // SE CONSEGUIU COM SUCESSO UM CÓDIGO DO SERVIDOR
                    if (App.StatusCode >= 200 && App.StatusCode <= 207 || seqauto != null)
                    {
                        lbl_statusT.Text = "Código do pedido recebido: " + seqauto.SA_NUMERO;
                        Thread.Sleep(2000);

                        App.StatusCode = 0;

                        pv.TV_COD = pvv.TV_COD;
                        pv.PV_COD = seqauto.SA_NUMERO;

                        DateTime dtPVV = Convert.ToDateTime(pvv.PV_DATA);
                        pv.PV_DATA = dtPVV.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");

                        pv.CL_COD = pvv.CL_COD;
                        pv.VE_COD = pvv.VE_COD;
                        pv.CP_COD = pvv.CP_COD; // VER COM O MÁRIO QUAIS VALORES SÃO ACEITOS
                        pv.PV_PERC_DESC = null;
                        pv.PV_VLR_DESC = null;
                        pv.FP_COD = pvv.FP_COD;
                        pv.CC_NUM = null;
                        pv.PV_OBS = pvv.PV_OBS;
                        pv.PV_STATUS = null;
                        pv.VE_COD_CONF = null;
                        pv.PV_QTD_VOLUME = null;
                        pv.PV_DESC_VOLUME = null;
                        pv.PV_NOM_CLIENTE = null;
                        pv.PV_FRETE_POR_CONTA = pvv.PV_FRETE_POR_CONTA;
                        pv.PV_VLR_FRETE = null;
                        pv.VE_COD_AUX = null;
                        pv.PV_DAT_ENVIO = null; // DateTime.Now;
                        pv.NA_COD = pvv.NA_COD;
                        pv.IT_COD = null;
                        pv.PV_COD_RASTREIO = null;

                        foreach (var item in ipvv)
                        {
                            ipv.Add(new ItemPedidoVenda
                            {
                                TV_COD = item.TV_COD,
                                PV_COD = seqauto.SA_NUMERO,
                                PR_COD = item.PR_COD,
                                IP_ITEM = item.IP_ITEM,
                                UN_COD = item.UN_COD,
                                IP_QTD_PEDIDA = item.IP_QTD_PEDIDA,
                                IP_QTD_ATENDIDA = item.IP_QTD_ATENDIDA,
                                IP_VLR_UNIT = item.IP_VLR_UNIT,
                                IP_PERC_DESC = item.IP_PERC_DESC,
                                IP_VLR_DESC = item.IP_VLR_DESC,
                                IP_QTD_CONFERIDA = item.IP_QTD_CONFERIDA,
                                PR_COD_KIT = item.PR_COD_KIT
                            });
                        }

                        try
                        {
                            await App.Database.Insert_PV_Async2(pv);
                        }
                        catch (Exception)
                        {
                            
                        }

                        try
                        {
                            // UPDATE CLIENTE - SE NECESSÁRIO
                            String COD = pv.CL_COD;

                            string cd = COD[0].ToString(); // PEGA O 1º CARACTERE

                            try
                            {
                                if (cd.Equals("#")) // CÓDIGO Get001cli
                                {
                                    T_CLIENTE cli = new T_CLIENTE();
                                    cli = await App.Database.GetCliente_EspecificoAsync(pv.CL_COD);
                                    T_CONTATO_CLIENTE cttcli = new T_CONTATO_CLIENTE();
                                    cttcli = await App.Database.GetContatoCliente_EspecificoAsync(pv.CL_COD);

                                    string oldCodCli = cli.CL_COD;

                                    App.LinkSqCli = "" + cli.CL_CGC + "/" + cli.CL_RAZ_SOCIAL + "/" + cttcli.CC_NOME + "/" + cttcli.CC_TEL + "/" + cttcli.CC_EMAIL + "/" + pv.VE_COD;


                                    T_SEQUENCIA_AUTOMATICA seqautoCli = new T_SEQUENCIA_AUTOMATICA();
                                    lbl_statusT.Text = "Buscando código novo cliente...";
                                    seqautoCli = await API_SequenciaAutomatica.GetSeqAuto(App.uri_SequenciaAutomaticaCliente);

                                    if (App.StatusCode >= 200 && App.StatusCode <= 207)
                                    {
                                        lbl_statusT.Text = "Código de novo cliente recebido: " + seqautoCli.SA_NUMERO;
                                        Thread.Sleep(2000);
                                        // COD DO API
                                        cli.CL_COD = seqautoCli.SA_NUMERO;
                                        cttcli.CL_COD = seqautoCli.SA_NUMERO;
                                        pv.CL_COD = seqautoCli.SA_NUMERO;
                                        pvv.CL_COD = seqautoCli.SA_NUMERO;

                                        await App.Database.Update_Cliente_Async(cli, oldCodCli);
                                        await App.Database.Update_ContatoCliente_Async(cttcli, oldCodCli);
                                        await App.Database.Update_PV_Async(pv);
                                        await App.Database.Update_PVV_Async(pvv);

                                        lbl_statusT.Text = "Base de dados atualizada.";
                                        Thread.Sleep(2000);
                                    }
                                    App.StatusCode = 0;
                                }

                                
                                pv.PV_DAT_ENVIO = DateTime.Now.ToString("yyyy-MM-dd'T'HH':'mm':'ss.fff");
                                lbl_statusT.Text = "Enviando pedido...";

                                bool autorizaNovoCod = await API_Pedido_Venda.Enviar_Pedido(App.uri_Envio_PedidosVendas, pv);

                                

                                if (App.StatusCode >= 200 && App.StatusCode <= 207)
                                {
                                    lbl_statusT.Text = "Pedido enviado.";
                                    Thread.Sleep(2000);
                                    App.StatusCode = 0;
                                    lbl_statusT.Text = "Enviando itens do pedido...";
                                    await API_Pedido_Venda.Enviar_Itens_Pedido(App.uri_Envio_ItemPedidoVendas, ipv);
                                    if (App.StatusCode >= 200 && App.StatusCode <= 207)
                                    {
                                        lbl_statusT.Text = "Itens do pedido enviados.";
                                        Thread.Sleep(2000);
                                        try
                                        {
                                            pvv.PV_COD_SERVIDOR = seqauto.SA_NUMERO;
                                            pvv.PV_STATUS = "E";

                                            await App.Database.Update_PV_Async(pv);
                                            await App.Database.Update_PVV_Async(pvv);
                                            lbl_statusT.Text = "Base de dados atualizada.";

                                            // LOG -----------------------------------------
                                            new Thread(SendLog).Start();

                                            Thread.Sleep(2000);

                                            App.StatusCode = 0;
                                        }
                                        catch (Exception)
                                        {
                                            await DisplayAlert("SwVendas", "Erro ao incluir código de venda externo em venda local.", "Ok");
                                            btn_Enviar.IsEnabled = true;
                                        }
                                    }
                                    else
                                    {
                                        await DisplayAlert("SwVendas", "Erro ao tentar enviar os itens do pedido. \nCÓDIGO ERRO: " + App.StatusCode + "", "Ok");
                                    }

                                   
                                    string link = App.uri_Envio_SinalImpressao + pv.TV_COD + "/" + pv.PV_COD;
                                    //await API_Pedido_Venda.Enviar_Sinal_Impressao(link);
                                    
                                }
                                else
                                {
                                    await DisplayAlert("SwVendas", "Erro ao tentar enviar, o pedido " + pv.PV_COD + " já existe no servidor.", "Ok");
                                }
                            }
                            catch (Exception)
                            {
                                await DisplayAlert("SwVendas", "Falha ao enviar o pedido para a empresa.", "Ok");
                                btn_Enviar.IsEnabled = true;
                            }

                            if (App.StatusCode >= 200 && App.StatusCode <= 207)
                            {
                                lbl_statusT.Text = "Pedido enviado com sucesso.";
                                await DisplayAlert("SwVendas", "Pedido " + pv_cod + " enviado com sucesso!", "Ok");
                                btn_Enviar.IsEnabled = true;
                            }
                        }
                        catch (Exception)
                        {
                            await DisplayAlert("SwVendas", "Falha ao tentar buscar o novo cliente. \nCÓDIGO ERRO: Get001cli", "Ok");
                            btn_Enviar.IsEnabled = true;
                        }
                    }
                    else
                    {
                        await DisplayAlert("SwVendas", "O pedido não pode ser enviado pois o servidor não retornou um código de venda. \nCÓDIGO ERRO: " + App.StatusCode + "", "Ok");
                    }

                    
                }else if(controleEnvioPorEstoque == 0)
                {
                    await DisplayAlert("SwVendas", "Um ou mais produtos ficou sem estoque e não pode ser enviado. \nPor favor, verifique no pedido qual é o produto e entre em contato com seu cliente para discutir uma solução.", "Ok");

                    var result = await this.DisplayAlert("SwVendas", "Você gostaria de editar o pedido agora", "Sim", "Não");
                    if (result)
                    {
                        EditarPedidoAtual();
                    }
                }
                else
                {
                    await DisplayAlert("SwVendas", "Falha ao tentar enviar pedido, verifique a sua conexão!.", "Ok");
                }
            }
            catch (Exception)
            {
                await DisplayAlert("SwVendas", "O pedido não pôde ser enviado, verifique sua conexão!", "Ok");
                btn_Enviar.IsEnabled = true;
            }

            App.ThreadCtrl.atualiza = false; // MATANDO A THREAD "REFRESH" EM HOMEPAGE
            await Navigation.PopAsync();
        }

        private void SendLog()
        {
            // LOG -----------------------------------------
            Models_Exibicao_Controle.Opcoes opcs = new Models_Exibicao_Controle.Opcoes();
            opcs = App.Database.Get_OPCOES_Especifica(1);
            Services.SGE.LogSys(false, opcs, "PEDIDOS ENVIADOS", pv.VE_COD, pv_cod, pv.PV_COD, pv.PV_DATA, pv.PV_DAT_ENVIO, pv.PV_DAT_ENVIO, "Envio automático.");
        }

        // UPDATE PEDIDOS 10:08 25/06/19
        private async void EditarPedido(object sender, EventArgs e)
        {
            EditarPedidoAtual();
        }

        private void EditarPedidoAtual()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                App.EditarPedido = true;
                App.Cod_Pedido = lbl_PV_COD.Text;
                await Navigation.PushAsync(new PedidosPage());
            });
        }

        private async void Btn_Deletar_Clicked(object sender, EventArgs e) // Dlt001pv
        {
            var result = await DisplayAlert("SwVendas", "Tem certeza de que deseja deletar o pedido?", "Sim", "Não");
            if (result)
            {
                App.EditarPedido = false;

                pv_cod = lbl_PV_COD.Text;
                T_PEDIDO_VENDA_VENDEDOR pvv = await App.Database.GetPVV_EspecificoAsync(pv_cod);
                if (pvv.PV_STATUS == null)
                {
                    try
                    {
                        List<T_ITEM_PEDIDO_VENDA_VENDEDOR> ipvv = await App.Database.Get_IPVV_Atual_Async(pv_cod);

                        await App.Database.Delete_PVVAsync(pvv);

                        for (int i = 0; i < ipvv.Count; i++)
                        {
                            App.Database.Delete_ItemVenda(ipvv[i]);
                        }

                        await DisplayAlert("SwVendas", "Pedido deletado com sucesso!", "Ok");
                        await Navigation.PopAsync();
                    }
                    catch (Exception)
                    {
                        await DisplayAlert("SwVendas", "Erro ao deletar pedido! \nCÓDIGO ERRO: Dlt001pv", "Ok");
                    }
                }
                else
                {
                    await DisplayAlert("SwVendas", "Pedido que já foram enviados não podem ser deletados.", "Ok");
                }
            }
        }

        private async void VisualizarRelatorio_Clicked(object sender, EventArgs e)
        {
            T_VENDEDOR vdd = await App.Database.GetVendedor_EspecificoAsync(pvv.VE_COD);

            string titulo = "";

           ObservableCollection<Lista_PV> ipv = await App.Database.Get_Info_Item_Pedido(pvv.PV_COD);

            titulo = "Orçamento Pedido " + App.EmpresaCompilada + "\n\nVendedor: " + vdd.VE_NOME + "\nCód: " + pvv.VE_COD;

            //string stop = "";

            Services.SGE.PDF(titulo, ipv, pvv.PV_COD);
        }

        private async Task<int> ChecarEstoque(List<T_ITEM_PEDIDO_VENDA_VENDEDOR> ipvv)
        {
            int controle = 1;
            List<Models_API.T_ESTOQUE> est;
            List<T_ITEM_PEDIDO_VENDA_VENDEDOR> ipvv_SemEstoque = new List<T_ITEM_PEDIDO_VENDA_VENDEDOR>();
            List <T_PRODUTO> pr = App.Database.GetProdutos_NoAsync();

            try
            {
                est = await API_Estoque.Get_Estoque_Completo(App.uri_Estoque_Completo);
            }
            catch (Exception) { est = null; }

            if (est != null)
            {
                foreach (var item in ipvv)
                {
                    List<Models_API.T_ESTOQUE> filtrado = est.Where(x => x.PR_COD.Equals(item.PR_COD)).ToList();
                    List<T_PRODUTO> prFiltrado = pr.Where(y => y.PR_COD.Equals(item.PR_COD)).ToList();

                    if (filtrado.Count() != 0)
                    {
                        prFiltrado[0].DATA_ESTOQUE = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                        prFiltrado[0].VD_QTD_EST = filtrado[0].VD_QTD_EST;

                        await App.Database.Update_ProdutoAsync(prFiltrado[0]);

                        if (Convert.ToDouble(filtrado[0].VD_QTD_EST) < 0)
                        {
                            controle = 0;
                        }
                    }
                }
            }
            else if(est == null || est.Count() == 0)
            {
                controle = 2; // não foi possível conectar
            }

            if (controle == 0)
            {
                controle = 1; return 0;
            }
            else if(controle == 1)
            {
                controle = 1; return 1;
            }
            else
            {
                controle = 1; return 2;
            }
        }

        private async void EnviarRelatorio_Clicked(object sender, EventArgs e)
        {
            if (pvv.PV_STATUS == "E")
            {
                lbl_statusT.Text = "Enviando Email...";
                bool var = await API_Pedido_Venda.Enviar_Email(App.uri_envio_Relatorio_email+ "2/" + lbl_cod_serv.Text);
                if (var == true)
                {
                    await DisplayAlert("SwVendas", "Pedido " + lbl_cod_serv.Text + " enviado com sucesso!", "Ok");
                    lbl_statusT.Text = "";
                }
                else
                {
                    await DisplayAlert("SwVendas", "ERRO! ao enviar Pedido " + lbl_cod_serv.Text + "!", "Ok");
                    lbl_statusT.Text = "";
                }
            }
        }
        private async void BaixarRelatorio_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (pvv.PV_STATUS != "E")
                    return;

                lbl_statusT.Text = "Baixando relatório...";

                // Monta a URI no mesmo padrão que você usa no e-mail
                // Ex.: App.uri_buscar_Relatorio_pdf + "2/" + lbl_cod_serv.Text
                var uri = App.uri_buscar_Relatorio + "2/" + lbl_cod_serv.Text;

                byte[] pdf = await API_Pedido_Venda.BuscarRelatorio(uri);

                if (pdf == null || pdf.Length == 0)
                {
                    await DisplayAlert("SwVendas", $"ERRO! ao baixar PDF do Pedido {lbl_cod_serv.Text}!", "Ok");
                    lbl_statusT.Text = "";
                    return;
                }

                // Salva temporariamente no diretório de cache do app
                string fileName = $"Pedido_{lbl_cod_serv.Text}.pdf";
                string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                // Garante sobrescrita
                if (File.Exists(filePath))
                    File.Delete(filePath);

                File.WriteAllBytes(filePath, pdf);

                lbl_statusT.Text = "";

                // Abre o compartilhamento do Android (WhatsApp, Email, etc.)
                await Share.RequestAsync(new ShareFileRequest
                {
                    Title = "Compartilhar relatório",
                    File = new ShareFile(filePath, "application/pdf")
                });
            }
            catch (Exception ex)
            {
                lbl_statusT.Text = "";
                await DisplayAlert("SwVendas", "ERRO ao baixar/compartilhar o relatório: " + ex.Message, "Ok");
            }
        }
    }
}