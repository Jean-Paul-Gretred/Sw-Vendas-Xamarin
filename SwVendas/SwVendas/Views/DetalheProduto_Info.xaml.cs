using SwVendas.IMAGE;

using SwVendas.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Essentials;
using System.IO;
using System.Threading;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DetalheProduto_Info : ContentPage
    {
        T_PRODUTO pr = new T_PRODUTO();
        T_GRUPO gp = new T_GRUPO();
        string clCod = " ";
        string prCod = " ",unCod = "";
        public string imagePath = "";
        //ObservableCollection<FileImageSource> imageSources = new ObservableCollection<FileImageSource> ();
        public DetalheProduto_Info(string clCod, string prCod, string unCod)
        {
            
            InitializeComponent();
            this.clCod=clCod;
            this.prCod=prCod;
            this.unCod=unCod;
            //Lista_PV produto = (Lista_PV)BindingContext;
            //string prCod = produto.codigo_produto;
            CarouselView1.ItemsSource = ProdutosPage.Imagens;
            try
            {
                imagePath = DA_Database.FotosCompartilhar[0];
            }catch(Exception ex) { 
            }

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
        }
        
        private async void Btn_Voltar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
        async  void OnDismissButtonClicked(object sender, EventArgs e)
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
        
        public void UpdateEstoque()
        {
            Models_API.T_ESTOQUE est = new Models_API.T_ESTOQUE();

            Device.BeginInvokeOnMainThread(async () =>
            {
                aparece();

                try
                {
                    est = await API_Estoque.Get_Estoque(App.uri_Estoque + pr.PR_COD + "/" + pr.UN_COD);
                }
                catch (Exception) { }

                //Thread.Sleep(1500);
                some();

                DateTime dt = DateTime.Now;
                pr.DATA_ESTOQUE = dt.ToString("dd/MM/yyyy HH:mm:ss");

                try
                {
                    if (est.VD_QTD_EST != null)
                    {
                        decimal qtdDeciamal = Convert.ToDecimal(est.VD_QTD_EST);

                        string qttEst = est.VD_QTD_EST.Substring(0, est.VD_QTD_EST.IndexOf("."));

                        //qtdDeciamal = qtdDeciamal / 1000;
                        int qtd = Convert.ToInt32(qttEst);
                        pr.VD_QTD_EST = qtd.ToString();

                        lbl_qtdEstoque.Text = qtd.ToString();
                        lbl_MsgEstoque.Text = qtd >= 0 ? "" : " (Sem estoque!)";
                        lbl_DataEstoque.Text = dt.ToString("dd/MM/yyyy HH:mm");

                        await App.Database.Update_ProdutoAsync(pr);

                        lbl_aguarde.Text = "Estoque atualizado!";
                    }
                    else
                    {
                        lbl_aguarde.Text = "Impossível atualizar estoque!";
                    }
                }
                catch (Exception)
                {
                    some();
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
    }
}