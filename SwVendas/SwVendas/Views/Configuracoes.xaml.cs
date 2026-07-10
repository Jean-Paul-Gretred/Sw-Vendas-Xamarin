using SwVendas.Models_Exibicao_Controle;
using SwVendas.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Configuracoes : ContentPage
    {
        private Models_Exibicao_Controle.Opcoes opc = new Models_Exibicao_Controle.Opcoes();
        List<T_ATUALIZACAO_TABELA> gruposAtt = new List<T_ATUALIZACAO_TABELA>();
        public Configuracoes()
        {
            InitializeComponent();

            Device.BeginInvokeOnMainThread(async () =>
            {
                opc = App.Database.Get_OPCOES_Especifica(1);

                if (opc.ip_ativo == "Y")
                {
                    btn_ip_ativo.IsToggled = true;
                }
                else
                {
                    btn_ip_ativo.IsToggled = false;
                }

                if (opc.ip != null)
                {
                    string parteIP = "";
                    int contaPonto = 0;
                    foreach (var charIP in opc.ip)
                    {
                        if (charIP != '.')
                        {
                            parteIP += charIP;
                        }
                        else
                        {
                            contaPonto++;
                            if (contaPonto == 1)
                            {
                                lbl_ip_01.Text = parteIP;
                                parteIP = "";
                            }
                            else if (contaPonto == 2)
                            {
                                lbl_ip_02.Text = parteIP;
                                parteIP = "";
                            }
                            else if (contaPonto == 3)
                            {
                                lbl_ip_03.Text = parteIP;
                                parteIP = "";
                            }
                        }
                    }

                    lbl_ip_04.Text = parteIP;
                    parteIP = "";
                }
                if(opc.estq_zerado == "s")
                {
                    check_estoque.IsChecked = true;
                }

                if (opc.transporte_tempo == 0) { lbl_Tempo.Text = "Desligado"; }
                else if (opc.transporte_tempo == 360) { lbl_Tempo.Text = "5 Minutos"; }
                else if (opc.transporte_tempo == 660) { lbl_Tempo.Text = "10 Minutos"; }
                else { lbl_Tempo.Text = "15 Minutos"; }

                if (btn_ip_ativo.IsToggled)
                {
                    lbl_ip_01.IsEnabled = true;
                    lbl_ip_02.IsEnabled = true;
                    lbl_ip_03.IsEnabled = true;
                    lbl_ip_04.IsEnabled = true;
                    btn_salvar.IsEnabled = true;
                }
                else
                {
                    lbl_ip_01.IsEnabled = false;
                    lbl_ip_02.IsEnabled = false;
                    lbl_ip_03.IsEnabled = false;
                    lbl_ip_04.IsEnabled = false;
                    btn_salvar.IsEnabled = false;
                }

                if (App.EmpresaCompilada.Equals("Montmor"))
                {
                    swt_ProdutoInterno.IsToggled = true;
                    App.Pr_sai_tab_ext = "N";
                }
                else {
                    swt_ProdutoInterno.IsToggled = false;
                    App.Pr_sai_tab_ext = "S";
                }
                try
                {
                    gruposAtt = await App.Database.Get_Atualizacao_Tabelas();
                    T_ATUALIZACAO_TABELA aux = new T_ATUALIZACAO_TABELA();
                    aux.tabela = "T_FOTO_PRODUTOS";
                    gruposAtt.Add(aux);
                    gruposAtt.RemoveAll(item => item.tabela == "T_PR_SAI_TAB_EXT");
                    pkAtt.ItemsSource = gruposAtt;
                }
                catch {
                    

                }
            });
        }

        private void Decrementar_Tempo(object sender, EventArgs e)
        {
            if (opc.transporte_tempo == 960) { Update(660, "10 Minutos"); }
            else if (opc.transporte_tempo == 660) { Update(360, "5 Minutos"); }
            //else { Update(0, "Desligado"); }
        }

        private void Acrecentar_Tempo(object sender, EventArgs e)
        {
            if (opc.transporte_tempo == 0) { Update(360, "5 Minutos"); }
            else if (opc.transporte_tempo == 360) { Update(660, "10 Minutos"); }
            else { Update(960, "15 Minutos"); }
        }

        private void Update(int tempo, string tempoExibicao)
        {
            opc.transporte_tempo = tempo;
            lbl_Tempo.Text = tempoExibicao;
            App.Database.Update_Opcoes(opc);
        }

        private void Info_Tempo(object sender, EventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("SwVendas", "Ajuste de tempo do Transporte Automático \n\n O tempo de transporte pode ser ajustado para 2, 5, 10 e 15 minutos, se quiser desligar o transpote automático, basta clicar no botao com o sinal de \"menos\" ( - ) até que apareça a palavra \"Desligado\"", "Ok");
            });
        }

        private void Info_IP(object sender, EventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("SwVendas", "IP Interno\n\nUtilize o botão seletor para ativar ou desativar o IP interno.\n\nEssa opção serve para utilizar o aplicativo dentro da empresa, usando o Wi-Fi, na mesma rede local em que o Servidor da empresa está conectado, você precisa solicidar essa informação a alguém que conhece a rede da empresa. \n\nObs: Isso é necessário porque o aplicativo funciona com uma tecnologia chamada DDNS, com ela só é possivel estabelecer conexão externa ou 3G e 4G", "Ok");
            });
        }

        private void btn_ip_ativo_Toggled(object sender, ToggledEventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                if (btn_ip_ativo.IsToggled)
                {
                    lbl_ip_01.IsEnabled = true;
                    lbl_ip_02.IsEnabled = true;
                    lbl_ip_03.IsEnabled = true;
                    lbl_ip_04.IsEnabled = true;
                    btn_salvar.IsEnabled = true;

                    if (opc.ip != null)
                    {
                        App.Modo_server = opc.ip;
                    }
                    opc.ip_ativo = "Y";
                    App.Database.Update_Opcoes(opc);
                }
                else
                {
                    lbl_ip_01.IsEnabled = false;
                    lbl_ip_02.IsEnabled = false;
                    lbl_ip_03.IsEnabled = false;
                    lbl_ip_04.IsEnabled = false;
                    btn_salvar.IsEnabled = false;

                    if (opc.ddns != null)
                        App.Modo_server = opc.ddns;
                    App.Checa_Nome_Empresa();
                    opc.nome_empresa = App.Nome_Empresa;
                    opc.ip_ativo = "N";
                    App.Database.Update_Opcoes(opc);
                }
            });

            

        }

        private async void SalvarIP(object sender, EventArgs e)
        {
            string ip = lbl_ip_01.Text + "." + lbl_ip_02.Text + "." + lbl_ip_03.Text + "." + lbl_ip_04.Text;

            opc.ip = ip;
            App.Modo_server = ip;

            App.Checa_Nome_Empresa();
            opc.nome_empresa = App.Nome_Empresa;
            App.Database.Update_Opcoes(opc);

            await DisplayAlert("SwVendas", "O endereço " + ip + " foi salvo!", "Ok");
            Navigation.PopModalAsync();
        }

        private void Info_Problema(object sender, EventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("SwVendas", "Envio de problemas:\n\nNesta sessão é enviado um Log de problemas automatizado para os desenvolvedores da SW apenas clicando em \"Enviar Problema\". \nVocê pode deixar uma mensagem se desejar!\n\nObs: Operação requer conexão com a internet.", "Ok");
            });
        }

        private void EnviarProblema(object sender, EventArgs e)
        {
            new Thread(LOG).Start();
        }

        public void LOG()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                lbl_status.TextColor = Color.Blue;
                lbl_status.Text = "Enviando Log...";
            });
            try
            {
                Models_Exibicao_Controle.Opcoes opcs = new Models_Exibicao_Controle.Opcoes();
                opcs = App.Database.Get_OPCOES_Especifica(1);

                List<T_PEDIDO_VENDA_VENDEDOR> pvv = new List<T_PEDIDO_VENDA_VENDEDOR>();

                pvv = App.Database.GetPVV_UltimoRegistro_No_Async();

                DateTime dtAgora = DateTime.Now;

                string dt = dtAgora.ToString("yyyy/MM/dd HH:mm:ss");

                if (Services.SGE.LogSys(true, opcs, "LOG MANUAL", App.LoginID, pvv[0].PV_COD, pvv[0].PV_DATA, "", "Log Manual", dt, edt_msg_problema.Text))
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lbl_status.TextColor = Color.Green;
                        lbl_status.Text = "Log enviado com sucesso!";
                    });
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        lbl_status.TextColor = Color.Red;
                        lbl_status.Text = "Falha ao enviar Log!\nVerifique sua conexão!";
                    });
                }
            }
            catch (Exception) { }
        }

        private void swt_ProdutoInterno_Toggled(object sender, ToggledEventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                if (swt_ProdutoInterno.IsToggled)
                {
                    lbl_saiTab.Text = "Externo";
                    App.Pr_sai_tab_ext = "N";
                    new Thread(ChecarSePrecisaTransporte).Start();
                }
                else
                {
                    lbl_saiTab.Text = "Interno";
                    App.Pr_sai_tab_ext = "S";
                }

                opc.pr_sai_tab = App.Pr_sai_tab_ext;
                App.Database.Update_Opcoes(opc);
            });
        }

        async void ChecarSePrecisaTransporte()
        {
            List<T_PRODUTO> produtosBD = await App.Database.Get_Total_Produto();
            List<Models_API.T_PRODUTO_API> produtosAPI = await API_Produto.GetProdutos(App.uri_TodosProdutos_Por_Data + "S");

            int qttProdutosBD = produtosBD.Count();
            int qttProdutosAPI = produtosAPI.Count() + 100;

            if (qttProdutosAPI > qttProdutosBD)
            {

                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

                tat.data = "2000/01/01 00:00:00";
                tat.data_check = "2000/01/01 00:00:00";

                tat.tabela = "T_PRODUTO";
                App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ

                Device.BeginInvokeOnMainThread(async () =>
                {
                    var result = await this.DisplayAlert("SwVendas", "O banco de dados está incompleto, deseja transportar os dados agora?", "SIM", "NÃO");
                    if (result)
                    {
                        await Navigation.PushModalAsync(new TransportarPage());
                    }
                });
            }
        }

        private void pkLoja_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            opc = new Opcoes();
            opc = App.Database.Get_OPCOES_Especifica(1);
            bool isChecked = check_estoque.IsChecked;

            if (isChecked)
            {
                opc.estq_zerado = "s";
                App.Database.Update_Opcoes(opc); 
            }
            else
            {
                opc.estq_zerado = "n";
                App.Database.Update_Opcoes(opc);
            }

        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("SwVendas", "Quando ativado a checkbox, os produtos sem estoque tambem serão exibidos nas consultas!", "Ok");


        }

        

        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            await DisplayAlert("SwVendas", "Selecione uma tabela para limpar sua data de alteração! Pode ser util quando o aplicativo buscar dados do servidor de forma incorreta por algum motivo. ", "Ok");
        }

        private async void btn_Att_Clicked(object sender, EventArgs e)
        {
            bool result = true;
            string picker = pkAtt.SelectedItem != null ? pkAtt.SelectedItem.ToString() : string.Empty;
            T_ATUALIZACAO_TABELA objetoSelecionado = (T_ATUALIZACAO_TABELA)pkAtt.SelectedItem;
            if (picker == null || picker == "")
            {
                await DisplayAlert("SW Vendas", "Selecione uma tabela!", "Ok");
            }
            else
            {
                result = await DisplayAlert("SW Vendas", "Certeza que deseja Limpar a tabela "+ objetoSelecionado.tabela + "!", "Sim","Nao");
                if (result)
                {
                    
                    if (objetoSelecionado.tabela == "T_FOTO_PRODUTOS")
                    {
                        opc = App.Database.Get_OPCOES_Especifica(1);
                        opc.data_ultima_att_fotos = "2000/01/01 00:00:00";
                        result = App.Database.Update_Opcoes(opc);
                        if (result == true)
                        {
                            await DisplayAlert("SW Vendas", "Tabela alterada com sucesso!", "Ok");
                        }
                        else
                        {
                            await DisplayAlert("SW Vendas", "Erro ao alterar a tabela " + objetoSelecionado.tabela + "!", "Ok");
                        }
                    }
                    else
                    {
                        T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();
                        tat = (T_ATUALIZACAO_TABELA)pkAtt.SelectedItem;
                        tat.data = "2000/01/01 00:00:00";
                        tat.data_check = "2000/01/01 00:00:00";
                        result = await App.Database.Zera_tabela(tat.tabela);
                        if (result == true)
                        {


                            result = App.Database.Update_Atualizacao_Tabelas_NoAsync(tat);
                            if (result == true)
                            {
                                await DisplayAlert("SW Vendas", "Tabela alterada com sucesso!", "Ok");
                            }
                            else
                            {
                                await DisplayAlert("SW Vendas", "Erro ao alterar a tabela " + objetoSelecionado.tabela + "!", "Ok");
                            }
                        }
                        else
                        {
                            await DisplayAlert("SW Vendas", "Erro ao limpar tabela" + objetoSelecionado.tabela + "!", "Ok");
                        }
                    }
                }
            }


            }
        
    }
    }