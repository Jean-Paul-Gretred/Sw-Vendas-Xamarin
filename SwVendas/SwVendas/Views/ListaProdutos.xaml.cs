using System;
using System.Collections.Generic;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Linq;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListaProdutos : ContentPage
    {
        public List<T_PRODUTO> produto_Lista;

        public ListaProdutos()
        {
            InitializeComponent();
            lbl_qtdProd.Text = "Qtd Produtos: --";
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Reset the 'resume' id, since we just want to re-start here
            ((App)App.Current).ResumeAtTodoId = -1;
            produto_Lista = await App.Database.GetProdutosAsync();
            lbl_qtdProd.Text = "Qtd Produtos: " + produto_Lista.Count();
            listView.ItemsSource = produto_Lista;
        }


        async void OnListItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                App.ThreadCtrl.saida = true;
                var b = e.SelectedItem as T_PRODUTO;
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