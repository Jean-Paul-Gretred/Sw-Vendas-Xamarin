using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListaTipoVenda : ContentPage
    {
        public ListaTipoVenda()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Reset the 'resume' id, since we just want to re-start here
            ((App)App.Current).ResumeAtTodoId = -1;
            listView.ItemsSource = await App.Database.GetTipoVendaAsync();
        }

        async void OnListItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                App.ThreadCtrl.saida = true;
                var b = e.SelectedItem as T_TIPO_VENDA;
                App.Cli.CL_COD = b.TV_COD;
                await Navigation.PopAsync();
            }
        }

        private async void Cancelar(object sender, EventArgs e)
        {
            App.ThreadCtrl.saida = true;
            await Navigation.PopAsync();
        }
    }
}