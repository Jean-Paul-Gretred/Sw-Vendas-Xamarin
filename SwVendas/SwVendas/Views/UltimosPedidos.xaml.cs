using SwVendas.Models_API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;


namespace SwVendas
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class UltimosPedidos : ContentPage
	{
        public UltimosPedidos(List<Ultimos_Pedidos> UltList)
        {
            InitializeComponent();
            Device.BeginInvokeOnMainThread(async () =>
            {
            try
            {
                    var minhaTableView = this.FindByName<TableView>("MinhaTableView");
                    var tableSection = minhaTableView.Root[0];
                    tableSection.Clear();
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
                                    new ColumnDefinition { Width = new GridLength(30) }, // Coluna 0
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                    new ColumnDefinition { Width = new GridLength(75) },   // Coluna 1
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                    new ColumnDefinition { Width = new GridLength(70) },   // Coluna 2
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                    new ColumnDefinition { Width = new GridLength(40) },   // Coluna 3
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                    new ColumnDefinition { Width = new GridLength(100) },   // Coluna 4
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                    new ColumnDefinition { Width = new GridLength(65) },   // Coluna 5
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                    new ColumnDefinition { Width = new GridLength(80) }, // Coluna 0
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                    new ColumnDefinition { Width = new GridLength(100) },   // Coluna 1
                                    new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas

                                    // ... outras colunas
                                },                                
                                BackgroundColor = item.cor_Convertido == "#FA8072" ? Color.FromHex("#FA8072") : UltList.IndexOf(item) % 2 == 0 ? Color.White : Color.LightGray

                            };

                        // Crie os Labels
                        var lblData = new Label { Text = item.filial, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblVenda = new Label { Text = item.VA_DATA_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblPesos = new Label { Text = item.pr_cod, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblCod = new Label { Text = item.emb, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblPesoe = new Label { Text = item.descrição_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblSaldo = new Label { Text = item.qtd_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblvlrunit = new Label { Text = item.vlr_unit_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblvlrtotal = new Label { Text = item.vlr_total_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };

                        // Crie o BoxView para o espaço entre colunas
                        var espacoEntreColunas0 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas1 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas2 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas3 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas4 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas5 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas6 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas7 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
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
                        Grid.SetColumn(lblvlrunit, 12); // Espaço entre colunas
                        Grid.SetColumn(espacoEntreColunas6, 13); // Label de Peso na coluna 4
                        Grid.SetColumn(lblvlrtotal, 14); // Label de Data na coluna 0
                        Grid.SetColumn(espacoEntreColunas7, 15); // Espaço entre colunas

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
                        meuGrid.Children.Add(lblvlrunit);
                        meuGrid.Children.Add(lblvlrtotal);
                        meuGrid.Children.Add(espacoEntreColunas6);
                        meuGrid.Children.Add(espacoEntreColunas7);


                            // Adicione o Grid à sua página (ou onde for necessário)
                            viewCell.View = meuGrid;

                        minhaTableView = this.FindByName<TableView>("MinhaTableView");
                        tableSection = minhaTableView.Root[0];

                        // Adicione a View à TableSection
                        tableSection.Add(viewCell);

                    }
                }
                else
                {
                    await DisplayAlert("SWVendas", "Não foram encontradas Vendas para este cliente!", "Ok");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("SWVendas", "Verifique se está conectado a internet!", "Ok");
            }
            });
        }  
    }
	
}