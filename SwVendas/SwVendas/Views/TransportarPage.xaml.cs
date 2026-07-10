using PCLExt.FileStorage.Folders;
using PCLExt.FileStorage;
using SwVendas.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SwVendas.Models_API;
using System.IO;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TransportarPage : ContentPage
    {
        List<Models_API.T_PRODUTO_API> transporte_produtos;
        List<T_CLIENTE> transporte_clientes;
        List<T_GRUPO> transporte_grupos;
        T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();
        string data = "";

        public TransportarPage()
        {
            InitializeComponent();

            Device.BeginInvokeOnMainThread(() =>
            {
                lbl_MsgOculta.Text = App.MdgOculta;
                lbl_Extra.IsVisible = false;
                lbl_SttExtra.IsVisible = false;
            });           


            Device.BeginInvokeOnMainThread(async() =>
            {
                tat.data = "2000/01/01 00:00:00";
                tat.data_check = "2000/01/01 00:00:00";

                tat.tabela = "T_PRODUTO";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Insert_Atualizacao_Tabelas(tat);
                tat.tabela = "T_CLIENTE";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Insert_Atualizacao_Tabelas(tat);
                tat.tabela = "T_GRUPO";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Insert_Atualizacao_Tabelas(tat);
                tat.tabela = "T_VENDEDOR_PS";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Insert_Atualizacao_Tabelas(tat);
                tat.tabela = "T_CONTATO_CLIENTE";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Insert_Atualizacao_Tabelas(tat);
                tat.tabela = "T_END_CLIENTE";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Insert_Atualizacao_Tabelas(tat);
            });
        }

       

        public async void Transportar(object sender, EventArgs e)
        {
            if (!TransporteDados.ThreadCrtlTrsprt_Iniciado)
            {
                lbl_status.Text = "Conectando...";
                new Thread(AcionarAutoTransporte).Start();

               
            }
            else
            {
                await DisplayAlert("SW Vendas", "O transporte automático está em andamento, favor aguardar terminar.", "Ok");
            }
        }

        public async void AcionarAutoTransporte()
        {
            TransporteDados.ThreadCrtlTrsprt_ControleInterface = true;

            Device.BeginInvokeOnMainThread(() =>
            {
                if (TransporteDados.LabelExtra == true)
                {
                    lbl_Extra.IsVisible = true;
                    lbl_SttExtra.IsVisible = true;
                }

                btnTransporte.IsEnabled = false;
                lbl_Extra.Text = "Aguardando...";
                lbl_SttExtra.Text = " 0%";

                lbl_clts.Text = "Aguardando...";
                lbl_SttCL.Text = " 0%";

                lbl_GP.Text = "Aguardando...";
                lbl_SttGP.Text = " 0%";

                lbl_prdt.Text = "Aguardando...";
                lbl_SttPR.Text = " 0%";

                lbl_CC.Text = "Aguardando...";
                lbl_SttCC.Text = "0%";

                lbl_EC.Text = "Aguardando...";
                lbl_SttEC.Text = "0%";
                btnTransporte.IsEnabled = true;
            });

            new Thread(TransporteDados.AtualizarChecagem).Start();
            btnTransporte.IsEnabled = true;

            while (TransporteDados.ThreadCrtlTrsprt_ControleInterface == true)
            {
                Thread.Sleep(200);

                Device.BeginInvokeOnMainThread(() =>
                {
                    lbl_status.Text = TransporteDados.Status;

                    if (TransporteDados.Ordenacao == 0)
                    {
                        //lbl_prmts.Text = "Não há novos Parâmetros!";
                        //lbl_SttPrmt.Text = TransporteDados.Barra + " " + TransporteDados.Percent + "%";

                        lbl_clts.Text = "Não há novos Clientes!";
                        lbl_SttCL.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;

                        lbl_prdt.Text = "Não há novos Produtos!";
                        lbl_SttPR.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;

                        lbl_GP.Text = "Não há novos Produtos!";
                        lbl_SttGP.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;
                    }
                    else if(TransporteDados.Ordenacao == 1)
                    {
                        lbl_Extra.Text = TransporteDados.Rotulo;
                        lbl_SttExtra.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;
                    }
                    else if (TransporteDados.Ordenacao == 2)
                    {
                        lbl_clts.Text = TransporteDados.Rotulo;
                        lbl_SttCL.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;
                    }
                    else if (TransporteDados.Ordenacao == 3)
                    {
                        lbl_prdt.Text = TransporteDados.Rotulo;
                        lbl_SttPR.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;
                    }
                    else if(TransporteDados.Ordenacao == 4)
                    {
                        lbl_CC.Text = TransporteDados.Rotulo;
                        lbl_SttCC.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;
                    }
                    else if (TransporteDados.Ordenacao == 5)
                    {
                        lbl_GP.Text = TransporteDados.Rotulo;
                        lbl_SttGP.Text = TransporteDados.Percent + "%" + " " + TransporteDados.Barra;
                    }
                    else if(TransporteDados.Ordenacao == 6)
                    {
                        lbl_EC.Text = TransporteDados.Rotulo;
                        lbl_SttEC.Text = TransporteDados.Percent + "%"+ " " + TransporteDados.Barra;
                    }

                    //lbl_statusT.Text = TransporteDados.Rotulo + " " + TransporteDados.Percent; // RETIRE O COMENTÁRIO
                });
            }
            btnTransporte.IsEnabled = true;
            Device.BeginInvokeOnMainThread(() =>
            {
                btnTransporte.IsEnabled = true;
            });
        }

       

        async void MsgErro()
        {
            Device.BeginInvokeOnMainThread(() => {
                btnTransporte.IsEnabled = true;
                lbl_clts.Text = lbl_prdt.Text = "Houve um problema..";
            });
            TransporteDados.ThreadCrtlTrsprt_Iniciado = false;
            await this.DisplayAlert("SwVendas", "Não foi possível estabelecer conexão com o servidor!", "OK");
        }
        //---------DOWNLOAD FOTOS MUDANÇA DE LUGAR JEAN 27/04/23
        private void Info_DownloadFotos(object sender, EventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("SwVendas", "Clique no botão ao lado para baixar e atualizar as fotos dos produtos, que ainda não estiverem neste dispositvo.\n\nObs: Recomendamos fazer isso em rede local, pois esse processo pode consumir uma quantidade considerável dos seus dados móveis.", "Ok");
            });
        }
        public static string GetPastaImagens()
        {
            var diretorioAtual = new LocalRootFolder();
            string pastaImagens = "Imagens";
            diretorioAtual.CreateFolder(pastaImagens, CreationCollisionOption.OpenIfExists);
            return System.IO.Path.Combine(diretorioAtual.Path + "/" + pastaImagens + "/");
        }
        private void BaixarFotos(object sender, EventArgs e)
        {
            
            new Thread(DownloadFotos).Start();
        }

        void DownloadFotos()
        {
            
            Device.BeginInvokeOnMainThread(async () =>
            {
                Models_Exibicao_Controle.Opcoes opc = new Models_Exibicao_Controle.Opcoes();
                SERVER svr = new SERVER();
                svr = await API.API_Server.GetServer(App.uri_Servidor);
                opc = App.Database.Get_OPCOES_Especifica(1);
                List<T_VENDEDOR_PS> parametro = new List<T_VENDEDOR_PS>();

                lbl_statusDownloadFoto.Text = "Baixando...";
                downloadProgressBar.Progress = 0;
                //controle = true;
                string Percent;
                stk_infoDownload.IsVisible = true;
                string caminhoFoto = GetPastaImagens();
                DateTime dtAux = Convert.ToDateTime(opc.data_ultima_att_fotos);
                string data = dtAux.ToString("yyyy-MM-dd HH:mm:ss.fff");
                string URI_numero = App.uri_Numero_fotos_atualizadas + data;
                string URI = App.uri_fotos_atualizadas + data + "/";
                int total_fotos = await API.API_Fotos.GetNumeroFotos(URI_numero);
                parametro = await API_Vendedor_PS.GetVendedor_PS(App.uri_Vendedores_PS2);
                int qtd_por_busca = Convert.ToInt32(parametro[2].VP_VALOR);
                int j = (int)Math.Ceiling((double)total_fotos / qtd_por_busca);
                int qtdFotosBaixadas = 0;
                int t = 0, percent = 0, totalProdutos = total_fotos;
                decimal p = 0.00M;
                int i = 0;
                if (total_fotos > 0)
                {
                    while (j > i)
                    {
                        List<Models_API.Foto> fotos = await API.API_Fotos.GetFotos(URI + i);
                        if (fotos != null)
                        {
                            foreach (var item in fotos)
                            {
                                try
                                {
                                    var byteArray = Convert.FromBase64String(item.byteS_FOTO);

                                    string foto = caminhoFoto + item.nomE_ARQUIVO;

                                    if (!System.IO.File.Exists(foto))
                                    {
                                        File.WriteAllBytes(foto, byteArray);
                                        qtdFotosBaixadas++;
                                        //return 0; // ARQUIVO GRAVADO COM SUCESSO
                                    }
                                    else
                                    {
                                        //return 2; // ARQUIVO JÁ EXISTE

                                        File.Delete(foto);
                                        File.WriteAllBytes(foto, byteArray);
                                        qtdFotosBaixadas++;
                                    }
                                }
                                catch (Exception)
                                {
                                    // return 1; // ERRO AO TENTAR GRAVAR O ARQUIVO
                                }

                               
                            }
                        }
                        Percent = "Total de Fotos: " + total_fotos + "/" + qtdFotosBaixadas;
                        lbl_statusDownloadFoto.Text = Percent;
                        if (total_fotos == qtdFotosBaixadas || total_fotos -29 <=qtdFotosBaixadas)
                        {
                            lbl_statusDownloadFoto.Text = "Download Concluido!";
                            
                        }
                        var percentComplete = (double)qtdFotosBaixadas / total_fotos;
                        downloadProgressBar.Progress = percentComplete;
                        i = i + 1;
                    }
                }
                else
                {
                    lbl_statusDownloadFoto.Text = "Não há fotos a serem baixadas!";
                    

                }

                opc.data_ultima_att_fotos = svr.dataAtualServidor.ToString("yyyy-MM-dd HH:mm:ss.fff");
                App.Database.Update_Opcoes(opc);
               


            });
        }
        //---------DOWNLOAD FOTOS MUDANÇA DE LUGAR JEAN 27/04/23
        bool stop = false;
        private void Btn_AtualizarEstoque_Clicked(object sender, EventArgs e)
        {

            

                btn_AtualizarEstoque.IsVisible = false;
                stkl_carregando.IsVisible = true;
            
            aparece();
            new Thread(AtivarBTN).Start();
            
            Services.SGE.AtualizarEstoque_Completo();

        }

        public void AtivarBTN()
        {
            Services.SGE.Percentagem = "0%";
            

            while (stop == false)
            {
                if (!Services.SGE.atualização_Estoque_Iniciado)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        stkl_carregando.IsVisible = false;
                        btn_AtualizarEstoque.IsVisible = true;

                    });
                    Services.SGE.atualização_Estoque_Iniciado = true; // RESET
                    stop = false; // RESET
                    break;
                }

                if (!Services.SGE.ConnAPI)
                {
                    stop = true;

                    some();

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("SwVendas", "Falha de conexão, conecte-se a internet e tente novamente!", "OK");
                    });
                }

                Device.BeginInvokeOnMainThread(() =>
                {
                    lbl_aguarde.Text = "Atualizando Estoque: " + Services.SGE.Percentagem;
                });

                Thread.Sleep(1500);
            }

            some();
        }

        // LOADING
        public void aparece()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                actInd.IsRunning = true;
                actInd.IsVisible = true;
                stkl_carregando.IsVisible = true;
            });
            //lbl_aguarde.IsVisible = true;
        }
        public void some()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                actInd.IsRunning = false;
                actInd.IsVisible = false;
                stkl_carregando.IsVisible = false;
            });
            //lbl_aguarde.IsVisible = false;
        }
    }
}