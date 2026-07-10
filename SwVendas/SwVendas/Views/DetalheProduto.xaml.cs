using SwVendas.Views;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Essentials;
using static Android.Content.ClipData;
using System.IO;
using ceTe.DynamicPDF.Imaging;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DetalheProduto : ContentPage
    {
        T_CONDICAO_PAGAMENTO cp = new T_CONDICAO_PAGAMENTO();
        T_PRODUTO pr = new T_PRODUTO();
        T_CLIENTE cl = new T_CLIENTE();
        public string imagePath = "";
        List<T_ITEM_PEDIDO_VENDA_VENDEDOR> itms = new List<T_ITEM_PEDIDO_VENDA_VENDEDOR>();
        T_GRUPO gp = new T_GRUPO();
        T_VENDEDOR_PS VP = new T_VENDEDOR_PS();
        T_VENDEDOR_PS VP2 = new T_VENDEDOR_PS();
        public bool insertUpdate,PromocaoValida;
        public string COD_CLI = "", COD_CondPag = "", tv_Cod = "", pv_Cod = "", ve_Cod = "", prCod = "", condPag = "", vlr_rep, unCod = "";
        
        public int descMax = -1, qtdItens = 0;
        public char CcondPag = ' ';
        public Decimal valorDecimal = 0;
        public Decimal valorDecimalaux = 0;        
        public CultureInfo culture = new CultureInfo("pt-BR");
        public DetalheProduto(bool insertUpdateParam, string COD_CLI, string COD_CondPag, string tv_Cod, string pv_Cod, string ve_Cod, int qtdItens, string prCod, string valorExibicao , string desc, bool PromocaoValida, string condPag, string vlr_rep, string unCod, string valor_unitario)
        {
            InitializeComponent();
            
                
            
            insertUpdate = insertUpdateParam;
            this.COD_CLI = COD_CLI;
            this.COD_CondPag = COD_CondPag;
            this.tv_Cod = tv_Cod;
            this.pv_Cod = pv_Cod;
            this.ve_Cod = ve_Cod;
            this.prCod = prCod;
            this.qtdItens = qtdItens + 1;
            this.PromocaoValida = PromocaoValida;
            this.condPag = condPag;
            this.vlr_rep = vlr_rep;
            this.unCod=unCod;
            if(insertUpdate == false)
            {
                lbl_desc.IsEnabled = false;
                entr_Desc.IsEnabled = false;
                lbl_Npreco.IsEnabled = false;
                entr_Npreco.IsEnabled = false;
            }
            if(condPag != null && condPag != "")
            {
                CcondPag = condPag[0];
                
            }
            else
            {
                CcondPag = ' ';
            }
            CarouselView1.ItemsSource = PedidosPage.Imagens;
            try
            {
                imagePath = DA_Database.FotosCompartilhar[0];

            }
            catch { }
            
                string valorString = valorExibicao;
            
            if (prCod != " ")
            {
                try
                {

                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        try
                        {
                            pr = await App.Database.GetProduto_EspecificoAsync2(prCod, unCod);
                            gp = await App.Database.GetGrupoProduto_EspecificoAsync(pr.GP_COD);
                            if (COD_CLI != null && COD_CLI != "")
                            {
                                cl = await App.Database.GetCliente_EspecificoAsync(COD_CLI);
                            }
                            lbl_gp.Text = gp.GP_DESCRIÇÃO;
                            lbl_qtdEstoque.Text = pr.VD_QTD_EST;
                            lbl_DataEstoque.Text = pr.DATA_ESTOQUE;
                            UpdateEstoque();
                        }
                        catch (Exception) { }
                    });
                }
                catch (Exception) { }
            }
            

            // Remover o símbolo de moeda e espaços em branco
            valorString = valorString.Replace(culture.NumberFormat.CurrencySymbol, "").Trim();

            // Converter para decimal
            
            if (decimal.TryParse(valorString, NumberStyles.Currency, culture, out valorDecimal))
            {
                // O valor foi convertido com sucesso
                Console.WriteLine(valorDecimal);
            }
            else
            {
                // A conversão falhou
                Console.WriteLine("Falha na conversão");
            }
            if (CcondPag == '*')
            {
                entr_Npreco.Text = "";
                stk_PrecoRepo.IsVisible = true;
            }
            else
            {
                entr_Npreco.Text = valorDecimal.ToString();
            }
            entr_Desc.Text = desc;
            Device.BeginInvokeOnMainThread(async() =>
            {
                pr = await App.Database.GetProduto_EspecificoAsync(prCod);                
                
                try
                {
                    //lbl_desc.IsVisible = false;
                    //entr_Desc.IsVisible = false;
                    
                    VP = await App.Database.Get_VendedorPS_Especifico_Async(App.LoginID, "2");

                    if (VP == null) { VP = await App.Database.Get_VendedorPS_Especifico_Async("*", "2"); }

                    // RESTAURA A ESTRUTURA DO OBJETO PARA EVITAR ERRO FATAL
                    if (VP == null) { VP = new T_VENDEDOR_PS(); }

                    if (VP.VP_VALOR.Equals("N"))
                    {
                        lbl_desc.IsVisible = false;
                        entr_Desc.IsVisible = false;
                        lbl_Npreco.IsVisible = false;
                        entr_Npreco.IsVisible = false;

                        Grid.SetColumn(lbl_qtde, 0);
                        Grid.SetColumn(entr_Qtd, 1);
                        Grid.SetColumn(addButton, 2);

                        lbl_qtde.Text = "Quantidade: ";
                    }

                    itms = await App.Database.Get_IPVV_Atual_Async(this.pv_Cod);
                }
                catch (Exception)
                {
                    // FORMA DE MOSTRAR O ERRO QUANDO O VISUAL STUDIO PARALIZA (AQUELA CAIXINHA ESTRANHA DE ERROS)
                    //throw new Exception("Não foi possível fazer alguma coisa daí de cima!");
                }
            });
        }

        protected override void OnAppearing() // 11:21 25/06/19
        {
            base.OnAppearing();

            //UpdateEstoque();

            Device.BeginInvokeOnMainThread(async () =>
            {
                if (insertUpdate)
                {
                    btnDeletar.IsVisible = false;
                    entr_Qtd.Text = "";
                    entr_Qtd.Focus();
                    addButton.Text = "Adicionar";
                }
                else
                {
                    entr_Qtd.Focus();
                    addButton.Text = "Alterar";
                }
            });
        }

        async void OnDismissButtonClicked(object sender, EventArgs e)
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

        async void Add_Alterar_Item(object sender, EventArgs e)
        {
            // App.Pvv CONTÉM AS INFORMAÇÕES DO PEDIDO ATUAL;

            if (App.Pvv.PV_STATUS == "E")
            {
                await DisplayAlert("SW Vendas", "Você está no modo EDITAR PEDIDO.\nNão é permitido adicionar itens a um pedido já enviado.", "Ok");

                //Device.BeginInvokeOnMainThread(async () => // ATIVAR AUTO-SAVE DO PEDIDO
                //{
                //    var result = await this.DisplayAlert("SwVendas", "Deseja salvar o pedido atual para iniciar um novo pedido?", "Sim", "Não");
                //    if (result)
                //    {
                //        App.Auth_SalvarPedido = true;
                //    }
                //    else
                //    {
                //        App.Auth_SalvarPedido = false;
                //    }
                //});
            }
            else
            {
                T_ITEM_PEDIDO_VENDA_VENDEDOR ipvv = new T_ITEM_PEDIDO_VENDA_VENDEDOR();
                List<T_ITEM_PEDIDO_VENDA_VENDEDOR> ultimo_ipvv = await App.Database.Get_Ultimo_IPVV_Async(pv_Cod);

                if(ultimo_ipvv.Count == 0)
                {
                    ipvv.IP_ITEM = 1;
                }
                else
                {
                    ipvv.IP_ITEM = ultimo_ipvv[0].IP_ITEM + 1;
                }

                //if (App.Pvv.VE_COD != null || App.Pvv.TV_COD != null || App.Pvv.PV_COD != null)
                //{
                ipvv.VE_COD = ve_Cod;
                ipvv.TV_COD = tv_Cod;
                ipvv.PV_COD = pv_Cod;
                //ipvv.IP_ITEM = qtdItens;
                ipvv.PR_COD = lbl_prCod.Text;
                ipvv.UN_COD = lbl_unCod.Text;
                ipvv.IP_QTD_PEDIDA = entr_Qtd.Text == "" ? ipvv.IP_QTD_PEDIDA : Convert.ToDecimal(entr_Qtd.Text);
                ipvv.IP_QTD_ATENDIDA = entr_Qtd.Text == "" || entr_Qtd.Text == null ? ipvv.IP_QTD_ATENDIDA : Convert.ToDecimal(entr_Qtd.Text);
                if (PromocaoValida == true && entr_Desc.Text != null && entr_Desc.Text != "" && entr_Desc.Text != "0")
                {
                    entr_Npreco.Text = valorDecimal.ToString();
                    string novo_preco1 = entr_Npreco.Text.Replace(",", ".");
                    ipvv.IP_VLR_UNIT_INFO = Convert.ToDecimal(novo_preco1);
                    
                }
                    if (CcondPag == '*' && vlr_rep != "" && vlr_rep != null)
                {
                    ipvv.IP_VLR_UNIT = pr.VLR_UNIT_ULT_COMPRA;
                }
                else
                {
                    if (pr.PM_DAT_INICIO != null && pr.PM_DAT_FIM != null && pr.IM_VLR_UNIT != null)
                    {
                        DateTime dt = Convert.ToDateTime(pr.PM_DAT_FIM);

                        if (PromocaoValida == false)
                        {
                            ipvv.IP_VLR_UNIT = lbl_vlrUnit.Text == null ? ipvv.IP_VLR_UNIT : pr.VD_VLR_UNIT;
                        }
                        else
                        {
                            ipvv.IP_VLR_UNIT = lbl_vlrUnit.Text == null ? ipvv.IP_VLR_UNIT : pr.IM_VLR_UNIT;
                        }
                    }
                    else
                    {
                        ipvv.IP_VLR_UNIT = lbl_vlrUnit.Text == null ? ipvv.IP_VLR_UNIT : pr.VD_VLR_UNIT;
                    }
                    
                        if (entr_Npreco != null && entr_Npreco.Text != "")
                    {
                        entr_Npreco.Text = entr_Npreco.Text.Replace(".", ",").Replace(culture.NumberFormat.CurrencySymbol, "").Trim();
                        decimal.TryParse(entr_Npreco.Text, NumberStyles.Number, culture, out valorDecimalaux);
                        if (PromocaoValida == true && entr_Npreco.Text.Replace(",", ".") != valorDecimal.ToString())
                        {
                            await DisplayAlert("SW Vendas", "Este produto já esta em promoção, não é permitido alteração no preço!", "Ok");
                            entr_Npreco.Text = valorDecimal.ToString();
                            string novo_preco1 = entr_Npreco.Text.Replace(",", ".");
                            ipvv.IP_VLR_UNIT = Convert.ToDecimal(novo_preco1);
                        }
                        else if ((valorDecimalaux) < (valorDecimal - (valorDecimal * Convert.ToInt32(cl.CL_DESC_MAX) / 100)) && cl.CL_DESC_MAX != 0 && cl.CL_DESC_MAX != null) {
                            await DisplayAlert("SW Vendas", "Valor mínimo permitido: " + (valorDecimal - (valorDecimal * Convert.ToInt32(cl.CL_DESC_MAX) / 100)).ToString(), "Ok");
                            string novo_preco2 = (valorDecimal - (valorDecimal * Convert.ToInt32(cl.CL_DESC_MAX) / 100)).ToString().Replace(",", ".");
                            ipvv.IP_VLR_UNIT = Convert.ToDecimal(novo_preco2);
                        }
                        else if ((valorDecimalaux) < (valorDecimal - (valorDecimal * Convert.ToInt32(cp.CP_DESC_MAX) / 100)) && cp.CP_DESC_MAX != 0 && cp.CP_DESC_MAX != null)
                        {
                            await DisplayAlert("SW Vendas", "Valor mínimo permitido: " + (valorDecimal - (valorDecimal * Convert.ToInt32(cp.CP_DESC_MAX) / 100)).ToString(), "Ok");
                            string novo_preco2 = (valorDecimal - (valorDecimal * Convert.ToInt32(cp.CP_DESC_MAX) / 100)).ToString().Replace(",", ".");
                            ipvv.IP_VLR_UNIT = Convert.ToDecimal(novo_preco2);
                        }
                        else if ((valorDecimalaux) < (valorDecimal - (valorDecimal * Convert.ToInt32(pr.PR_DESC_MAX) / 100)) && pr.PR_DESC_MAX != 0 && pr.PR_DESC_MAX != null)
                        {
                            await DisplayAlert("SW Vendas", "Valor mínimo permitido: " + (valorDecimal - (valorDecimal * Convert.ToInt32(pr.PR_DESC_MAX) / 100)).ToString(), "Ok");
                            string novo_preco2 = (valorDecimal - (valorDecimal * Convert.ToInt32(pr.PR_DESC_MAX) / 100)).ToString().Replace(",", ".");
                            ipvv.IP_VLR_UNIT = Convert.ToDecimal(novo_preco2);
                        }
                        else {
                            string novo_preco = entr_Npreco.Text.Replace(",", ".");
                            ipvv.IP_VLR_UNIT = Convert.ToDecimal(novo_preco);
                        }
                    }
                }

                //ipvv.IP_VLR_DESC = entr_vrlDesc.Text == null ? ipvv.IP_VLR_DESC : Convert.ToDecimal(entr_vrlDesc.Text); // ternário
                //ipvv.IP_PERC_DESC = entr_Desc.Text == null || entr_Desc.Text == "" ? ipvv.IP_PERC_DESC : Convert.ToDecimal(entr_Desc.Text);
                if (entr_Desc.Text == null || entr_Desc.Text == "")
                {
                    ipvv.IP_PERC_DESC = 0;
                }
                else
                {
                    ipvv.IP_PERC_DESC = Convert.ToDecimal(entr_Desc.Text);
                }
                if (PromocaoValida == true && entr_Desc.Text != null && entr_Desc.Text != "" && entr_Desc.Text != "0")
                {
                    await DisplayAlert("SW Vendas", "Este produto já esta em promoção, não é permitido desconto!", "Ok");
                    ipvv.IP_PERC_DESC = 0;
                }
                else if (entr_Npreco.Text.Replace(",", ".") != valorDecimal.ToString() && entr_Desc.Text != null && entr_Desc.Text != "" && entr_Desc.Text != "0")
                {
                    await DisplayAlert("SW Vendas", "O preço já foi alterado, não é possível dar desconto", "Ok");
                    entr_Desc.Text = "0";
                    ipvv.IP_PERC_DESC = 0;
                }
                //else if (pr.PR_DESC_MAX == 0)
                //{
                //    descMax = -1; // NENHUM DESCONTO PODE SER APLICADO
                //    if (entr_Desc.Text != "0" && entr_Desc.Text != "" && entr_Desc.Text != null)
                //    {
                //        await DisplayAlert("SW Vendas", "Este produto não tem desconto.", "Ok");
                //    }
                //    entr_Desc.Text = "0";
                //    ipvv.IP_PERC_DESC = 0;
                //}
                else if (cp.CP_DESC_MAX == null && cl.CL_DESC_MAX == null && pr.PR_DESC_MAX == null)
                {
                    descMax = 0; // DESCONTO LIBERADO TOTALMENTE
                }
                else if (cp.CP_DESC_MAX != 0 && cp.CP_DESC_MAX != null)
                {
                    try
                    {
                        descMax = Convert.ToInt32(cp.CP_DESC_MAX); // VALOR MÁXIMO DE DESCONTO
                        if (descMax < ipvv.IP_PERC_DESC)
                        {
                            ipvv.IP_PERC_DESC = descMax;
                            await DisplayAlert("SW Vendas", "Desconto limitado em: " + descMax + "%", "Ok");
                        }
                    }
                    catch (Exception) { throw; }
                }
                else if (cl.CL_DESC_MAX != 0 && cl.CL_DESC_MAX != null)
                {
                    try
                    {
                        descMax = Convert.ToInt32(cl.CL_DESC_MAX); // VALOR MÁXIMO DE DESCONTO
                        if (descMax < ipvv.IP_PERC_DESC)
                        {
                            ipvv.IP_PERC_DESC = descMax;
                            await DisplayAlert("SW Vendas", "Desconto limitado em: " + descMax + "%", "Ok");
                        }
                    }
                    catch (Exception) { throw; }
                }
                else if (pr.PR_DESC_MAX != 0 && pr.PR_DESC_MAX != null)
                {
                    try
                    {
                        descMax = Convert.ToInt32(pr.PR_DESC_MAX); // VALOR MÁXIMO DE DESCONTO
                        if (descMax < ipvv.IP_PERC_DESC)
                        {
                            ipvv.IP_PERC_DESC = descMax;
                            await DisplayAlert("SW Vendas", "Desconto limitado em: " + descMax + "%", "Ok");
                        }
                    }
                    catch (Exception) { throw; }
                }
                //ipvv.IP_QTD_CONFERIDA = PRECISA CONFERIR

                //if(pr.IM_VLR_UNIT != null) { ipvv.IP_VLR_UNIT = pr.IM_VLR_UNIT; }

                if (insertUpdate == true)
                {
                    string msg = "";

                    try
                    {
                        int qtdEstoqueControle = Convert.ToInt32(lbl_qtdEstoque.Text);
                        VP2 = await App.Database.Get_VendedorPS_Especifico_Async(App.LoginID, "4");
                        if (VP2 == null) { VP2 = await App.Database.Get_VendedorPS_Especifico_Async("*", "4"); }

                        // RESTAURA A ESTRUTURA DO OBJETO PARA EVITAR ERRO FATAL
                        if (VP2 == null) { VP2 = new T_VENDEDOR_PS(); }

                        if (qtdEstoqueControle >= 0 || VP2.VP_VALOR == "S")
                        {

                            try
                            {
                                if (Convert.ToInt32(entr_Qtd.Text) <= 0)
                                {
                                    await this.DisplayAlert("SwVendas", "Não é possível adicionar Zero ou Menos que Zero, informe um valor positivo!", "Ok");
                                }
                                else
                                {
                                    if (entr_Qtd.Text == "" || entr_Qtd.Text == null)
                                    {
                                        await this.DisplayAlert("SwVendas", "Certifique se de que preencheu o campo Quantidade", "Ok");
                                    }
                                    else
                                    {
                                        if (ipvv.IP_QTD_ATENDIDA != null)
                                        {
                                            //if (entr_Desc.Text != null || entr_Desc.Text != "") { ipvv.IP_VLR_UNIT = Desconto(ipvv.IP_VLR_UNIT, ipvv.IP_PERC_DESC); }
                                            try
                                            {
                                                msg = "adicionado";

                                                // CHECAR DESCONTO MÁXIMO AQUI *************************************************
                                                if (VP.VP_VALOR == "S")
                                                {
                                                    cl = await App.Database.GetCliente_EspecificoAsync(COD_CLI);

                                                    if (cl == null)
                                                    {
                                                        //await this.DisplayAlert("SwVendas", "Para analise de desconto você precisa informar um CLIENTE existente na base de dados. \nDeseja fazer isso agora?", "Ok");
                                                        var result = await this.DisplayAlert("SwVendas", "Para analise de desconto você precisa informar um CLIENTE existente na base de dados. \nDeseja fazer isso agora?", "Sim", "Não");
                                                        if (result)
                                                        {
                                                            await Navigation.PopAsync();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        cp = await App.Database.Get_CondicaoPagamento_EspecificaAsync(COD_CondPag);

                                                        if (cp == null)
                                                        {
                                                            //await this.DisplayAlert("SwVendas", "Para analise de desconto você precisa informar uma CONDIÇÃO DE PAGAMENTO existente na base de dados. \nDeseja fazer isso agora?", "Não", "Sim");
                                                            var result = await this.DisplayAlert("SwVendas", "Para analise de desconto você precisa informar uma CONDIÇÃO DE PAGAMENTO existente na base de dados. \nDeseja fazer isso agora?", "Sim", "Não");
                                                            if (result)
                                                            {
                                                                await Navigation.PopAsync();
                                                            }
                                                        }
                                                    }

                                                    pr = await App.Database.GetProduto_EspecificoAsync(ipvv.PR_COD);

                                                    // CONTROLE DE DESCONTO *****************************************************************************


                                                    // SOLUÇÃO GAMBIARRA (TENTAR SOLUCIONAR RÁPIDO)????????????????????????
                                                    if (cl.CL_DESC_MAX == 0) { cl.CL_DESC_MAX = null; }
                                                    if (cp.CP_DESC_MAX == 0) { cp.CP_DESC_MAX = null; }
                                                    // ????????????????????????????????????????????????????????????????????


                                                    
                                                    // **************************************************************************************************

                                                    if (cl != null && cp != null && pr != null)
                                                    {
                                                        // criar trava artificial usando ipvv.VE_COD, ipvv.TV_COD, ipvv.PV_COD;
                                                        // retirar depois que entrar sistema de kit

                                                        bool validacao = false;

                                                        foreach (var item in itms)
                                                        {
                                                            if(ipvv.VE_COD.Equals(item.VE_COD) && ipvv.TV_COD.Equals(item.TV_COD) && ipvv.PV_COD.Equals(item.PV_COD) && ipvv.PR_COD.Equals(item.PR_COD) && ipvv.UN_COD.Equals(item.UN_COD))
                                                            {
                                                                validacao = true;
                                                                break;
                                                            }
                                                        }

                                                        if (validacao) // retirar depois que entrar sistema de kit
                                                        {
                                                            msg = "alterado";
                                                            UpdateItem(ipvv);
                                                        }
                                                        else
                                                        {
                                                            bool insert = App.Database.Insert_IPVV(ipvv);
                                                            if (insert == false)
                                                            {
                                                                msg = "alterado";
                                                                UpdateItem(ipvv);
                                                            }
                                                            else
                                                            {
                                                                App.ThreadCtrl.atualiza = true;
                                                                await Navigation.PopAsync();
                                                            }
                                                        }
                                                    }
                                                }
                                                else // QUANDO NÃO HÁ DESCONTO
                                                {
                                                    // criar trava artificial usando ipvv.VE_COD, ipvv.TV_COD, ipvv.PV_COD;
                                                    // retirar depois que entrar sistema de kit

                                                    bool validacao = false;

                                                    foreach (var i in itms)
                                                    {
                                                        if (ipvv.VE_COD.Equals(i.VE_COD) && ipvv.TV_COD.Equals(i.TV_COD) && ipvv.PV_COD.Equals(i.PV_COD) && ipvv.PR_COD.Equals(i.PR_COD) && ipvv.UN_COD.Equals(i.UN_COD))
                                                        {
                                                            validacao = true;
                                                            break;
                                                        }
                                                    }

                                                    if (validacao) // retirar depois que entrar sistema de kit
                                                    {
                                                        msg = "alterado";
                                                        UpdateItem(ipvv);
                                                    }
                                                    else
                                                    {
                                                        bool insert = App.Database.Insert_IPVV(ipvv);
                                                        if (insert == false)
                                                        {
                                                            msg = "alterado";
                                                            UpdateItem(ipvv);
                                                        }
                                                        else
                                                        {
                                                            App.ThreadCtrl.atualiza = true;
                                                            await Navigation.PopAsync();
                                                        }
                                                    }
                                                }
                                                // *****************************************************************************
                                            }
                                            catch (Exception)
                                            {

                                            }
                                        }
                                        else
                                            await DisplayAlert("Sw Vendas", "Favor preencher a quantidade!", "Ok");
                                    }
                                }
                            }
                            catch (Exception)
                            {
                                await DisplayAlert("Sw Vendas", "Verifique se você está preencendo o campo quantidade corretamente.", "Ok");
                            }
                        }
                        else
                        {
                            await DisplayAlert("Sw Vendas", "Um produto com estoque negativo ou zerado não pode ser vendido.", "Ok");
                        }
                    }
                    catch (Exception)
                    {
                        
                    }

                    //if (ipvv.IP_QTD_ATENDIDA != null)
                    //    await DisplayAlert("Sw Vendas", "Produto " + msg + " com sucesso!", "Ok");
                }
                else
                {
                    if (ipvv.IP_QTD_ATENDIDA != null)
                    {
                        
                        await App.Database.Update_IPVV_Async(ipvv);
                        App.ThreadCtrl.atualiza = true;
                    }
                    else
                    {
                        await DisplayAlert("Sw Vendas", "Favor preencher a quantidade!", "Ok");
                    }

                    await DisplayAlert("Sw Vendas", "Item do pedido alterado!", "Ok");
                    await Navigation.PopAsync();
                }
                //}
                //else
                //{
                //    App.Pvv = new T_PEDIDO_VENDA_VENDEDOR();
                //    await DisplayAlert("Sw Vendas", "Por favor especifique os dados do pedido ou reinicie seu app!", "Ok");
                //}
                //if (ipvv.IP_QTD_ATENDIDA != null)
                //    await Navigation.PopAsync();
            }
        }

        private async void OnImageTapped(object sender, EventArgs e)
        {
            var imageCarousel = (Image)sender;
            var imageSource = imageCarousel.Source as FileImageSource;
            ImageSource imagem = ImageSource.FromFile(imageSource);

            await Navigation.PushModalAsync(new ImagemZoom(imagem));
        }

        private async void Compartilhar_Clicked(object sender, EventArgs e)
        {
            try
            {

                if (File.Exists(imagePath))
                {
                    string tempFilePath = Path.Combine(FileSystem.CacheDirectory, "temp_image.jpg");
                    if (File.Exists(tempFilePath))
                    {
                        // O arquivo temporário já existe, exclua-o
                        File.Delete(tempFilePath);
                    }

                    File.Copy(imagePath, tempFilePath);

                    // Compartilhar a imagem via WhatsApp
                    await Share.RequestAsync(new ShareFileRequest
                    {
                        Title = "Compartilhar imagem",
                        File = new ShareFile(tempFilePath)
                    });
                }


                else
                {
                    await DisplayAlert("SwVendas", "Não possui imagem", "Sim");

                }


            }
            catch (Exception ex) { }


        }
        private void CarouselView1_PositionChanged(object sender, PositionChangedEventArgs e)
        {
            try
            {
                int selectedIndex = e.CurrentPosition;
                imagePath = DA_Database.FotosCompartilhar[selectedIndex];
            }
            catch { }
        }

        private async void UltPedidos_Clicked(object sender, EventArgs e)
        {
            try
            {
                List<Models_API.Ultimos_Pedidos> UltList = new List<Models_API.Ultimos_Pedidos>();
                UltList = await API_Produto.GetUltimosPedidos(App.uri_Ultimos_pedidos + COD_CLI + "/" + pr.PR_COD);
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

        

        private async void UpdateItem(T_ITEM_PEDIDO_VENDA_VENDEDOR ipvv)
        {
            var result = await this.DisplayAlert("SwVendas", "Este produto já está na lista! \nDeseja alterá-lo?", "Sim", "Não");
            if (result)
            {
                await App.Database.Update_IPVV_Async(ipvv);
                App.ThreadCtrl.atualiza = true;
            }
            await Navigation.PopAsync();
        }

        //public Decimal? Desconto(Decimal? valr, Decimal? perc_desc) { return (valr - ((valr * perc_desc) / 100)); }

        private async void DeletarItem(object sender, EventArgs e)
        {
            try
            {
                // App.Pvv CONTÉM AS INFORMAÇÕES DO PEDIDO ATUAL;
                T_ITEM_PEDIDO_VENDA_VENDEDOR ipvv = new T_ITEM_PEDIDO_VENDA_VENDEDOR();
                List<T_ITEM_PEDIDO_VENDA_VENDEDOR> ipvvLista = new List<T_ITEM_PEDIDO_VENDA_VENDEDOR>();

                var result = await this.DisplayAlert("SwVendas", "Deseja remover este item?", "Sim", "Não");
                if (result)
                {
                    if (App.Pvv.VE_COD != null || App.Pvv.TV_COD != null || App.Pvv.PV_COD != null)
                    {
                        ipvv.VE_COD = App.Pvv.VE_COD;
                        ipvv.TV_COD = App.Pvv.TV_COD;
                        ipvv.PV_COD = App.Pvv.PV_COD;
                        ipvv.PR_COD = lbl_prCod.Text;
                        ipvv.UN_COD = lbl_unCod.Text;
                        ipvv.IP_QTD_PEDIDA = entr_Qtd.Text == "" ? ipvv.IP_QTD_PEDIDA : Convert.ToDecimal(entr_Qtd.Text);
                        ipvv.IP_QTD_ATENDIDA = entr_Qtd.Text == "" ? ipvv.IP_QTD_ATENDIDA : Convert.ToDecimal(entr_Qtd.Text);

                        if (pr.PM_DAT_INICIO != null && pr.PM_DAT_FIM != null && pr.IM_VLR_UNIT != null)
                        {
                            DateTime dt = Convert.ToDateTime(pr.PM_DAT_FIM);

                            if (PromocaoValida == false)
                            {
                                ipvv.IP_VLR_UNIT = lbl_vlrUnit.Text == null ? ipvv.IP_VLR_UNIT : pr.VD_VLR_UNIT;
                            }
                            else
                            {
                                ipvv.IP_VLR_UNIT = lbl_vlrUnit.Text == null ? ipvv.IP_VLR_UNIT : pr.IM_VLR_UNIT;
                            }
                        }
                        else
                        {
                            ipvv.IP_VLR_UNIT = lbl_vlrUnit.Text == null ? ipvv.IP_VLR_UNIT : pr.VD_VLR_UNIT;
                        }



                        if (ipvv.IP_QTD_ATENDIDA != null)
                        {
                            ipvvLista = await App.Database.Get_IPVV_Atual_Async(ipvv.PV_COD);

                            var ipvv_recuperaIpItem = ipvvLista.Where(x => x.PR_COD == ipvv.PR_COD).ToList();

                            ipvvLista.Remove(ipvv_recuperaIpItem[0]);
                            await App.Database.Delete_ItemVenda_Async(ipvv_recuperaIpItem[0]);

                            foreach (var item in ipvvLista)
                            {
                                item.IP_ITEM = item.IP_ITEM * -1;
                                await App.Database.Update_IPVV_IPItem_Async(item);
                            }

                            int i = 0;

                            foreach (var item in ipvvLista)
                            {
                                ipvvLista[i].IP_ITEM = i + 1;

                                await App.Database.Update_IPVV_IPItem_Async(ipvvLista[i]);

                                i++;
                            }

                            App.ThreadCtrl.atualiza = true;
                        }
                        else
                        {
                            await DisplayAlert("Sw Vendas", "Erro ao deletar o item!", "Ok");
                        }

                        await DisplayAlert("Sw Vendas", "Produto Removido com sucesso!", "Ok");

                        await Navigation.PopAsync();
                    }
                }
            }
            catch (Exception) { }
        }

        public void UpdateEstoque()
        {
            Models_API.T_ESTOQUE est = new Models_API.T_ESTOQUE();

            Device.BeginInvokeOnMainThread(async () =>
            {
                aparece();

                try
                {
                    est = new Models_API.T_ESTOQUE();
                    est = await API_Estoque.Get_Estoque(App.uri_Estoque + pr.PR_COD + "/" + pr.UN_COD);


                    //Thread.Sleep(1500);
                    some();

                    DateTime dt = DateTime.Now;
                    pr.DATA_ESTOQUE = dt.ToString("dd/MM/yyyy HH:mm:ss");

                    try
                    {
                        if (est != null)
                        {
                            decimal qtdDeciamal = Convert.ToDecimal(est.VD_QTD_EST);

                            string qttEst = est.VD_QTD_EST.Substring(0, est.VD_QTD_EST.IndexOf("."));

                            //qtdDeciamal = qtdDeciamal / 1000;
                            int qtd_Estoque = Convert.ToInt32(qttEst);
                            pr.VD_QTD_EST = qtd_Estoque.ToString();
                        
                            lbl_qtdEstoque.Text = pr.VD_QTD_EST;
                            

                            await App.Database.Update_ProdutoAsync(pr);

                            if (qtd_Estoque <= 0)
                            {
                                lbl_aguarde.Text = "Estoque atualizado! " + "\n(Sem estoque!)";
                            }
                            else
                            {
                                lbl_aguarde.Text = "Estoque atualizado! ";
                            }
                        }
                        else
                        {
                            lbl_aguarde.Text = "Impossível atualizar estoque!";
                            //int qtd_Estoque = -1;
                            //pr.VD_QTD_EST = qtd_Estoque.ToString();
                            await App.Database.Update_ProdutoAsync(pr);
                        }
                    }
                    catch (Exception)
                    {
                        some();
                        lbl_aguarde.Text = "Impossível atualizar estoque!";
                        
                        await App.Database.Update_ProdutoAsync(pr);
                    }
                }
                catch (Exception)
                {
                    lbl_aguarde.Text = "Impossível atualizar estoque!";
                }
            });
        }

        // LOADING
        public void aparece()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                actInd.IsRunning = true;
                actInd.IsVisible = true;
            });
            //lbl_aguarde.IsVisible = true;
        }
        public void some()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                actInd.IsRunning = false;
                actInd.IsVisible = false;
            });
            //lbl_aguarde.IsVisible = false;
        }
    }
}