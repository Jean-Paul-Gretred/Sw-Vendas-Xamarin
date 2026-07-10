using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListaCliente_Pedidos : ContentPage
    {
        public List<T_CLIENTE> item_Adicionado_Lista = new List<T_CLIENTE>();
        bool buscaDoVendedorOuServidor = true;
        
        public ListaCliente_Pedidos()
        {
            InitializeComponent();
            //stkl_BuscaEspecifica.IsVisible = true;
            lbl_qtdCli.Text = "Qtd Clientes: --";
            VerificarCheckBox();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            some();
            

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
            }catch (Exception ex) { }

            // Reset the 'resume' id, since we just want to re-start here
            //((App)App.Current).ResumeAtTodoId = -1;
            //item_Adicionado_Lista = await App.Database.GetClientesAsync();
            //lbl_qtdCli.Text = "Qtd Clientes: " + item_Adicionado_Lista.Count().ToString();
            //list_clientes.ItemsSource = item_Adicionado_Lista;
        }

        async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                 // ATUALIZA AS INFORMAÇÕES EM OUTRA INSTANCIA DO OBJETO T_CLIENTE
                //PedidosPage.Cli = e.SelectedItem as T_CLIENTE;
                App.Cli = e.SelectedItem as T_CLIENTE;

                ChecarCliente(App.Cli.CL_COD);
                App.ThreadCtrl.cl = true;
                await Navigation.PopAsync();
            }
        }
        protected override bool OnBackButtonPressed()
        {


            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PopAsync();
            });


            return true;
        }

        async void ChecarCliente(string cl_cod)
        {
            List<T_CLIENTE> clis = await App.Database.GetCliente_Especifico_TipoList(cl_cod);

            if (clis.Count() == 0)
                await App.Database.Insert_ClienteAsync(App.Cli);
        }

        private async void Cancelar(object sender, EventArgs e)
        {
            App.ThreadCtrl.cl = true;
            await Navigation.PopAsync();
        }

       

        private void MySearchBar_Cliente_SearchButtonPressed(object sender, EventArgs e)
        {

        }

        

        private void OnCheckBoxCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            VerificarCheckBox();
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

        private void OnCheckBoxCheckedChanged_VendedorServidor(object sender, CheckedChangedEventArgs e)
        {
            VerificarCheckBox_VendedorServidor();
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
                    txt_vendedor_servidor.Text = "CLIENTES NO SERVIDOR";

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


        void AguardarClientes()
        {
            Device.BeginInvokeOnMainThread(() => { aparece(); });

            while (App.Clientes_do_server.Count() == 0)
            {
                Thread.Sleep(1000);
            }

            Device.BeginInvokeOnMainThread(() =>
            {
                list_clientes.ItemsSource = App.Clientes_do_server;
                list_clientesFantasia.ItemsSource = App.Clientes_do_server;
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

        //private void VoltarPesquisaCliente(object sender, EventArgs e)
        //{
        //    ResetPesquisa();
        //}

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

        private void btn_busca_Clicked(object sender, EventArgs e)
        {

        }
    }
}