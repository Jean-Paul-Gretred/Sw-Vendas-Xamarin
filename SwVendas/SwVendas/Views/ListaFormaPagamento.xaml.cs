using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListaFormaPagamento : ContentPage
    {
        private string minhaString;
        public ListaFormaPagamento()
        {
            InitializeComponent();
            
        }
       

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Reset the 'resume' id, since we just want to re-start here
            //((App)App.Current).ResumeAtTodoId = -1;

            List<T_FORMA_PAGAMENTO> lst = await App.Database.GetFormasPagamentoAsync();
            listView.ItemsSource = lst.Where(x => (x.FP_VENDIDO.Equals("S"))).OrderBy(x => x.FP_DESCRICAO).ToList();
        }
        protected override bool OnBackButtonPressed()
        {


            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PopAsync();
            });


            return true;
        }

        async void OnListItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                
                var b = e.SelectedItem as T_FORMA_PAGAMENTO;
                //PedidosPage.FpCOD = b.FP_COD;
                App.FpCod = b.FP_COD;
                App.V_FormaPagamento = b.V_FormaPagamento;
                App.ThreadCtrl.fp = true;
                            
                await Navigation.PopAsync();
            }
        }

        private async void Cancelar(object sender, EventArgs e)
        {
            App.ThreadCtrl.fp = true;
            await Navigation.PopAsync();
        }
    }
}