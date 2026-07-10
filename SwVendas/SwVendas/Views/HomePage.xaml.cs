using System;
using System.Collections.Generic;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using SwVendas.Views;
using System.Diagnostics;
using System.Net;
using PCLExt.FileStorage.Folders;
using System.IO;

using System.Threading.Tasks;
using System.Net.Http;
using SwVendas.Models_API;
using SwVendas.Models_Exibicao_Controle;
using System.Globalization;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HomePage : ContentPage
    {
        public static string versao = "";

        //AppShell ash = new AppShell();

        public Models_Exibicao_Controle.Opcoes opc = new Models_Exibicao_Controle.Opcoes();
        //////// ALterado dia 26/05/23 junto com linha 76
        //App appUpdt = new App();

        public bool controleLogin = true;
        public List<Lista_PVV> pvvLista;
        bool ctrl = false;
        private static bool _validacaoInicialExecutada = false;
        private static bool _logoutAutomaticoEmAndamento = false;
        public  HomePage()
        {
            InitializeComponent();

            opc = App.Database.Get_OPCOES_Especifica(1);
            
            App.checa_Imagem_Empresa(opc);
            logoCliente.Source = App.img_Empresa;
            //logoCliente.Source = "jpk.png";

            versao = App.Versao;
            lbl_version.Text = versao;
            
                App.t_vendedor = App.Database.GetVendedorNoAsync();
            
            string[] info = App.Database.GetLogin_Retorna_ID_Nome();
            lbl_CodVendedor.Text = info[0] + " - " + info[1];
            App.LoginID = info[0];
            

            if (opc.update_controle != App.UpdateSequencia)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PushModalAsync(new UpdatePage());
                    await App.Update_DB(App.UpdateSequencia);
                    //ash.TravarMenu();
                    //Thread.Sleep(5000);

                    // PARA FAZER UM APDATE BASTA ACRESCENTAR DENTRO DA FUNÇÃO
                    // OS PROCESSOS DESEJADOS E PASSAR O PARÂMETRO +1 PARA
                    // ELE SEJA EXECUTADO UMA ÚNICA VEZ
                    


                    dtp_INI.Date = new DateTime(dtp_INI.Date.Year, dtp_INI.Date.Month, 1);
                    //new Thread(RefreshInicial).Start();

                    Preparo_Inicial();

                    Iniciar_Processo_Transporte();

                    //ash.DestravarMenu();
                    await Navigation.PopModalAsync();
                });
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    dtp_INI.Date = new DateTime(dtp_INI.Date.Year, dtp_INI.Date.Month, 1);
                });
                //new Thread(RefreshInicial).Start();

                //App.Updt_Opcoes();

                Preparo_Inicial();
                
                Iniciar_Processo_Transporte();
            }
            
        }


        private void Preparo_Inicial()
        {
            
            try
            {
                if (opc.ip_ativo.Equals("Y"))
                {
                    App.Modo_server = opc.ip;
                    Label_Empresa();
                }
                
                    
                
            }
            catch (Exception) { }
        }

        private void Iniciar_Processo_Transporte()
        {
            //App.DefinidorConexao();

            Thread.Sleep(1500);

            if (App.ThreadMae_HomePage == false) // INICIANDO THREAD MÃE, PROCESSO DURA TODA A VIDA DO APLICATIVO
            {
                App.ThreadMae_HomePage = true;

                Device.BeginInvokeOnMainThread(async () =>
                {
                    opc = await App.Database.Get_OPCOES_EspecificaAsync(1);

                    if (opc.transporte_tempo != 0)
                    {
                        if (!TransporteDados.ThreadCrtlTrsprt_Iniciado)
                        {
                            new Thread(AcionarAutoTransporte).Start(); // EXECUTA TRANSPORTE AUTOMÁTICO
                        }
                        else
                        {
                            lbl_statusT.Text = "Já há um transporte em andamento."; // ******* DESCLOQUEAR
                        }
                    }
                    else
                    {
                        DateTime dt = new DateTime();
                        DateTime hoje = DateTime.Now;

                        try
                        {
                            dt = Convert.ToDateTime(opc.data_transporte);

                            int ultimo = dt.Day;
                            int ultimoAno = dt.Year;
                            int dia = hoje.Day;

                            if (ultimo == dia && ultimoAno != 1)
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    lbl_statusT.Text = "Transporte automático desligado.";
                                });
                            }
                            else
                            {
                                //TransporteDados.Transporte_Emergencial = true;
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    lbl_statusT.Text = "Transporte diário obrigatório.";
                                    //DisplayAlert("SW Vendas", "ATENÇÃO, MODO EMERGENCIAL.\nNão será possivel enviar pedidos enquanto o primeiro transporte de dados obrigatório não finalizar.", "Ok");
                                });
                                new Thread(AcionarAutoTransporte).Start(); // EXECUTA TRANSPORTE AUTOMÁTICO
                            }
                        }
                        catch (Exception)
                        {
                            //TransporteDados.Transporte_Emergencial = true;
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                lbl_statusT.Text = "Transporte diário obrigatório.";
                                //DisplayAlert("SW Vendas", "ATENÇÃO, MODO EMERGENCIAL.\nNão será possivel enviar pedidos enquanto o primeiro transporte de dados obrigatório não finalizar.", "Ok");
                            });
                            new Thread(AcionarAutoTransporte).Start(); // EXECUTA TRANSPORTE AUTOMÁTICO
                        }
                        
                    }
                    new Thread(Monitoramento_Transporte).Start();
                });
            }
        }

        List<Models_API.T_ESTOQUE> est;

        public async void Monitoramento_Transporte() // FUNCIONAMENTO ATRAVÉS DA THREAD MÃE
        {
            est = await API_Estoque.Get_Estoque_Completo(App.uri_Estoque_Completo);

            opc = App.Database.Get_OPCOES_Especifica(1);

            

            // CONTROLE DE TEMPO DE ESPERA
            int seconds = opc.transporte_tempo;
            int faltam = 0;

            try
            {
                seconds = opc.transporte_tempo;
            }
            catch (Exception) { }
            
            TimeSpan tSpan = new TimeSpan();
            DateTime dtIncrementada = DateTime.Now;
            dtIncrementada = dtIncrementada.AddSeconds(seconds);

            //int contConn = 0;

            while (true)
            {
                Label_Empresa();

                

                opc = App.Database.Get_OPCOES_Especifica(1);

                try
                {
                    if (seconds != opc.transporte_tempo)
                    {
                        seconds = opc.transporte_tempo;
                        dtIncrementada = DateTime.Now;
                        dtIncrementada = dtIncrementada.AddSeconds(seconds);
                    }
                }
                catch (Exception)
                {

                }
                
                Thread.Sleep(8000);
                Label_Empresa();
                if (seconds != 0)
                {
                    App.ctrlTempo = DateTime.Now;

                    tSpan = dtIncrementada - App.ctrlTempo;
                    faltam = tSpan.Minutes;

                    if (App.ctrlTempo > dtIncrementada)
                    {
                        dtIncrementada = dtIncrementada.AddSeconds(seconds);
                        if (!TransporteDados.ThreadCrtlTrsprt_Iniciado)
                        {
                            if (App.Database.GetLogin_Automatico() == true && !TransporteDados.ThreadCrtlTrsprt_Iniciado)
                            {
                                new Thread(AcionarAutoTransporte).Start(); // EXECUTA TRANSPORTE AUTOMÁTICO
                            }
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                lbl_statusT.Text = "Já há um transporte em andamento."; // ******* DESCLOQUEAR
                            });
                        }
                    }
                    else
                    {
                        Thread.Sleep(3000);
                        Label_Empresa();
                        if (!TransporteDados.ThreadCrtlTrsprt_Iniciado)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                if (faltam > 0)
                                {
                                    if (Services.SGE.Eliminador_Promocao_ativo == true)
                                    {
                                        lbl_statusT.Text = "Checando promoções vencidas...";
                                        Services.SGE.Atualização_Estoque_Iniciado = false;
                                    }
                                    else if (Services.SGE.Atualização_Estoque_Iniciado && !Services.SGE.Eliminador_Promocao_ativo)
                                    {
                                        new Thread(MSG).Start();
                                    }
                                    else
                                        lbl_statusT.Text = "Transporte de dados em: " + faltam + " minutos.";
                                }
                                else
                                    lbl_statusT.Text = "Transporte de dados em menos de 1 minuto.";
                            });
                        }
                    }
                }
                else // TRANSPORTE DESLIGADO
                {

                    if (Services.SGE.Eliminador_Promocao_ativo == true && !TransporteDados.ThreadCrtlTrsprt_Iniciado) {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            lbl_statusT.Text = "Checando promoções vencidas...";
                        });
                    }
                    else if (!TransporteDados.ThreadCrtlTrsprt_Iniciado)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            lbl_statusT.Text = "Transporte automático desligado.";
                        });

                        
                       
                    }
                }
            }
        }

        // TESTE DE TRANSPORTE AUTOMÁTICO *************************************
        public void AcionarAutoTransporte()
        {
            
            new Thread(TransporteDados.AtualizarChecagem).Start();
            Thread.Sleep(3000);
            while (TransporteDados.ThreadCrtlTrsprt_ControleInterface == true)
            {
                Thread.Sleep(900);

                Device.BeginInvokeOnMainThread(() =>
                {
                    //TransporteDados.AtualizarCHecagem(); // NÃO RETIRE O COMENTÁRIO

                    lbl_statusT.Text = TransporteDados.Rotulo_Auto + " " + TransporteDados.Percent_Auto; // RETIRE O COMENTÁRIO
                });
            }

            Device.BeginInvokeOnMainThread(() => { lbl_statusT.Text = "Transporte Concluído!"; });

            


            Thread.Sleep(1000);

            if (!Services.SGE.eliminador_Promocao_ativo)
            {
                Device.BeginInvokeOnMainThread(() => { lbl_statusT.Text = "Checando promoções vencidas..."; });
                Services.SGE.Eliminar_Promocoes_Vencidas();
            }

            Services.SGE.AtualizarEstoque_Completo_NoAsync(est);

            Services.SGE.Atualização_Estoque_Iniciado = false;
            Services.SGE.Eliminador_Promocao_ativo = false;

            Device.BeginInvokeOnMainThread(() => { lbl_statusT.Text = "Transporte Concluído!"; });
            //}
        }

        public void MSG()
        {
            while (Services.SGE.Atualização_Estoque_Iniciado)
            {
                Device.BeginInvokeOnMainThread(() => {
                    lbl_statusT.Text = "Atualizando estoque completo: " + Services.SGE.Percentagem;
                });
                Thread.Sleep(1500);
            }
        }
        // ********************************************************************

        public void Label_Empresa()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                //if (App.Modo_server.Equals("swsoftwarex.ddns.net")) { lbl_Empresa.Text = "Software Informática"; }
                //else if (App.Modo_server.Equals("ddnsgrcpm.ddns.net") || App.Modo_server.Equals("pm2022connv2.ddns.net")) { lbl_Empresa.Text = "Ponto Mágico"; }
                //else if (App.Modo_server.Equals("bbcdistx19sw.ddns.net")) { lbl_Empresa.Text = "BBC Distribuidora"; }
                ////else if (App.Modo_server.Equals("jpkdistx21sw160821.ddns.net")) { lbl_Empresa.Text = "JPK"; }
                //else if (App.Modo_server.Equals("focox2020swappforce.ddns.net")) { lbl_Empresa.Text = "Corradi Foco"; }
                //else
                //{
                    try
                    {

                        SERVER svr = await API.API_Server.GetServer(App.uri_Servidor);
                        lbl_Empresa.Text = svr.nomeServidor + " " + svr.nomeBancoDados;

                    }
                    catch (Exception) { }
                //}
            });
        }

        protected override async void OnAppearing()
        {
           
            base.OnAppearing();
            await ValidarVendedorAtivoNaAberturaAsync();
            //await DisplayAlert("SW Vendas", "https://drive.google.com/file/d/1X4la-KA_L8d_ECc9Ao6tXlyju2K68v9S/view?usp=sharing", "Ok");
            string[] info = App.Database.GetLogin_Retorna_ID_Nome();
            lbl_CodVendedor.Text = info[0] + " - " + info[1];
            App.LoginID = info[0];
            Preparo_Inicial();
            TrocarVendas(ctrl, "2000/01/01", DataAcrescida(DateTime.Now).ToString("yyyy/MM/dd 00:00:00"));
            //PegarVendedor();
            
                try
                {
                try
                {
                    Opcoes opc = new Opcoes();
                    opc = App.Database.Get_OPCOES_Especifica(1);
                    RetornoSimples rta = new RetornoSimples();
                    rta= await API.API_Server.GetParametro(App.uri_ParametroSistema + "549");
                    opc.sucata = rta.retorno;
                    App.sucata = rta.retorno;
                    App.Database.Update_Opcoes(opc);
                }
                catch { }
                Models_Exibicao_Controle.RetornoSimples rt = new Models_Exibicao_Controle.RetornoSimples();
                opc = await  App.Database.Get_OPCOES_EspecificaAsync(1);
                if (opc.sucata == "S" || App.sucata == "S")
                    {
                        lbl_saldoSucata.IsVisible = true;
                        lbl_saldoSucata1.IsVisible = true;
                        rt = await API.API_Vendedor.GetSaldoSucata(App.uri_Saldo_Sucata + " /" + info[0]);
                        
                    if (double.TryParse(rt.retorno, out double valor1))
                    {
                        // Formata o valor como moeda (R$) com duas casas decimais
                        string valorFormatado = valor1.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));
                        lbl_saldoSucata.Text = valorFormatado;

                    }
                    else
                    {
                        
                    }
                }
                    rt = await API.API_Vendedor.GetSaldoSucata(App.uri_saldo_financeiro + " /" + info[0]);
                if (double.TryParse(rt.retorno, out double valor2))
                {
                    // Formata o valor como moeda (R$) com duas casas decimais
                    string valorFormatado = valor2.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));
                    lbl_saldoFinanceiro.Text = valorFormatado;

                }
                else
                {

                }
            }
                catch { }
           

        }

        private async void radioButton_NaoEnviado_Clicked(object sender, EventArgs e)
        {
            ctrl = false;
            TrocarVendas(ctrl, "2000/01/01", DataAcrescida(DateTime.Now).ToString("yyyy/MM/dd 00:00:00"));
        }

        private void radioButton_Enviado_Clicked(object sender, EventArgs e)
        {
            ctrl = true;
            TrocarVendas(ctrl, "2000/01/01", DataAcrescida(DateTime.Now).ToString("yyyy/MM/dd 00:00:00"));
        }

        public void TrocarVendas(bool t, string dataIni, string dataFim)
        {
            Device.BeginInvokeOnMainThread(async() =>
            {
                if (t == true) // PARA ENVIADOS
                {
                    radioButton.Source = "unRadioBtn.png";
                    radioButton2.Source = "radioBtn.png";

                    pvvLista = await App.Database.GetPVV_POR_DATA_Async(dataIni, dataFim);
                    CarregarLista(pvvLista);
                    ctrl = false;

                }
                else
                {
                    radioButton.Source = "radioBtn.png";
                    radioButton2.Source = "unRadioBtn.png";

                    pvvLista = await App.Database.GetPVV_NULL_POR_DATA_Async(dataIni, dataFim);
                    CarregarLista(pvvLista);
                    ctrl = true;

                }
            });
        }

        //public void PegarVendedor()
        //{
        //    string[] info = App.Database.GetLogin_Retorna_ID_Nome();

        //    if (info[1] != "--") { App.ThreadCtrl.saida = true; }

            
        //                                // COD            // NOME
        //        lbl_CodVendedor.Text = info[0] + " - " + info[1]; // INFORMAÇÕES VENDEDOR
            

        //    App.LoginID = info[0]; // ID EM MEMÓRIA, PODE SER UTILIZADO EM QUALQUER PARTE DO CÓDIGO
        //}

        // CARREGAMENTO DA LISTA DE PEDIDO
        protected void CarregarLista(List<Lista_PVV> pvvLista)
        {
            ((App)App.Current).ResumeAtTodoId = -1;
            myListView.ItemsSource = pvvLista;
        }

        // AO SELECIONAR UM ITEM DA LISTA - NECESSÁRIO VERIFICAR
        async void OnListItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                await Navigation.PushAsync(new PedidosPage
                {
                    BindingContext = e.SelectedItem as T_PEDIDO_VENDA_VENDEDOR
                });
            }
        }

        

        async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (myListView.SelectedItem != null)
            {
                // COM MODAL
                //var lvpedidoPage = new DetalhePedido();
                //lvpedidoPage.BindingContext = e.SelectedItem as Lista_PVV;
                //myListView.SelectedItem = null;
                //await Navigation.PushModalAsync(lvpedidoPage);

                // SEM MODAL
                await Navigation.PushAsync(new DetalhePedido
                {
                    BindingContext = e.SelectedItem as Lista_PVV
                });

                //App.ThreadCtrl.atualiza = true;
                //new Thread(Refresh).Start();
            }
        }

        // ******* REFRESH POR THREAD (necessário cuidado) ***********************************************
        //void RefreshInicial()
        //{
        //    //while (true)
        //    //{
        //    //    if (App.ThreadCtrl.saida == true) { PegarVendedor(); break; }
        //    //    Thread.Sleep(300);
        //    //}
        //}

        void Refresh()
        {
            while (App.ThreadCtrl.atualiza == true)
            {
                TrocarVendas(false, "2000/01/01", DateTime.Now.ToString("yyyy/MM/dd 00:00:00"));
                Thread.Sleep(1000);
            }
        }
        // ***********************************************************************************************

        private void Pesquisar(object sender, EventArgs e)
        {
            DateTime dtINI = dtp_INI.Date;
            DateTime dtFIM = DataAcrescida(dtp_FIM.Date);

            if (ctrl == true)
                TrocarVendas(false, dtINI.ToString("yyyy/MM/dd 00:00:00"), dtFIM.ToString("yyyy/MM/dd 00:00:00"));
            else
                TrocarVendas(true, dtINI.ToString("yyyy/MM/dd 00:00:00"), dtFIM.ToString("yyyy/MM/dd 00:00:00"));
        }

        // POR CONTA DE NÃO EXIBIR ITEM DA DATA DE HOJE
        private DateTime DataAcrescida(DateTime dt)
        {
            dt = DateTime.Now;
            DateTime dtIncrementado = dt.AddDays(1);

            return dtIncrementado;
        }

        private async void OpcMenu_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Configuracoes());
        }

        private async Task ValidarVendedorAtivoNaAberturaAsync()
        {
            if (_validacaoInicialExecutada || _logoutAutomaticoEmAndamento)
                return;

            _validacaoInicialExecutada = true;

            try
            {
                // Busca login salvo
                var login = await App.Database.GetLoginFIXO_ID_Async(1);

                // Busca vendedor salvo localmente
                List<T_VENDEDOR> vendedoresLocais = await App.Database.GetVendedorAsync();
                T_VENDEDOR vendedorLocal = null;

                if (vendedoresLocais != null && vendedoresLocais.Count > 0)
                {
                    vendedorLocal = vendedoresLocais[0];
                }

                // Se não houver nem login nem vendedor local, não há o que validar aqui
                if (login == null && vendedorLocal == null)
                    return;

                string codVendedorLocal = null;

                if (vendedorLocal != null && !string.IsNullOrWhiteSpace(vendedorLocal.VE_COD))
                {
                    codVendedorLocal = vendedorLocal.VE_COD.Trim();
                }
                else if (login != null && !string.IsNullOrWhiteSpace(login.cod_Ve_FIXO))
                {
                    codVendedorLocal = login.cod_Ve_FIXO.Trim();
                }

                if (string.IsNullOrWhiteSpace(codVendedorLocal))
                    return;

                // Tenta acessar a API
                List<Models_API.T_VENDEDOR> listaVeAPI = null;

                try
                {
                    listaVeAPI = await API.API_Vendedor.GetVendedor(App.uri_Vendedores);
                }
                catch
                {
                    // Se não conseguiu acessar a API, não faz logout
                    return;
                }

                if (listaVeAPI == null || listaVeAPI.Count == 0)
                {
                    // API respondeu sem dados; por segurança, não derruba o login
                    return;
                }

                Models_API.T_VENDEDOR vendedorApi = null;

                foreach (var item in listaVeAPI)
                {
                    if (item != null &&
                        !string.IsNullOrWhiteSpace(item.VE_COD) &&
                        string.Equals(item.VE_COD.Trim(), codVendedorLocal, StringComparison.OrdinalIgnoreCase))
                    {
                        vendedorApi = item;
                        break;
                    }
                }

                // Se não encontrou vendedor na API ou se não está ativo, desloga
                if (vendedorApi == null || vendedorApi.VE_STATUS != "A")
                {
                    await DeslogarAutomaticamentePorBloqueioAsync();
                    return;
                }

                // Se encontrou e está ativo, opcionalmente sincroniza o vendedor local
                if (vendedorLocal != null)
                {
                    vendedorLocal.VE_NOME = vendedorApi.VE_NOME;
                    vendedorLocal.EQ_COD = vendedorApi.EQ_COD;
                    vendedorLocal.TI_COD = vendedorApi.TI_COD;
                    vendedorLocal.VE_COMISSAO = vendedorApi.VE_COMISSÃO;
                    vendedorLocal.VE_PREMIO = vendedorApi.VE_PREMIO;
                    vendedorLocal.VE_ADICIONAL1 = vendedorApi.VE_ADICIONAL1;
                    vendedorLocal.VE_ADICIONAL2 = vendedorApi.VE_ADICIONAL2;
                    vendedorLocal.VE_SENHA = vendedorApi.VE_SENHA;
                    vendedorLocal.TP_COD = vendedorApi.TP_COD;
                    vendedorLocal.VE_STATUS = vendedorApi.VE_STATUS;
                    vendedorLocal.FO_COD = vendedorApi.FO_COD;

                    App.Database.Delete_Vendedor();
                    await App.Database.Insert_Vendedor_Async(vendedorLocal);
                }

                if (login != null)
                {
                    login.status_Login = "A";
                    login.cod_Ve_FIXO = vendedorApi.VE_COD;
                    login.nome_Vendedor_FIXO = vendedorApi.VE_NOME;

                    if (string.IsNullOrWhiteSpace(login.nome_Usuario_FIXO))
                        login.nome_Usuario_FIXO = vendedorApi.VE_NOME;

                    await App.Database.Update_LoginFIXO_Async(login);
                }
            }
            catch
            {
                // Em caso de erro inesperado, não derruba o app nem desloga automaticamente
            }
        }
        private async Task DeslogarAutomaticamentePorBloqueioAsync()
        {
            if (_logoutAutomaticoEmAndamento)
                return;

            _logoutAutomaticoEmAndamento = true;

            try
            {
                App.Database.Delete_Logado();
                App.Database.Delete_Vendedor();

                Device.BeginInvokeOnMainThread(async () =>
                {
                    try
                    {
                        if (Shell.Current is AppShell shell)
                        {
                            shell.TravarMenu();
                        }

                        await DisplayAlert("SwVendas",
                            "Seu acesso foi desativado ou bloqueado. Será necessário realizar novo login.",
                            "Ok");

                        if (Navigation.ModalStack == null || Navigation.ModalStack.Count == 0)
                        {
                            await Navigation.PushModalAsync(new LoginPage());
                        }
                    }
                    catch
                    {
                    }
                });
            }
            finally
            {
                _logoutAutomaticoEmAndamento = false;
            }
        }



    }






}