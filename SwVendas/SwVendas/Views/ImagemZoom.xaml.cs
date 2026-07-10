using SwVendas.IMAGE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ImagemZoom : ContentPage
    {
        public ImagemZoom(ImageSource image)
        {
            InitializeComponent();

            imgProduto.Source = image;

            //string source = imgProduto.Source.ToString();

            Content = new Grid
            {
                Padding = new Thickness(20),
                Children = {
                    new PinchToZoomContainer {
                        Content = new Image { Source = imgProduto.Source }
                    }
                }
            };
        }
    }
}