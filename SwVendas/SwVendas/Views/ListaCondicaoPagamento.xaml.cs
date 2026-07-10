using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListaCondicaoPagamento : ContentPage
    {
        public ListaCondicaoPagamento()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            //((App)App.Current).ResumeAtTodoId = -1;

            List<T_CONDICAO_PAGAMENTO> lst = await App.Database.GetCondPagamentoAsync();
            listView.ItemsSource = lst.Where(x => x.CP_VENDIDO_OFFLINE.Equals("S"))
                          .OrderBy(x =>
                          {
                              int cpCod;
                              return int.TryParse(x.CP_COD, out cpCod) ? cpCod : 0;
                          })
                          .ToList();
        }

        async void OnListItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                
                var b = e.SelectedItem as T_CONDICAO_PAGAMENTO;
                //PedidosPage.CpCOD = b.CP_COD;
                App.CpCod = b.CP_COD;
                App.V_CondicaoPagamento = b.V_CondicaoPagamento;
                App.ThreadCtrl.cp = true;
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

        private async void Cancelar(object sender, EventArgs e)
        {
            App.ThreadCtrl.cp = true;
            await Navigation.PopAsync();
        }
    }
}