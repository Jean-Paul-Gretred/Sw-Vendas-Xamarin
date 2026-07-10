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
	public partial class Financeiro_Atrasado : ContentPage
	{
        string CL_COD = "";
        float total = 0;
        public Financeiro_Atrasado ( string clCod)
		{
			InitializeComponent ();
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
                total = 0;
                lbl_total.Text = " ";
                string dataAtualFormatada = dt_fim.Date.ToString("yyyy-MM-dd");
                string dataSubtraidaFormatada = dt_ini.Date.ToString("yyyy-MM-dd");
                List<Models_API.FinanceiroAtrasado> List_filtrado = new List<Models_API.FinanceiroAtrasado>();
                List_filtrado = await API_Produto.GetFinanceiro_Atrasado(App.uri_financeiro_atrasado + CL_COD + "/%20");
                var List_filtrado1 = List_filtrado.Where(item => item.pR_DAT_VEN >= dt_ini.Date && item.pR_DAT_VEN <= dt_fim.Date).ToList();
                List_filtrado1 = List_filtrado1.OrderBy(item => item.pR_DAT_VEN).ToList();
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
                                new ColumnDefinition { Width = new GridLength(110) }, // Coluna 0
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(70) },   // Coluna 1
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(70) },   // Coluna 2
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                new ColumnDefinition { Width = new GridLength(110) },   // Coluna 3
                                new ColumnDefinition { Width = new GridLength(1) },    // Espaço entre colunas
                                
                                // ... outras colunas
                            },
                            BackgroundColor = List_filtrado1.IndexOf(item) % 2 == 0 ? Color.White : Color.LightGray
                        };

                        // Crie os Labels
                        var lblData = new Label { Text = item.VA_DATA_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblVenda = new Label { Text = item.Venda_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblPesos = new Label { Text = item.nuM_PARC, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        var lblCod = new Label { Text = item.Valor_Convertido, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.CenterAndExpand };
                        total = total + item.valoR_PARC_ATRASADO;
                        // Crie o BoxView para o espaço entre colunas
                        var espacoEntreColunas0 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas1 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas2 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        var espacoEntreColunas3 = new BoxView { BackgroundColor = Color.Black, WidthRequest = 1 };
                        // Defina as colunas para os Labels e o BoxView
                        Grid.SetColumn(lblData, 0); // Label de Data na coluna 0
                        Grid.SetColumn(espacoEntreColunas0, 1); // Espaço entre colunas
                        Grid.SetColumn(lblVenda, 2); // Label de Venda na coluna 2
                        Grid.SetColumn(espacoEntreColunas1, 3); // Espaço entre colunas
                        Grid.SetColumn(lblPesos, 4); // Label de Peso na coluna 4
                        Grid.SetColumn(espacoEntreColunas2, 5); // Label de Data na coluna 0
                        Grid.SetColumn(lblCod, 6); // Espaço entre colunas
                        Grid.SetColumn(espacoEntreColunas3, 7); // Label de Venda na coluna 2
                        


                        // Adicione os Labels e o BoxView ao Grid
                        meuGrid.Children.Add(lblData);
                        meuGrid.Children.Add(espacoEntreColunas0);
                        meuGrid.Children.Add(lblVenda);
                        meuGrid.Children.Add(espacoEntreColunas1);
                        meuGrid.Children.Add(lblPesos);
                        meuGrid.Children.Add(lblCod);
                        meuGrid.Children.Add(espacoEntreColunas2);                        
                        meuGrid.Children.Add(espacoEntreColunas3);
                       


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
                    stk_grid.IsVisible = true;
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

        }
    }
}