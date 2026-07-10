using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RelatorioPage : ContentPage
    {
        string dataIni = "", dataFim;
        public RelatorioPage()
        {
            InitializeComponent();

            some();

            lbl_SemItem.Text = "";
            lbl_SemItem.IsVisible = false;

            dtp_INI.Date = new DateTime(dtp_INI.Date.Year, dtp_INI.Date.Month, 1);
        }

        // CARREGAMENTO DA LISTA DE PEDIDO
        protected async void CarregarLista()
        {
            ((App)App.Current).ResumeAtTodoId = -1;

            // INTERNO
            try
            {
                List<ConsultaPedidoVendaNoServidor> cpvs = new List<ConsultaPedidoVendaNoServidor>();
                string codVendedor = await App.Database.GetLogin_Retorna_ID();
                string LINK = App.uri_ConsultaPedidosNoServicor + codVendedor + "/" + dataIni + "/" + dataFim;

                cpvs = await API_Pedido_Venda.GetConsultaPedidoVendaNoServidor(LINK);

                double vlr = 0;

                if (cpvs.Count == 0)
                {
                    DateTime dtIni, dtFim;

                    dtIni = Convert.ToDateTime(dataIni);
                    dtFim = Convert.ToDateTime(dataFim);

                    lbl_SemItem.IsVisible = true;
                    lbl_SemItem.Text = "Nenhuma venda encontrada no período de " + dtIni.ToString("dd/MM/yyyy") + " à " + dtFim.ToString("dd/MM/yyyy") + " no servidor.";
                }
                else
                {
                    ListaProdutos_API.ItemsSource = cpvs;

                    foreach (var item in cpvs)
                    {
                        vlr += (double)item.VALOR_PV;
                    }
                }

                lbl_Vlr_Total.Text = await App.cultInfo((decimal)vlr);
            }
            catch (Exception)
            {
                await this.DisplayAlert("SwVendas", "Não foi possível estabelecer conexão com o servidor!", "OK");
            }
        }

        private void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {

        }

        public async void BuscarPedidos(object sender, EventArgs e)
        {
            try
            {
                lbl_SemItem.Text = "";
                lbl_SemItem.IsVisible = false;

                aparece();

                await Task.Delay(2000);
                // PEGA A DATA DE INICIO
                DateTime dt = dtp_INI.Date;
                dataIni = dt.ToString("yyyy-MM-dd'T'HH':'mm':'ss");
                // PEGA A DATA FINAL
                dt = dtp_FIM.Date;
                DateTime dtIncrementado = dt.AddDays(1);
                dataFim = dtIncrementado.ToString("yyyy-MM-dd'T'HH':'mm':'ss");
                CarregarLista();

                some();
            }
            catch (Exception ex)
            {
                some();
                if (ex != null)
                {
                    //Tratar erro aqui
                }
            }
        }

        // LOADING
        public async void aparece()
        {
            actInd.IsRunning = true;
            actInd.IsVisible = true;
            lbl_aguarde.IsVisible = true;
            btn_pesquisar.IsEnabled = false;
        }
        public async void some()
        {
            actInd.IsRunning = false;
            actInd.IsVisible = false;
            lbl_aguarde.IsVisible = false;
            btn_pesquisar.IsEnabled = true;
        }

        
    }
}