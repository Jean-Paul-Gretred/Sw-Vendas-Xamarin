using SwVendas.Models_API;
using SwVendas.Views;
using System;
using System.Collections.Generic;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class DetalheCliente_Info : ContentPage
	{
        public string clCod = "";

		public DetalheCliente_Info ()
		{
			InitializeComponent ();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            clCod = lbl_CL_COD.Text;
        }
        async void OnDismissButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
        private async void Btn_Voltar_Clicked(object sender, EventArgs e)
        {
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

        private void Delete_Cliente_Cadastrado(object sender, EventArgs e)
        {
            if (clCod[0] == 35)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    var result = await this.DisplayAlert("SwVendas - Deletar", "Tem certeza que você deseja deletar este cliente?", "Sim", "Não");
                    if (result)
                    {
                        try
                        {
                            App.Database.Delete_Cliente_No_Async(clCod);

                            try
                            {
                                T_CONTATO_CLIENTE ct = await App.Database.GetContatoCliente_EspecificoAsync(clCod);
                                App.Database.Delete_ContatoCliente_No_Async(ct.CL_COD, ct.CC_NUM);
                            }
                            catch (Exception) { }

                            await DisplayAlert("SW Vendas - Deletar", "Cliente deletado com sucesso!", "Ok");

                            await Navigation.PopAsync();
                        }
                        catch (Exception)
                        {
                            await DisplayAlert("SW Vendas - Deletar", "Erro ao tentar deletar o cliente!", "Ok");
                        }
                    }
                });
            }
            else
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("SW Vendas - Deletar", "Apenas clientes cadastrados no seu dispositivo podem ser deletados. São aqueles cujo códico começa com #.", "Ok");
                });
            }
        }

        private async void UltPedidos_Clicked(object sender, EventArgs e)
        {
            try
            {
                List<Ultimos_Pedidos> UltList = new List<Ultimos_Pedidos>();
                UltList = await API_Produto.GetUltimosPedidos(App.uri_Ultimos_pedidos + clCod + "/%20");
                if(UltList != null && UltList.Count > 0)
                {
                    await this.Navigation.PushAsync(new UltimosPedidos(UltList));
                }
                else
                {
                    await DisplayAlert("SWVendas", "Não foram encontradas Vendas para este cliente!", "Ok");
                }

            }
            catch(Exception ex)
            {
                await DisplayAlert("SWVendas", "ERRO! Conecte-se a internet.", "Ok");

            }

        }

        private async void ExtratoSucata_Clicked(object sender, EventArgs e)
        {
           
                    await this.Navigation.PushAsync(new Extrato_Sucata(clCod));
               

        }
        private async void FinanceiroAtrasado_Clicked(object sender, EventArgs e)
        {

            await this.Navigation.PushAsync(new Financeiro_Atrasado(clCod));


        }
    }
}