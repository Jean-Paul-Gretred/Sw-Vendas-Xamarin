using SwVendas.Models_API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.Content.ClipData;

namespace SwVendas.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Extrato_Sucata : ContentPage
    {
        string CL_COD = "";
        public Extrato_Sucata(string clCod)
        {
            InitializeComponent();
                CL_COD = clCod;
                DateTime dataAtual = DateTime.Now;
                DateTime dataSubtraida = dataAtual.AddDays(-30);
                dt_ini.Date = dataSubtraida;
                dt_fim.Date = dataAtual;
                
               

            

            
            
        }

        public async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                var minhaTableView = this.FindByName<TableView>("MinhaTableView");
                var tableSection = minhaTableView.Root[0];
                tableSection.Clear();
                string dataAtualFormatada = dt_fim.Date.ToString("yyyy-MM-dd");
                string dataSubtraidaFormatada = dt_ini.Date.ToString("yyyy-MM-dd");
                List<Models_API.ExtratoSucata> UltList = new List<Models_API.ExtratoSucata>();
                UltList = await API_Produto.GetExtrato_Sucata(App.uri_Extrato_Sucata + dataSubtraidaFormatada + "/" + dataAtualFormatada + "/"+ CL_COD );
                UltList = UltList.OrderBy(item => item.vA_DATA).ToList();
                if (UltList != null && UltList.Count > 0)
                {
                    foreach (var item in UltList)
                    {
                        var viewCell = new ViewCell
                        {
                        };
                        var meuGrid = new Grid
                        {
                            ColumnDefinitions =
                            {
                                new ColumnDefinition { Width = new GridLength(100) }, // Coluna 0
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(60) },   // Coluna 1
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(80) },   // Coluna 2
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(60) },   // Coluna 3
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(80) },   // Coluna 4
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(80) },   // Coluna 5
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                // ... outras colunas
                            },
                            BackgroundColor = UltList.IndexOf(item) % 2 == 0 ? Color.White : Color.LightGray
                        };

                        // Crie os Labels
                        var lblData = new Label { Text = item.VA_DATA_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblVenda = new Label { Text = item.Venda_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblPesos = new Label { Text = item.Peso_S_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblCod = new Label { Text = item.Cod_Dev_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblPesoe = new Label { Text = item.Peso_E_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblSaldo = new Label { Text = item.Saldo_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        // Crie o BoxView para o espaço entre colunas
                        var espacoEntreColunas0 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas1 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas2 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas3 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas4 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas5 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        // Defina as colunas para os Labels e o BoxView
                        Grid.SetColumn(lblData, 0); // Label de Data na coluna 0
                        Grid.SetColumn(espacoEntreColunas0, 1); // Espaço entre colunas
                        Grid.SetColumn(lblVenda, 2); // Label de Venda na coluna 2
                        Grid.SetColumn(espacoEntreColunas1, 3); // Espaço entre colunas
                        Grid.SetColumn(lblPesos, 4); // Label de Peso na coluna 4
                        Grid.SetColumn(espacoEntreColunas2, 5); // Label de Data na coluna 0
                        Grid.SetColumn(lblCod, 6); // Espaço entre colunas
                        Grid.SetColumn(espacoEntreColunas3, 7); // Label de Venda na coluna 2
                        Grid.SetColumn(lblPesoe, 8); // Espaço entre colunas
                        Grid.SetColumn(espacoEntreColunas4, 9); // Label de Peso na coluna 4
                        Grid.SetColumn(lblSaldo, 10); // Label de Data na coluna 0
                        Grid.SetColumn(espacoEntreColunas5, 11); // Espaço entre colunas
                        

                        // Adicione os Labels e o BoxView ao Grid
                        meuGrid.Children.Add(lblData);
                        meuGrid.Children.Add(espacoEntreColunas0);
                        meuGrid.Children.Add(lblVenda);
                        meuGrid.Children.Add(espacoEntreColunas1);
                        meuGrid.Children.Add(lblPesos);
                        meuGrid.Children.Add(lblCod);
                        meuGrid.Children.Add(espacoEntreColunas2);
                        meuGrid.Children.Add(lblPesoe);
                        meuGrid.Children.Add(espacoEntreColunas3);
                        meuGrid.Children.Add(lblSaldo);
                        meuGrid.Children.Add(espacoEntreColunas4);
                        meuGrid.Children.Add(espacoEntreColunas5);
                        

                        // Adicione o Grid à sua página (ou onde for necessário)
                        viewCell.View = meuGrid;
                        
                        minhaTableView = this.FindByName<TableView>("MinhaTableView");
                        tableSection = minhaTableView.Root[0];

                        // Adicione a View à TableSection
                        tableSection.Add(viewCell);

                    }

                    //listView.ItemsSource = UltList;
                    lbl_anterior.Text = UltList[0].SaldoAnterior_Convertido;
                    stk_grid.IsVisible = true;
                }
                else
                {
                    await DisplayAlert("SWVendas", "Não foram encontradas Vendas para este cliente!", "Ok");
                }
            }
            catch(Exception ex)
            {
                await DisplayAlert("SWVendas", "Verifique se está conectado a internet!", "Ok");
            }

        }
    }
}