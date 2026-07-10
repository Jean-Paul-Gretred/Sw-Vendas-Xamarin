using SwVendas.Models_Exibicao_Controle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    public partial class AppShell : Shell
    {
        Opcoes opc = new Opcoes();
        public LOGADO lgn = new LOGADO();

        public string usuario { get; set; }
        public string img_Empresa { get; set; }

        public AppShell()
        {
            InitializeComponent();

            // Sempre inicia com o menu travado
            TravarMenu();

            Device.BeginInvokeOnMainThread(async () =>
            {
                await CarregarDadosShellAsync();
                await AtualizarEstadoLoginAsync();
            });
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await CarregarDadosShellAsync();
            await AtualizarEstadoLoginAsync();
        }

        private async Task CarregarDadosShellAsync()
        {
            try
            {
                lgn = await App.Database.GetLoginFIXO_ID_Async(1);
                opc = App.Database.Get_OPCOES_Especifica(1);

                if (lgn != null)
                {
                    usuario = lgn.nome_Vendedor_FIXO;
                }
                else
                {
                    usuario = string.Empty;
                }

                App.checa_Imagem_Empresa(opc);
                img_Empresa = App.img_Empresa;

                BindingContext = null;
                BindingContext = this;
            }
            catch (Exception ex)
            {
                await DisplayAlert("SwVendas", $"Erro ao carregar o menu: {ex.Message}", "Ok");
            }
        }

        private async Task AtualizarEstadoLoginAsync()
        {
            try
            {
                bool sessaoValida = await ExisteSessaoValidaAsync();

                if (sessaoValida)
                {
                    DestravarMenu();
                }
                else
                {
                    TravarMenu();

                    // Só abre o login se ainda não houver modal aberto
                    if (Navigation.ModalStack == null || Navigation.ModalStack.Count == 0)
                    {
                        await Navigation.PushModalAsync(new LoginPage());
                    }
                }
            }
            catch (Exception ex)
            {
                TravarMenu();
                await DisplayAlert("SwVendas", $"Erro ao verificar login: {ex.Message}", "Ok");
            }
        }

        private async Task<bool> ExisteSessaoValidaAsync()
        {
            try
            {
                // 1) Verifica LOGADO
                var login = await App.Database.GetLoginFIXO_ID_Async(1);

                if (login == null)
                    return false;

                if (string.IsNullOrWhiteSpace(login.cod_Ve_FIXO))
                    return false;

                if (login.status_Login != "A")
                    return false;

                // 2) Verifica T_VENDEDOR
                List<T_VENDEDOR> vendedores = await App.Database.GetVendedorAsync();

                if (vendedores == null || vendedores.Count == 0)
                    return false;

                var vendedor = vendedores.FirstOrDefault();

                if (vendedor == null)
                    return false;

                if (string.IsNullOrWhiteSpace(vendedor.VE_COD))
                    return false;

                if (vendedor.VE_STATUS != "A")
                    return false;

                // 3) Confirma se o vendedor salvo bate com o login salvo
                if (!string.Equals(login.cod_Ve_FIXO, vendedor.VE_COD, StringComparison.OrdinalIgnoreCase))
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        protected override bool OnBackButtonPressed()
        {
            if (Shell.Current.FlyoutIsPresented == false)
            {
                Shell.Current.FlyoutIsPresented = true;
            }
            else
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    var result = await this.DisplayAlert("SwVendas", "Deseja fechar o aplicativo?", "SIM", "NÃO");
                    if (result)
                    {
                        App.Database.Close();
                        var process = System.Diagnostics.Process.GetCurrentProcess();
                        process.Kill();
                    }
                });
            }

            return true;
        }

        // CASO O USUÁRIO CONSIGA SAIR DA PAGINA DE LOGIN SEM FAZER LOGIN
        public void TravarMenu()
        {
            ShItem_ClientePage.IsEnabled = false;
            ShItem_ProdutosPage.IsEnabled = false;
            ShItem_HomePage.IsEnabled = false;
            ShItem_PedidosPage.IsEnabled = false;
            ShItem_RelatorioPage.IsEnabled = false;
            ShItem_TransportarPage.IsEnabled = false;
        }

        public void DestravarMenu()
        {
            ShItem_ClientePage.IsEnabled = true;
            ShItem_ProdutosPage.IsEnabled = true;
            ShItem_HomePage.IsEnabled = true;
            ShItem_PedidosPage.IsEnabled = true;
            ShItem_RelatorioPage.IsEnabled = true;
            ShItem_TransportarPage.IsEnabled = true;
        }

        // Mantido para não quebrar chamadas antigas, mas agora delega para a checagem correta
        public async void Verificar_LoginAsync()
        {
            await AtualizarEstadoLoginAsync();
        }

        private void Button_Logout(object sender, EventArgs e)
        {
            T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

            Device.BeginInvokeOnMainThread(async () =>
            {
                var result = await this.DisplayAlert("SwVendas", "Deseja sair do programa?", "Sim", "Não");
                if (result)
                {
                    // APAGA TODA A TABELA DE LOGIN AUTOMÁTICO
                    App.Database.Delete_Logado();
                    App.Database.Delete_Vendedor();

                    usuario = string.Empty;
                    lgn = null;

                    TravarMenu();

                    if (Navigation.ModalStack == null || Navigation.ModalStack.Count == 0)
                    {
                        await this.Navigation.PushModalAsync(new LoginPage());
                    }
                }
            });
        }
    }
}