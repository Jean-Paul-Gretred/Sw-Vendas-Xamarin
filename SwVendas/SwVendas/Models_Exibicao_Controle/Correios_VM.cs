using System.ComponentModel;

namespace SwVendas
{
    public class Correios_VM : INotifyPropertyChanged
    {
        public static string rua = "Rua";
        public static string bairro = "Bairro";
        public static string cidade = "Cidade";
        public static string estado = "Estado";

        // FAZ O BINDING COM A INTERFACE =================================
        public string Rua
        {
            get { return rua; }
            set { rua = value; OnPropertyChanged("Rua"); }
        }

        public string Bairro
        {
            get { return bairro; }
            set { bairro = value; OnPropertyChanged("Bairro"); }
        }

        public string Cidade
        {
            get { return cidade; }
            set { cidade = value; OnPropertyChanged("Cidade"); }
        }

        public string Estado
        {
            get { return estado; }
            set { estado = value; OnPropertyChanged("Estado"); }
        }
        //===============================================================

        // RECEBE AS INFORMAÇÕES E ALIMENTA AS VARIÁVEIS CUJAS INFORMAÇÕES SERÃO EXIBIDAS NA TELA
        public void Receber_Endereco(string rua_P, string bairro_P, string cidade_P, string estado_P)
        {
            rua = rua_P;
            bairro = bairro_P;
            cidade = cidade_P;
            estado = estado_P;
        }

        // TROCA A INFORMAÇÃO DA TELA AO RECEBER NOVA INFORMAÇÃO VIA SET DE FORMA INSTANTÂNEA SEM PERDA DE DADOS
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            var changed = PropertyChanged;
            if (changed != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
