using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProdutoVendidoFornecedorFV : ContentPage
    {
        
        float total = 0;
        int totalQtd = 0;
        public ProdutoVendidoFornecedorFV()
        {
            InitializeComponent();
            
            DateTime dataAtual = DateTime.Now;
            DateTime dataSubtraida = dataAtual.AddDays(-30);
            dt_ini.Date = dataSubtraida;
            dt_fim.Date = dataAtual;
        }

        public async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                
                total = 0;
                totalQtd = 0;
                lbl_total.Text = " ";
                lbl_totalQtd.Text = " ";

                var minhaTableView = this.FindByName<TableView>("MinhaTableView");
                var tableSection = minhaTableView.Root[0];
                tableSection.Clear();
                string dataAtualFormatada = dt_fim.Date.ToString("yyyy-MM-dd");
                string dataSubtraidaFormatada = dt_ini.Date.ToString("yyyy-MM-dd");
                string codFor = string.IsNullOrEmpty(Entry_CodFor.Text) ? "%20" : Entry_CodFor.Text;

                List<Models_API.ProdudoVendidoFornecedorFV> List_filtrado1 = new List<Models_API.ProdudoVendidoFornecedorFV>();
                List_filtrado1 = await API_Produto.GetProdutoVendidoFornecedorFV(App.uri_produto_vendido_fornecedor + dataSubtraidaFormatada + "/" + dataAtualFormatada +"/"+ App.LoginID + "/" + codFor);
                List_filtrado1 = List_filtrado1.OrderBy(item => item.SP_DESCRIÇÃO).ToList();
                if (List_filtrado1 != null && List_filtrado1.Count > 0)
                {
                    foreach (var item in List_filtrado1)
                    {
                        var viewCell = new ViewCell
                        {
                        };
                        var meuGrid = new Grid
                        {
                            ColumnDefinitions =
                            {
                                new ColumnDefinition { Width = new GridLength(70) }, // Coluna 0
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(70) },   // Coluna 1
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(110) },   // Coluna 2
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(110) },   // Coluna 3
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(70) },   // Coluna 1
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(110) },   // Coluna 2
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(130) },   // Coluna 3
                                new ColumnDefinition { Width = new GridLength(1) }, 
                                // ... outras colunas
                            },
                            BackgroundColor = List_filtrado1.IndexOf(item) % 2 == 0 ? Color.White : Color.LightGray
                        };

                        // Crie os Labels
                        var lblprcod = new Label { Text = item.PR_COD, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lbluncod = new Label { Text = item.UN_COD, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lbldesc = new Label { Text = item.PR_DESCRIÇÃO, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblsubgrupo = new Label { Text = item.SP_DESCRIÇÃO, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblqtd = new Label { Text = item.QtD_TOTAL.ToString(), FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblmedia = new Label { Text = item.ValoR_UNIT_MEDIO_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblvalor = new Label { Text = item.ValoR_TOTAL_VENDA_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.CenterAndExpand };

                        total = total + item.ValoR_TOTAL_VENDA;
                        totalQtd = totalQtd + (int)item.QtD_TOTAL;
                        // Crie o BoxView para o espaço entre colunas
                        var espacoEntreColunas0 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas1 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas2 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas3 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas4 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas5 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas6 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        // Defina as colunas para os Labels e o BoxView
                        Grid.SetColumn(lblprcod, 0); // Label de Data na coluna 0
                        Grid.SetColumn(espacoEntreColunas0, 1); // Espaço entre colunas
                        Grid.SetColumn(lbluncod, 2); // Label de Venda na coluna 2
                        Grid.SetColumn(espacoEntreColunas1, 3); // Espaço entre colunas
                        Grid.SetColumn(lbldesc, 4); // Label de Peso na coluna 4
                        Grid.SetColumn(espacoEntreColunas2, 5); // Label de Data na coluna 0
                        Grid.SetColumn(lblsubgrupo, 6); // Espaço entre colunas
                        Grid.SetColumn(espacoEntreColunas3, 7); // Label de Venda na coluna 2
                        Grid.SetColumn(lblqtd, 8); // Label de Venda na coluna 2
                        Grid.SetColumn(espacoEntreColunas4, 9); // Espaço entre colunas
                        Grid.SetColumn(lblmedia, 10); // Label de Peso na coluna 4
                        Grid.SetColumn(espacoEntreColunas5, 11); // Label de Data na coluna 0
                        Grid.SetColumn(lblvalor, 12); // Espaço entre colunas
                        Grid.SetColumn(espacoEntreColunas6, 13); // Label de Venda na coluna 2



                        // Adicione os Labels e o BoxView ao Grid
                        meuGrid.Children.Add(lblprcod);
                        meuGrid.Children.Add(espacoEntreColunas0);
                        meuGrid.Children.Add(lbluncod);
                        meuGrid.Children.Add(espacoEntreColunas1);
                        meuGrid.Children.Add(lbldesc);
                        meuGrid.Children.Add(lblsubgrupo);
                        meuGrid.Children.Add(espacoEntreColunas2);
                        meuGrid.Children.Add(espacoEntreColunas3);
                        meuGrid.Children.Add(lblqtd);
                        meuGrid.Children.Add(espacoEntreColunas4);
                        meuGrid.Children.Add(lblmedia);
                        meuGrid.Children.Add(lblvalor);
                        meuGrid.Children.Add(espacoEntreColunas5);
                        meuGrid.Children.Add(espacoEntreColunas6);


                        // Adicione o Grid à sua página (ou onde for necessário)
                        viewCell.View = meuGrid;

                        minhaTableView = this.FindByName<TableView>("MinhaTableView");
                        tableSection = minhaTableView.Root[0];

                        // Adicione a View à TableSection
                        tableSection.Add(viewCell);

                    }

                    //listView.ItemsSource = UltList;
                    //lbl_anterior.Text = UltList[0].SaldoAnterior_Convertido;
                    string total_aux = total.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));
                    lbl_total.Text = total_aux;
                    string totalqtd_aux = totalQtd.ToString();
                    lbl_totalQtd.Text = totalqtd_aux;
                    stk_grid.IsVisible = true;
                }
                else
                {
                    await DisplayAlert("SWVendas", "Não foram encontrados produtos", "Ok");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("SWVendas", "Verifique se está conectado a internet!", "Ok");
            }

        }
    }
}