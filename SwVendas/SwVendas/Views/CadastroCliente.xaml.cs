//using Correios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Xml;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CadastroCliente : TabbedPage
    {
        //public static CorreiosApi correiosAPI = new CorreiosApi();
        public static Correios_VM crrVM = new Correios_VM();
        public T_CONTATO_CLIENTE contato = new T_CONTATO_CLIENTE();
        public T_CLIENTE cliente = new T_CLIENTE();
        public List<T_CLIENTE> cl = new List<T_CLIENTE>();

        public CadastroCliente()
        {
            InitializeComponent();

            crrVM.Receber_Endereco("Rua", "Bairro", "Cidade", "Estado");

            // SOMENTE A THREAD PRINCIPAL PODE INTERAGIR COM CERTOS COMPONENTES
            Device.BeginInvokeOnMainThread(() =>
            {
                BindingContext = new Correios_VM();
            });
        }

        async void OnSaveClicked(object sender, System.EventArgs e)
        {

            if (lbl_cnpjpj.Text == null || lbl_cnpjpj.Text.Equals(""))
            {
                await DisplayAlert("Alerta", "Preencha o campo obrigatório 'Cnpj' !", "OK");
            }
            else if (lbl_razaosocialpj.Text == null || lbl_razaosocialpj.Text.Equals(""))
            {
                await DisplayAlert("Alerta", "Preencha o campo obrigatório 'Razao Social' !", "OK");
            }            
            else if (lbl_telefonepj.Text == null || lbl_telefonepj.Text.Equals(""))
            {
                await DisplayAlert("Alerta", "Preencha o campo obrigatório 'Telefone' !", "OK");
            }
            else if (lbl_emailpj.Text == null || lbl_emailpj.Text.Equals(""))
            {
                await DisplayAlert("Alerta", "Preencha o campo obrigatório 'Email' !", "OK");
            }
            else if (lbl_nomeRepresentante.Text == null || lbl_nomeRepresentante.Text.Equals(""))
            {
                await DisplayAlert("Alerta", "Preencha o campo obrigatório 'Nome do comprador' !", "OK");
            }
            else
            {
                cl = await App.Database.GetClienteOffLineAsync();

                if(cl.Count == 0)
                {
                    cliente.CL_COD = "#1";
                }
                else
                {
                    int idProvisorio = 0, aux = 0;

                    for (int i = 0; i < cl.Count; i++)
                    {
                        aux = Convert.ToInt32(new string(cl[i].CL_COD.Where(char.IsDigit).ToArray()));
                        if(idProvisorio < aux) { idProvisorio = aux; }
                    }
                    idProvisorio++;
                    cliente.CL_COD = "#" + idProvisorio.ToString();
                }

                contato.CL_COD = cliente.CL_COD;
                contato.CC_NUM = "1";
                contato.CC_TEL = lbl_telefonepj.Text;
                contato.CC_EMAIL = lbl_emailpj.Text;
                contato.CC_NOME = lbl_nomeRepresentante.Text == "" || lbl_nomeRepresentante.Text == null ? contato.CC_NOME : lbl_nomeRepresentante.Text;

                await App.Database.Insert_ContatoClienteAsync(contato);

                cliente.CL_RAZ_SOCIAL = lbl_razaosocialpj.Text;
                cliente.CL_CGC = lbl_cnpjpj.Text;
                cliente.CL_DAT_CAD = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"); 
                cliente.CL_CREDIBILIDADE = "S";
                cliente.CL_FATURA = "S";
                cliente.CG_COD = "2.2.01.0001";
                cliente.CC_COD = "1";
                cliente.CL_NOM_FANTASIA = lbl_nome_fan.Text == "" || lbl_nome_fan.Text == null ? "" : lbl_nome_fan.Text ;
                await App.Database.Insert_ClienteAsync(cliente);

                

                //ListaCliente.Controle_Carga = true;
                await DisplayAlert("SW Vendas", "O Cliente foi gravado!", "Ok");

                await Navigation.PopAsync();
            }

        }

        public void Refresh() { BindingContext = new Correios_VM(); }
        protected override bool OnBackButtonPressed()
        {


            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PopAsync();
            });


            return true;
        }
        public void BuscarEndereco(object sender, EventArgs e)
        {
            new Thread(BuscarEndrc).Start();
        }

        // PROCESSO EXECUTADO VIA THREAD 
        public void BuscarEndrc()
        {
            // ............................................................................................................................................................
            // EVITA ATÉ SEGUNDA ORDEM O SEGUINTE ERRO
            // "For security reasons DTD is prohibited in this XML document. To enable DTD processing set the ProhibitDtd property on XmlReaderSettings to false and pass the settings into XmlReader.Create method."
            // ESTE ERRO ACONTECE EM "var resultado = correiosAPI.consultaCEP(txtCep.Text.ToString());" AO TENTAR SE CONECATAR AOS CORREIOS COM O API.
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Parse;
            settings.MaxCharactersFromEntities = 1024;
            // ............................................................................................................................................................

            string[] info = new string[4];

            // VARIÁVEIS DE CONTROLE
            bool saida = false, parar = false;
            int cont = 0;

            // AS VEZES OCORRE FALHA NA CONEXÃO, ESTA ESTRUTURA AUTOMÁTICA TENTA REFAZER A CONEXÃO
            while (saida == false)
            {
                try
                {
                    
                }
                catch (Exception) // FAHLA GERAL DE CONEXÃO (SEM INTERNET)
                {
                    // INTERROMPE APÓS 2 TENTATIVAS DE CONEXÃO PARA QUE O USUÁRIO VERIFIQUE SE HÁ INTERNET OU DIGITE O ENDEREÇO MANUALMENTE
                    if (cont == 1)
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            var result = await this.DisplayAlert("SwVendas - Conexão Falhou!", "Não foi possível buscar o endereço pelo CEP, verifique se você tem conexão com a internet! Tentar novamente?", "Sim", "Digitar o endereço!");
                            if (result)
                            {
                                cont = 0;
                            }
                            else { parar = true; }
                        });
                    }
                }
                // INTERROMPE O PROCESSO DE CONEXÃO COM O API DOS CORREIOS
                if (parar == true) { break; }
            }

            if (parar == false)
            {
                crrVM.Receber_Endereco(info[0], info[1], info[2], info[3]);

                // SOMENTE A THREAD PRINCIPAL PODE INTERAGIR COM CERTOS COMPONENTES
                Device.BeginInvokeOnMainThread(() =>
                {
                    BindingContext = new Correios_VM();
                });
            }
        }
    }
}