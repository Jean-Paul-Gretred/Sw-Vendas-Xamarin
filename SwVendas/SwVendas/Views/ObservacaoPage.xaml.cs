using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ObservacaoPage : ContentPage
    {
        T_PEDIDO_VENDA_VENDEDOR pedido = new T_PEDIDO_VENDA_VENDEDOR();
        public ObservacaoPage(T_PEDIDO_VENDA_VENDEDOR pvv)
        {
            InitializeComponent();

            pedido = pvv;
            if (!pedido.PV_OBS.Equals("O vendedor não adicionou observações!"))
            {
                txt_Obs.Text = pedido.PV_OBS;
            }
        }

        private void Salvar(object sender, System.EventArgs e)
        {
            App.Observacao = txt_Obs.Text;

            pedido.PV_OBS = txt_Obs.Text;

            App.Database.Update_PVV(pedido);

            Navigation.PopModalAsync();
        }

        private void Cancelar(object sender, System.EventArgs e)
        {
            Navigation.PopModalAsync();
        }
    }
}