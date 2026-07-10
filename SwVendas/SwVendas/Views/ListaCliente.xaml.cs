using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListaCliente : ContentPage
    {
        public List<T_CLIENTE> item_Adicionado_Lista = new List<T_CLIENTE>();
        public List<T_CLIENTE> item_Adicionado_Lista_aux = new List<T_CLIENTE>();
        public Models_Exibicao_Controle.Cliente_Detalhes cd;

        // MARCA QUANDO A TRHREAD MORRERÁ
        public static bool thread_REFRESH = false;
        public static bool Thread_REFRESH
        {
            get { return thread_REFRESH; }
            set { thread_REFRESH = value; }
        }

        // CONTROLA QUANDO A LISTA SERÁ RECARREGADA (APÓS CADASTRO)
        public static bool controle_Carga = false;
        public static bool Controle_Carga
        {
            get { return controle_Carga; }
            set { controle_Carga = value; }
        }

        bool buscaDoVendedorOuServidor = true;

        public ListaCliente()
        {
            InitializeComponent();
            //l_BuscaEspecifica.IsVisible = true;
            

            
            lbl_qtdCli.Text = "Qtd Clientes: --";
        }

       

        private void MySearchBar_Cliente_SearchButtonPressed(object sender, EventArgs e)
        {

        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Reset the 'resume' id, since we just want to re-start here
            //((App)App.Current).ResumeAtTodoId = -1;

            some();
            VerificarCheckBox();

            VerificarCheckBox_VendedorServidor();
            try
            {
                if (App.Clientes_do_server.Count() == 0)
                {
                    App.Clientes_do_server = await App.Database.GetClientesAsync();
                    App.Clientes_do_server = App.Clientes_do_server.Where(c => c.CL_RAZ_SOCIAL != null).OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                    if (App.Clientes_do_server.Count() == 0)
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await DisplayAlert("SwVendas", "Não foi possível obter os clientes do servidor!", "OK");
                        });
                }
            }
            catch (Exception ex) { }
            
        }

        private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (list_clientes.SelectedItem != null)
            {
                cd = new Models_Exibicao_Controle.Cliente_Detalhes();
                var cli = e.SelectedItem as T_CLIENTE;
                
                T_CONTATO_CLIENTE ct = await App.Database.GetContatoCliente_EspecificoAsync(cli.CL_COD);
                T_END_CLIENTE ed = await App.Database.GetEnderecoCliente_EspecificoAsync(cli.CL_COD);

                cd.cl_cod = cli.CL_COD;
                cd.cl_raz_social = cli.CL_RAZ_SOCIAL;
                cd.cl_cgc = cli.CL_CGC;

                try
                {
                    if (ct != null)
                    {
                        cd.cc_nome = ct.CC_NOME;
                        cd.cc_tel = ct.CC_TEL;
                        cd.cc_email = ct.CC_EMAIL;
                    }
                    if (ed != null)
                    {
                        cd.ec_logradouro = ed.EC_LOGRADOURO;
                        cd.uf_sigla = ed.UF_SIGLA;
                        cd.ci_nome = ed.CI_NOME + " / " + ed.UF_SIGLA;
                        cd.ba_nome = ed.BA_NOME;
                        cd.ec_cep = ed.EC_CEP;
                        cd.ec_numero = ed.EC_NUMERO;
                        cd.ec_complemento = ed.EC_COMPLEMENTO;
                    }
                }
                catch (Exception)
                {
                    await DisplayAlert("SW Vendas", "Informações de endereço e contato serão exibidas após o transporte de dados!", "Ok");
                }

                

                try
                {
                    DateTime dt = DateTime.Parse(cli.CL_DAT_CAD);
                    cd.cl_dat_cad = dt.ToString("dd/MM/yyyy");
                }
                catch (Exception) { throw; }

                var cliente = new DetalheCliente_Info()
                {
                    BindingContext = cd
                };
                list_clientes.SelectedItem = null;
                await Navigation.PushAsync(cliente);
            }
        }

        private void Add_Cliente_SearchButtonPressed(object sender, EventArgs e)
        {
            thread_REFRESH = true;
            new Thread(Refresh).Start();
            Navigation.PushAsync(new CadastroCliente());
        }

        public async void Refresh() // ATUALIZA LISTA DE CLIENTES APÓS O CADASTRO DE UM NOVO CLIENTE
        {
            while (thread_REFRESH)
            {
                Thread.Sleep(500);
                if (controle_Carga == true)
                {
                    thread_REFRESH = false;
                    controle_Carga = false;
                    item_Adicionado_Lista = await App.Database.GetClientesAsync();
                    item_Adicionado_Lista_aux =await App.Database.GetClientesFantasiaAsync();
                    list_clientes.ItemsSource = item_Adicionado_Lista;
                    list_clientesFantasia.ItemsSource = item_Adicionado_Lista_aux;
                }
            }
        }

        

        private void OnCheckBoxCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            VerificarCheckBox();
        }

        private void OnCheckBoxCheckedChanged_VendedorServidor(object sender, CheckedChangedEventArgs e)
        {
            VerificarCheckBox_VendedorServidor();
        }

        void AguardarClientes()
        {

            Device.BeginInvokeOnMainThread(() => { aparece(); });

            while (App.Clientes_do_server.Count() == 0)
            {
                Thread.Sleep(1000);
            }

            Device.BeginInvokeOnMainThread(() =>
            {
                if (chk_trocarModoBusca.IsChecked == true)
                {
                    App.Clientes_do_server = App.Clientes_do_server.Where(c => c.CL_NOM_FANTASIA != null && c.CL_NOM_FANTASIA != "").OrderBy(x => x.CL_NOM_FANTASIA).ToList();
                    list_clientesFantasia.ItemsSource = App.Clientes_do_server;
                }
                else
                {
                    App.Clientes_do_server = App.Clientes_do_server.Where(c => c.CL_RAZ_SOCIAL != null).OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                    list_clientes.ItemsSource = App.Clientes_do_server;
                }
                lbl_qtdCli.Text = "Qtd Clientes: " + App.Clientes_do_server.Count().ToString();

                some();
            });
        }

        public void aparece()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                actInd.IsRunning = true;
                actInd.IsVisible = true;
            });
            //lbl_aguarde.IsVisible = true;
        }
        public void some()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                actInd.IsRunning = false;
                actInd.IsVisible = false;
            });
            //lbl_aguarde.IsVisible = false;
        }

        void ResetPesquisa()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {

                mySearchBar_Razao.Text = "";
                mySearchBar_Fantasia.Text = "";
                App.Clientes_do_server = await App.Database.GetClientesAsync();
                if (chk_vendedor_servidor.IsChecked)
                {
                    if (chk_trocarModoBusca.IsChecked == true)
                    {
                        App.Clientes_do_server = App.Clientes_do_server.Where(c => c.CL_NOM_FANTASIA != null && c.CL_NOM_FANTASIA != "").OrderBy(x => x.CL_NOM_FANTASIA).ToList();
                        list_clientesFantasia.ItemsSource = App.Clientes_do_server;
                    }
                    else
                    {
                        App.Clientes_do_server = App.Clientes_do_server.Where(c => c.CL_RAZ_SOCIAL != null).OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                        list_clientes.ItemsSource = App.Clientes_do_server;
                    }
                    lbl_qtdCli.Text = "Qtd Clientes: " + App.Clientes_do_server.Count().ToString();
                }
                else
                {
                    
                    if (chk_trocarModoBusca.IsChecked == true)
                    {
                        item_Adicionado_Lista = await App.Database.GetClientesFantasiaAsync();
                        //item_Adicionado_Lista = item_Adicionado_Lista.OrderBy(x => x.CL_NOM_FANTASIA).ToList();
                        list_clientesFantasia.ItemsSource = item_Adicionado_Lista;
                    }
                    else
                    {
                        item_Adicionado_Lista = await App.Database.GetClientesAsync();
                        //item_Adicionado_Lista = item_Adicionado_Lista.OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                        list_clientes.ItemsSource = item_Adicionado_Lista;
                    }

                    lbl_qtdCli.Text = "Qtd Clientes: " + item_Adicionado_Lista.Count().ToString();
                }
            });
        }

        void ClienteNaoEncontrado()
        {
            List<T_CLIENTE> result = new List<T_CLIENTE>();
            T_CLIENTE naoEncontrado = new T_CLIENTE();

            naoEncontrado.CL_COD = "0";
            naoEncontrado.CL_RAZ_SOCIAL = "Cliente não encontrado";
            result.Add(naoEncontrado);

            list_clientes.ItemsSource = null;
            list_clientesFantasia.ItemsSource = null;
            lbl_qtdCli.Text = "Qtd Clientes: 0";
        }

        void VerificarCheckBox()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                if (chk_trocarModoBusca.IsChecked)
                {
                    //txt_tipoPesquisa.Text = "Razão Social";
                    mySearchBar_Razao.IsVisible = false;
                    mySearchBar_Fantasia.IsVisible = true;
                    list_clientes.IsVisible = false;
                    list_clientesFantasia.IsVisible = true;
                }
                else
                {
                    //txt_tipoPesquisa.Text = "Nome Fantasia";
                    mySearchBar_Razao.IsVisible = true;
                    mySearchBar_Fantasia.IsVisible = false;
                    list_clientes.IsVisible = true;
                    list_clientesFantasia.IsVisible = false;
                }

                ResetPesquisa();
            });
        }

        void VerificarCheckBox_VendedorServidor()
        {
            ResetPesquisa();
            Device.BeginInvokeOnMainThread(async () =>
            {
                if (chk_vendedor_servidor.IsChecked)
                {
                    txt_vendedor_servidor.Text = "CLIENTES NO SERVIDOR";

                    buscaDoVendedorOuServidor = false;

                    if (App.Clientes_do_server.Count() == 0)
                    {
                        new Thread(AguardarClientes).Start();
                    }
                    else
                    {
                        if (chk_trocarModoBusca.IsChecked == true)
                        {
                            App.Clientes_do_server = App.Clientes_do_server.Where(c => c.CL_NOM_FANTASIA != null && c.CL_NOM_FANTASIA != "").OrderBy(x => x.CL_NOM_FANTASIA).ToList();
                            list_clientesFantasia.ItemsSource = App.Clientes_do_server;
                        }
                        else
                        {
                            App.Clientes_do_server = App.Clientes_do_server.Where(c => c.CL_RAZ_SOCIAL != null).OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                            list_clientes.ItemsSource = App.Clientes_do_server;
                        }                        
                        lbl_qtdCli.Text = "Qtd Clientes: " + App.Clientes_do_server.Count().ToString();
                    }
                }
                else
                {
                    txt_vendedor_servidor.Text = "CLIENTES DO SERVIDOR";

                    buscaDoVendedorOuServidor = true;
                    
                    if (chk_trocarModoBusca.IsChecked == true)
                    {
                        item_Adicionado_Lista = await App.Database.GetClientesFantasiaAsync();
                        //item_Adicionado_Lista = item_Adicionado_Lista.OrderBy(x => x.CL_NOM_FANTASIA).ToList();
                        list_clientesFantasia.ItemsSource = item_Adicionado_Lista;
                    }
                    else
                    {
                        item_Adicionado_Lista = await App.Database.GetClientesAsync();
                        //item_Adicionado_Lista = item_Adicionado_Lista.OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                        list_clientes.ItemsSource = item_Adicionado_Lista;
                    }
                    
                    lbl_qtdCli.Text = "Qtd Clientes: " + item_Adicionado_Lista.Count().ToString();
                   
                }
            });
        }

        private void mySearchBar_Cliente1_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (buscaDoVendedorOuServidor)
            {
                if (string.IsNullOrEmpty(e.NewTextValue.ToString()))
                    
                    {
                        //item_Adicionado_Lista = item_Adicionado_Lista.OrderBy(x => x.CL_NOM_FANTASIA).ToList();
                        list_clientesFantasia.ItemsSource = item_Adicionado_Lista;
                    lbl_qtdCli.Text = "Qtd Clientes: " + item_Adicionado_Lista.Count().ToString();
                }
                    
                else
                {
                    
                        string searchText = mySearchBar_Fantasia.Text.ToUpper();
                        IEnumerable<T_CLIENTE> result = item_Adicionado_Lista.Where(x => (x.CL_COD + x.CL_NOM_FANTASIA).ToUpper().Contains(searchText.ToUpper())).OrderBy(x => x.CL_NOM_FANTASIA);
                        if (result.Count() > 0)
                        {
                            list_clientesFantasia.ItemsSource = result;
                            lbl_qtdCli.Text = "Qtd Clientes: " + result.Count().ToString();
                        }
                        else
                            ClienteNaoEncontrado();
                    
                }
            }
            else
            {
                if (string.IsNullOrEmpty(e.NewTextValue.ToString()))
                    
                    {
                        App.Clientes_do_server = App.Clientes_do_server.OrderBy(x => x.CL_NOM_FANTASIA).ToList();
                        list_clientesFantasia.ItemsSource = App.Clientes_do_server;
                    lbl_qtdCli.Text = "Qtd Clientes: " + App.Clientes_do_server.Count().ToString();
                }
                   
                else
                {
                    
                        string searchText = mySearchBar_Fantasia.Text.ToUpper();
                        IEnumerable<T_CLIENTE> result = App.Clientes_do_server.Where(x => (x.CL_COD + x.CL_NOM_FANTASIA).ToUpper().Contains(searchText.ToUpper())).OrderBy(x => x.CL_NOM_FANTASIA);
                        if (result.Count() > 0)
                        {
                            list_clientesFantasia.ItemsSource = result;
                            lbl_qtdCli.Text = "Qtd Clientes: " + result.Count().ToString();
                        }
                        else
                            ClienteNaoEncontrado();
                   
                }
            }

        }

        private async void mySearchBar_Razao_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (buscaDoVendedorOuServidor)
            {
                if (string.IsNullOrEmpty(e.NewTextValue.ToString()))
                {
                    item_Adicionado_Lista = await App.Database.GetClientesAsync();
                    //item_Adicionado_Lista = item_Adicionado_Lista.OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                    list_clientes.ItemsSource = item_Adicionado_Lista;
                    lbl_qtdCli.Text = "Qtd Clientes: " + item_Adicionado_Lista.Count().ToString();
                }
                else
                {
                    
                        string searchText = mySearchBar_Razao.Text.ToUpper();
                        IEnumerable<T_CLIENTE> result = item_Adicionado_Lista.Where(x => (x.CL_COD + x.CL_RAZ_SOCIAL).ToUpper().Contains(searchText.ToUpper())).OrderBy(x => x.CL_RAZ_SOCIAL);
                        if (result.Count() > 0)
                        {
                            list_clientes.ItemsSource = result;
                            lbl_qtdCli.Text = "Qtd Clientes: " + result.Count().ToString();
                        }
                        else
                            ClienteNaoEncontrado();
                    
                }
            }
            else
            {
                if (string.IsNullOrEmpty(e.NewTextValue.ToString()))
                {

                    App.Clientes_do_server = App.Clientes_do_server.OrderBy(x => x.CL_RAZ_SOCIAL).ToList();
                    list_clientes.ItemsSource = App.Clientes_do_server;
                    lbl_qtdCli.Text = "Qtd Clientes: " + App.Clientes_do_server.Count().ToString();
                }
                else
                {
                    
                        string searchText = mySearchBar_Razao.Text.ToUpper();
                        IEnumerable<T_CLIENTE> result = App.Clientes_do_server.Where(x => (x.CL_COD + x.CL_RAZ_SOCIAL).ToUpper().Contains(searchText.ToUpper())).OrderBy(x => x.CL_RAZ_SOCIAL);
                        if (result.Count() > 0)
                        {
                            list_clientes.ItemsSource = result;
                            lbl_qtdCli.Text = "Qtd Clientes: " + result.Count().ToString();
                        }
                        else
                            ClienteNaoEncontrado();
                    
                }
            }

        }

        private async void list_clientesFantasia_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            
                cd = new Models_Exibicao_Controle.Cliente_Detalhes();
                var cli = e.SelectedItem as T_CLIENTE;

                T_CONTATO_CLIENTE ct = await App.Database.GetContatoCliente_EspecificoAsync(cli.CL_COD);
                T_END_CLIENTE ed = await App.Database.GetEnderecoCliente_EspecificoAsync(cli.CL_COD);

                cd.cl_cod = cli.CL_COD;
                cd.cl_raz_social = cli.CL_RAZ_SOCIAL;
                cd.cl_cgc = cli.CL_CGC;

                try
                {
                if (ct != null)
                {
                    cd.cc_nome = ct.CC_NOME;
                    cd.cc_tel = ct.CC_TEL;
                    cd.cc_email = ct.CC_EMAIL;
                }

                if (ed != null)
                    {
                        cd.ec_logradouro = ed.EC_LOGRADOURO;
                        cd.uf_sigla = ed.UF_SIGLA;
                        cd.ci_nome = ed.CI_NOME + " / " + ed.UF_SIGLA;
                        cd.ba_nome = ed.BA_NOME;
                        cd.ec_cep = ed.EC_CEP;
                        cd.ec_numero = ed.EC_NUMERO;
                        cd.ec_complemento = ed.EC_COMPLEMENTO;
                    }
                }
                catch (Exception)
                {
                    await DisplayAlert("SW Vendas", "Informações de endereço e contato serão exibidas após o transporte de dados!", "Ok");
                }

              
                try
                {
                    DateTime dt = DateTime.Parse(cli.CL_DAT_CAD);
                    cd.cl_dat_cad = dt.ToString("dd/MM/yyyy");
                }
                catch (Exception) { throw; }

                var cliente = new DetalheCliente_Info()
                {
                    BindingContext = cd
                };
                list_clientes.SelectedItem = null;
                await Navigation.PushAsync(cliente);
            }

        private void btn_busca_Clicked(object sender, EventArgs e)
        {

        }
    }
}