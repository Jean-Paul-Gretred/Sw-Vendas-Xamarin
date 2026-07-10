using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SQLite;
using System;
using System.Collections.Generic;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        List<T_VENDEDOR> listaVE = new List<T_VENDEDOR>();
        public static T_VENDEDOR ve = new T_VENDEDOR();
        List<Models_API.T_VENDEDOR> listaVeAPI = new List<Models_API.T_VENDEDOR>();
        public LoginPage()
        {
            InitializeComponent();
            
            BindingContext = new LOGADO();

            //Thread.Sleep(1000);

            //Device.BeginInvokeOnMainThread(async () => 
            //{
            //    try
            //    {
            //        listaVE = await App.Database.GetVendedorAsync();
            //    }
            //    catch (Exception)
            //    {
            //        throw;
            //    }
            //});

            PrimeiroUsuario();
        }

        // PODE SER DESCARTADO FUTURAMENTE
        public async void PrimeiroUsuario()
        {
            // TESTE DE INFORMAÇÃO NULA - SE O USUARIO EXISTE NA TABELA "LOGADO"
            T_USUARIO usr = await App.Database.GetUsuario_IdAsync("1");

            if (usr == null)
            {
                // ATRIBUINDO DADOS NECESSÁRIOS
                var usuario = new T_USUARIO();
                usuario.US_COD = "1";
                usuario.US_NOME = "Sw";
                usuario.US_SENHA = "1234";
                usuario.US_STATUS = "A";
                App.Database.Insert_UsuarioAsync(usuario);

                

                App.ThreadCtrl.saida = false;

                // ****************************************************
            }
        }

        private void Entrar(object sender, EventArgs e)
        {
            Login(Entry_NomeUsuario.Text);
        }

        // LOGIN MANUAL
        private async void Login(string nome)
        {
            try
            {
                string codVendedor = Entry_CodVe.Text?.Trim();
                string senha = Entry_Senha.Text?.Trim();

                if (string.IsNullOrWhiteSpace(codVendedor))
                {
                    await DisplayAlert("SwVendas", "Informe o código do vendedor.", "Ok");
                    return;
                }

                if (string.IsNullOrWhiteSpace(senha))
                {
                    await DisplayAlert("SwVendas", "Informe a senha.", "Ok");
                    return;
                }

                // Busca sempre pela API, conforme o novo fluxo
                try
                {
                    listaVeAPI = await API.API_Vendedor.GetVendedor(App.uri_Vendedores);
                }
                catch (Exception)
                {
                    await DisplayAlert("SwVendas", "Não foi possível conectar à API de vendedores.", "Ok");
                    return;
                }

                if (listaVeAPI == null || listaVeAPI.Count == 0)
                {
                    await DisplayAlert("SwVendas", "Nenhum vendedor foi retornado pela API.", "Ok");
                    return;
                }

                Models_API.T_VENDEDOR vendedorApi = null;

                foreach (var item in listaVeAPI)
                {
                    if (item != null &&
                        !string.IsNullOrWhiteSpace(item.VE_COD) &&
                        codVendedor.Equals(item.VE_COD?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        item.VE_STATUS == "A" &&
                        senha == item.VE_SENHA)
                    {
                        vendedorApi = item;
                        break;
                    }
                }

                if (vendedorApi == null)
                {
                    await DisplayAlert("SwVendas", "Código de vendedor, status ou senha inválidos.", "Ok");
                    return;
                }

                // Monta o vendedor local
                ve = new T_VENDEDOR
                {
                    VE_COD = vendedorApi.VE_COD,
                    VE_NOME = vendedorApi.VE_NOME,
                    EQ_COD = vendedorApi.EQ_COD,
                    TI_COD = vendedorApi.TI_COD,
                    VE_COMISSAO = vendedorApi.VE_COMISSÃO,
                    VE_PREMIO = vendedorApi.VE_PREMIO,
                    VE_ADICIONAL1 = vendedorApi.VE_ADICIONAL1,
                    VE_ADICIONAL2 = vendedorApi.VE_ADICIONAL2,
                    VE_SENHA = vendedorApi.VE_SENHA,
                    TP_COD = vendedorApi.TP_COD,
                    VE_STATUS = vendedorApi.VE_STATUS,
                    FO_COD = vendedorApi.FO_COD
                };

                // Opcional, mas recomendado:
                // limpa os dados antigos antes de inserir o vendedor logado atual
                App.Database.Delete_Vendedor();

                await App.Database.Insert_Vendedor_Async(ve);

                // Preenche a tabela LOGADO
                var loginFixo = (LOGADO)BindingContext;
                loginFixo.id = 1;
                loginFixo.cod_Ve_FIXO = ve.VE_COD;

                // Se quiser manter o nome digitado no campo:
                loginFixo.nome_Usuario_FIXO = string.IsNullOrWhiteSpace(nome) ? ve.VE_NOME : nome;

                // Nome do vendedor vindo da API
                loginFixo.nome_Vendedor_FIXO = ve.VE_NOME;

                // Agora faz sentido salvar também a senha fixa se você usa isso em outro ponto
                loginFixo.senha_FIXO = ve.VE_SENHA;
                loginFixo.status_Login = "A";

                LOGADO usuario = await App.Database.GetLoginFIXO_ID_Async(1);

                if (usuario != null)
                {
                    await App.Database.Update_LoginFIXO_Async(loginFixo);
                }
                else
                {
                    await App.Database.Insert_LoginFIXO_Async(loginFixo);
                }

                App.abrirPrincipal = true;
                App.ThreadCtrl.saida = true;

                await DisplayAlert("SwVendas", "Seja Bem Vindo!", "Ok");

                InsertFirstOrder(loginFixo.cod_Ve_FIXO);

                await Navigation.PopModalAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("SwVendas", $"Erro ao realizar login: {ex.Message}", "Ok");
            }

            void InsertFirstOrder(string ve_Cod)
            {
                string date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                SQLiteConnection sqliteconnection;
                const string DbFileName = "BSIG2_LITE.db3";

                var pasta = new LocalRootFolder();
                var arquivo = pasta.CreateFile(DbFileName, CreationCollisionOption.OpenIfExists);
                sqliteconnection = new SQLiteConnection(arquivo.Path);

                App.Pedido.PV_DATA = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                App.Pedido.PV_COD = "1";
                App.Pedido.VE_COD = ve_Cod;
                App.Pedido.TV_COD = "2";
                App.Pedido.CL_COD = "";
                App.Pedido.PV_COD_SERVIDOR = "";
                App.Pedido.CP_COD = "";
                App.Pedido.FP_COD = "";
                App.Pedido.PV_OBS = "";
                App.Pedido.PV_FRETE_POR_CONTA = "1";
                App.Pedido.NA_COD = "5.102";
                App.Pedido.PV_PROCESSO = "C";

                App.Database.Insert_PVV(App.Pedido);
            }
        }

        private async void EntrarOpcoes(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new Configuracoes());
        }

        bool trocarVisibilidade = true;

        private void MudarVisibilidade(object sender, EventArgs e)
        {
            if (trocarVisibilidade)
            {
                trocarVisibilidade = false;
                imagemVisibilidade.Source = "visible.jpg";
                Entry_Senha.IsPassword = trocarVisibilidade;
            }
            else {
                trocarVisibilidade = true;
                imagemVisibilidade.Source = "invisible.jpg";
                Entry_Senha.IsPassword = trocarVisibilidade;
            }
        }

        private async void Btn_Signinteste_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}
