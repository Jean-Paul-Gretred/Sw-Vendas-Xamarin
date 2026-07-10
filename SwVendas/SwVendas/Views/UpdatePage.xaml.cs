using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UpdatePage : ContentPage
    {
        public UpdatePage()
        {
            InitializeComponent();
            aparece();
        }

        public void aparece()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
            actInd.IsRunning = true;
            actInd.IsVisible = true;
            
           
            });
            
        }
        public void some()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                actInd.IsRunning = false;
                actInd.IsVisible = false;
            });
            
        }
    }
}