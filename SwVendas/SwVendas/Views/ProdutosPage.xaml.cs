using Java.Security;
using SwVendas.Models_Exibicao_Controle;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using ZXing.Net.Mobile.Forms;
using System.Threading.Tasks;
using static Android.Content.ClipData;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SwVendas.Views;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProdutosPage : ContentPage
    {
        public static ObservableCollection<Lista_PV> item_Para_Adicionar_Lista;
        public List<Lista_PV> todos_os_produtos;
        public static ObservableCollection<ImagensSource> Imagens = new ObservableCollection<ImagensSource>();
        List<T_PRODUTO> todosOsProdutos = new List<T_PRODUTO>();
        List<T_GRUPO> grupos = new List<T_GRUPO>();
        public T_GRUPO grupo_Selecionado = new T_GRUPO();
        public string sql = $"SELECT * FROM T_PRODUTO WHERE 1=1 AND PR_SAI_TAB_EXT = 'S'";
        public int offset = 0;
        public int aux = 0;
        public int Nov_dias = 0;
        //bool modoBusca = false;

        public ProdutosPage()
        {
            InitializeComponent();
            ;
            Lista_PV.colorLBL = "Black";
            Lista_PV.isVisible = "False";
            
            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    sql = $"SELECT * FROM T_PRODUTO WHERE 1=1 AND PR_SAI_TAB_EXT = 'S'";
                    todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                    grupos = await App.Database.Get_GrupoProduto_Async();
                    T_GRUPO aux = new T_GRUPO();
                    aux.GP_DESCRIÇÃO = "SEM FILTRO";
                    grupo_Selecionado.GP_DESCRIÇÃO = "SEM FILTRO";
                    grupos.Insert(0, aux);
                    pkGrupo.ItemsSource = grupos;
                    pkNovidades.ItemsSource = App.ListNovidades;
                    lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                }catch (Exception ex) { }
            });
            //lbl_qtdProd.Text = "Qtd Produtos: --";
            //Lista_PV.orientation = "True";

            // SERÁ INICIADO AO FINAL DO TRANSPORTE AUTOMÁTICO, DESNECESSÁRIO
            // ACONTECER SE O TRANSPORTE AUTOMÁTICO ESTIVER ATIVADO.
            try
            {
                if (!TransporteDados.ThreadCrtlTrsprt_Iniciado)
                {
                    if (!Services.SGE.eliminador_Promocao_ativo)
                    {
                        new Thread(Services.SGE.Eliminar_Promocoes_Vencidas).Start();
                    }
                }
            }
            catch (Exception) { }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            pkBusca.SelectedIndex = 0;
            lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
            mySearchBar_Item_Escolher.Text = "";

        }

       

        private async void ListItemEscolha_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (ListItemEscolha.SelectedItem != null)
            {
                Lista_PV produto = e.SelectedItem as Lista_PV;
                Imagens = new ObservableCollection<ImagensSource>();
                Imagens = await App.Database.Get_Todas_Fotos(produto.codigo_barra);
                var detailPage = new DetalheProduto_Info(" ", produto.codigo_produto,produto.unidade_produto)
                {
                    BindingContext = produto
                };
                ListItemEscolha.SelectedItem = null;
                await Navigation.PushAsync(detailPage);
            }
        }




        private async void MySearchBar_Item_Escolher_SearchButtonPressed(object sender, EventArgs e)
        {
            string searchText = "";
            if (sender is Xamarin.Forms.SearchBar searchBar)
            {
                searchText = searchBar.Text;

            }

            ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
            string picker = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            await Scroll.ScrollToAsync(0, 0, true);


            sql = $"WITH TEMP1 AS (   SELECT " +
                                $" T_ITEM_PROMOCAO.PR_COD," +
                                $" T_ITEM_PROMOCAO.UN_COD," +
                                $" MAX(T_PROMOCAO.PM_COD) AS PM_COD" +
                                $" FROM" +
                                $" T_PROMOCAO" +
                                $" INNER JOIN" +
                                $" T_ITEM_PROMOCAO ON T_PROMOCAO.PM_COD = T_ITEM_PROMOCAO.PM_COD" +
                                $" WHERE 1=1" +
                                $"  AND strftime('%Y-%m-%d', 'now') BETWEEN PM_DAT_INICIO AND PM_DAT_FIM " +
                                $" AND (instr(',' || PM_VALIDADE_CL || ',', ',' || '' || ',') > 0 OR ifnull(PM_VALIDADE_CL, '') = '')" +
                                $"  GROUP BY" +
                                $"  T_ITEM_PROMOCAO.PR_COD, T_ITEM_PROMOCAO.UN_COD" +
                                $" ) " +
                                $" SELECT" +
                                $" T1.*," +
                                $" T2.IM_VLR_UNIT AS IM_VLR_UNIT2 " +
                                $" FROM" +
                                $" T_PRODUTO AS T1" +
                                $" LEFT JOIN (" +
                                $" SELECT" +
                                $" TIP.PR_COD," +
                                $" TIP.UN_COD," +
                                $" IM_VLR_UNIT" +
                                $" FROM" +
                                $" T_ITEM_PROMOCAO AS TIP" +
                                $" INNER JOIN" +
                                $" T_PROMOCAO AS TPM ON TIP.PM_COD = TPM.PM_COD" +
                                $" INNER JOIN" +
                                $" TEMP1 ON TIP.PM_COD = TEMP1.PM_COD" +
                                $" AND TIP.PR_COD = TEMP1.PR_COD" +
                                $" AND TIP.UN_COD = TEMP1.UN_COD" +
                                $" WHERE 1=1" +
                                $"  AND strftime('%Y-%m-%d', 'now') BETWEEN PM_DAT_INICIO AND PM_DAT_FIM " +
                                $" AND (instr(',' || PM_VALIDADE_CL || ',', ',' || '' || ',') > 0 OR ifnull(PM_VALIDADE_CL, '') = '')" +
                                $" ) AS T2 ON T1.PR_COD = T2.PR_COD" +
                                $" AND T1.UN_COD = T2.UN_COD";
            try
            {
                if (picker == null || picker == "")
                {
                    await DisplayAlert("SW Vendas", "Selecione um filtro de consulta!", "Ok");

                }
                else
                {

                    if (picker == "Cód. produto")
                    {

                        sql = sql + $" WHERE 1=1 AND PR_SAI_TAB_EXT = 'S' ";
                        offset = 0;
                        ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                        ObservableCollection<Lista_PV> listaux = await App.Database.Get_Item_Pedido_CodProduto(searchText);
                        if (listaux.Count() > 0)
                        {
                            ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            lbl_qtdProd.Text = "Qtd Produtos: " + listaux.Count();
                            sql = sql + $" AND PR_COD =" + searchText;
                            //sql = sql + $" AND VD_VENDIDO_EXT != 'N' ";
                        }
                        else
                        {
                            await DisplayAlert("SW Vendas", "Produto não encontrado", "Ok");
                        }
                    }
                    else
                    {
                        ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                        //await DisplayAlert("SW Vendas", "ESPIRIQUITI DE BERTO!", "Ok");

                        string sArgumento = "";
                        Opcoes opc = App.Database.Get_OPCOES_Especifica(1);
                        sql = sql + $" WHERE 1=1 AND PR_SAI_TAB_EXT = 'S'";
                        if (grupo_Selecionado.GP_DESCRIÇÃO == "SEM FILTRO") { }
                        else
                        {
                            sql = sql + $" AND GP_COD = '{grupo_Selecionado.GP_COD}' ";
                        }
                        if (opc.estq_zerado == "n")
                        {
                            sql = sql + $" AND VD_QTD_EST > '0' ";
                        }
                        if (chkBox_PM.IsChecked == true)
                        {
                            sql = sql + $" AND T2.IM_VLR_UNIT IS NOT NULL ";
                        }
                        sql = sql + $" AND VD_VENDIDO_EXT != 'N' ";
                        offset = 0;
                        if (searchText.Length == 1)
                        {
                            if (Nov_dias == 15)
                            {
                                sql = sql + $" AND DAT_CAD BETWEEN DATEADD(day, -15, GETDATE()) AND GETDATE()";

                            }
                            else if (Nov_dias == 30)
                            {
                                sql = sql + $" AND DAT_CAD BETWEEN DATEADD(day, -30, GETDATE()) AND GETDATE()";

                            }
                            sql = sql + $" ORDER BY PR_DESCRICAO ASC ";
                            ProdutosPage.item_Para_Adicionar_Lista = await App.Database.Get_Busca_Produtos(sql, offset);
                            todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                            lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                            if (ProdutosPage.item_Para_Adicionar_Lista.Count() > 0)
                            {
                                //modoBusca = true;

                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }
                            else
                            {
                                await DisplayAlert("SwVendas", "Nenhum Produto encontrado!", "OK");

                                ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }

                        }
                        else
                        {

                            if (picker == "Nome do produto")
                            {
                                string[] a1 = searchText.Split(' ');
                                foreach (var itema1 in a1)
                                {
                                    sArgumento = '%' + itema1 + '%';
                                    sArgumento = sArgumento.Replace("%<", "");
                                    sArgumento = sArgumento.Replace(">%", "");

                                    if (sArgumento == "")
                                        sql = sql + $" AND PR_DESCRICAO IS NULL ";
                                    else
                                        sql = sql + $" AND PR_DESCRICAO LIKE '{sArgumento}' COLLATE LATIN1_GENERAL_CI_AI ";
                                }
                                sql = sql + $" ORDER BY PR_DESCRICAO ASC ";
                            }
                            else if (picker == "Marca")
                            {
                                string[] a1 = searchText.Split(' ');
                                foreach (var itema1 in a1)
                                {
                                    sArgumento = '%' + itema1 + '%';
                                    sArgumento = sArgumento.Replace("%<", "");
                                    sArgumento = sArgumento.Replace(">%", "");

                                    if (sArgumento == "")
                                        sql = sql + $" AND PR_COD_FOR IS NULL ";
                                    else
                                        sql = sql + $" AND PR_COD_FOR LIKE '{sArgumento}' COLLATE LATIN1_GENERAL_CI_AI ";
                                }
                                sql = sql + $" ORDER BY PR_DESCRICAO ASC ";

                            }
                            else if (picker == "Referência")
                            {
                                string[] a1 = searchText.Split(' ');
                                foreach (var itema1 in a1)
                                {
                                    sArgumento = '%' + itema1 + '%';
                                    sArgumento = sArgumento.Replace("%<", "");
                                    sArgumento = sArgumento.Replace(">%", "");

                                    if (sArgumento == "")
                                        sql = sql + $" AND PR_MOD_FOR IS NULL ";
                                    else
                                        sql = sql + $" AND PR_MOD_FOR LIKE '{sArgumento}' COLLATE LATIN1_GENERAL_CI_AI ";
                                }
                                sql = sql + $" ORDER BY PR_DESCRICAO ASC ";

                            }

                            ProdutosPage.item_Para_Adicionar_Lista = await App.Database.Get_Busca_Produtos(sql, offset);
                            todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                            lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                            if (ProdutosPage.item_Para_Adicionar_Lista.Count() > 0)
                            {
                                //modoBusca = true;

                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }
                            else
                            {
                                await DisplayAlert("SwVendas", "Nenhum Produto encontrado!", "OK");

                                ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                                ListItemEscolha.ItemsSource = ProdutosPage.item_Para_Adicionar_Lista;
                            }
                        }
                    }
                    try
                    {
                        todosOsProdutos = await App.Database.Get_Total_Produto_NOVO(sql);
                        lbl_qtdProd.Text = "Qtd Produtos: " + todosOsProdutos.Count();
                    }
                    catch { }
                }
            }
            catch (Exception ex) { }

            Nov_dias = 0;
        }

        private void chkBox_PM_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            EventArgs a = new EventArgs();
            string picker1 = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            if (picker1 != null && picker1 != "" && mySearchBar_Item_Escolher.Text != "" && mySearchBar_Item_Escolher != null)
            {
                MySearchBar_Item_Escolher_SearchButtonPressed(mySearchBar_Item_Escolher.Text, a);
            }

        }


       
        // ATUALIZAÇÃO COMPLETA DE ESTOQUE ********************************************************

       
        private async void ListItemEscolha_ItemAppearing(object sender, ItemVisibilityEventArgs e)
        {

            aux++;
            if (aux == 19)
            {
                item_Para_Adicionar_Lista = await App.Database.LoadLoadMoreItems2(e.Item as Lista_PV, sql);
                aux = 0;
                ListItemEscolha.ItemsSource = null;
            }
            ListItemEscolha.ItemsSource = item_Para_Adicionar_Lista;

        }


       
        private async void BuscarPorCodigoDeBarras(object sender, EventArgs e)
        {
            var ScannerPage = new ZXingScannerPage();


            ScannerPage.OnScanResult += (result) =>
            {
                // Parar de escanear
                ScannerPage.IsScanning = false;

                Device.BeginInvokeOnMainThread(async () =>
                {
                    //status = true;
                    await Navigation.PopAsync();
                    ObservableCollection<Lista_PV> lista_PVs = new ObservableCollection<Lista_PV>();
                    try
                    {
                        lista_PVs = await App.Database.Get_Item_Pedido_CodBarra(result.Text);

                        Imagens = new ObservableCollection<ImagensSource>();
                        Imagens = await App.Database.Get_Todas_Fotos(lista_PVs[0].codigo_barra);
                        await Navigation.PopAsync();
                        if (lista_PVs.Count() > 0)
                        {
                            //await DisplayAlert("SwVendas", "Peguei o produto: \nDescrição: " + lista_PVs[0].descricao_produto + "\nPreço: " + lista_PVs[0].valor_exibicao, "Ok");
                            
                                Lista_PV pv = new Lista_PV();

                            var detailPage = new DetalheProduto_Info(" ", lista_PVs[0].codigo_produto, lista_PVs[0].unidade_produto)
                            {
                                BindingContext = lista_PVs[0]
                            };
                            ListItemEscolha.SelectedItem = null;
                            await Navigation.PushAsync(detailPage);
                            
                        }
                        else
                        {
                            await DisplayAlert("SwVendas", "Nenhum produto encontrado!", "Ok");
                        }
                    }
                    catch {
                        await DisplayAlert("SwVendas", "Erro ao Scanear Produto!", "Ok");
                        await Navigation.PopAsync();
                    }


                });
            };

            await Navigation.PushAsync(ScannerPage);
        }

        private void pkBusca_SelectedIndexChanged(object sender, EventArgs e)
        {
            var picker = (Xamarin.Forms.Picker)sender;
            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1)
            {
                mySearchBar_Item_Escolher.Placeholder = (string)picker.ItemsSource[selectedIndex];
            }
        }

        private void pkGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            var picker = (Xamarin.Forms.Picker)sender;
            grupo_Selecionado = (T_GRUPO)picker.SelectedItem;

        }
        private void btn_busca_Clicked(object sender, EventArgs e)
        {
            EventArgs a = new EventArgs();
            string picker2 = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            if (picker2 != null && picker2 != "" && mySearchBar_Item_Escolher.Text != "" && mySearchBar_Item_Escolher != null)
            {
                MySearchBar_Item_Escolher_SearchButtonPressed(mySearchBar_Item_Escolher.Text, a);
            }
        }

        private void RefreshView_Refreshing(object sender, EventArgs e)
        {
            EventArgs a = new EventArgs();

            string picker2 = pkBusca.SelectedItem != null ? pkBusca.SelectedItem.ToString() : string.Empty;
            if (picker2 != null && picker2 != "" && mySearchBar_Item_Escolher.Text != "" && mySearchBar_Item_Escolher != null)
            {
                MySearchBar_Item_Escolher_SearchButtonPressed(mySearchBar_Item_Escolher.Text, a);
            }
            Thread.Sleep(2000);
            ((RefreshView)sender).IsRefreshing = false;


        }

        private void pkNovidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            EventArgs a = new EventArgs();
            var picker = (Xamarin.Forms.Picker)sender;
            Novidades grupo_Selecionado = (Novidades)picker.SelectedItem;
            if(grupo_Selecionado.Dias == "15 dias")
            {
                Nov_dias = 15;
            }
            else if(grupo_Selecionado.Dias == "30 dias")
            {
                Nov_dias = 30;
            }
            else
            {
                Nov_dias = 0;
            }
            Xamarin.Forms.SearchBar searchBar = new Xamarin.Forms.SearchBar();
            searchBar.Text = ".";
            MySearchBar_Item_Escolher_SearchButtonPressed(searchBar, a);
            pkNovidades.SelectedIndex = 2;
        }
        private async void ProdutoVendidofornecedor_Clicked(object sender, EventArgs e)
        {

            await this.Navigation.PushAsync(new ProdutoVendidoFornecedorFV());


        }
    }
}