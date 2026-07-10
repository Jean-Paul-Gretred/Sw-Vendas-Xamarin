using System;
using System.Collections.ObjectModel;
using Xamarin.Forms;

namespace SwVendas
{
    //public class Lista_PV : INotifyPropertyChanged
    public class Lista_PV
    {
        public string codigo_produto { get; set; }
        public string descricao_produto { get; set; }
        public string unidade_produto { get; set; }
        public float valor_unitario { get; set; }
        public string valor_exibicao { get; set; }
        public string valor_com_desconto { get; set; }
        public string valor_reposicao { get; set; }
        public float qtd_pedida { get; set; }
        public string qtd_estoque { get; set; }
        public string qtd_embalagem { get; set; }
        public string perc_desc { get; set; }
        public string pr_cod_for { get; set; }
        public string pr_mod_for { get; set; }
        public string preco_promocional { get; set; }
        public string data_promocao
        {
            get
            {
                DateTime dtini = Convert.ToDateTime(dt_ini);
                DateTime dtfim = Convert.ToDateTime(dt_fim);
                string data_ini = dtini.ToString("dd/MM/yyyy");
                string data_fim = dtfim.ToString("dd/MM/yyyy");
                return data_ini + " à " + data_fim;
            }
            
        }
        public string data_fim_promocao { get; set; }
        public string dt_ini { get; set; }
        public string dt_fim { get; set; }
        public string dat_cad { get; set; }
        public string codigo_barra { get; set; }

        //public string lbl_preco { get; set; }

        // CALCULOS
        public float total_item { get; set; }
        public float total_pedido { get; set; }
        public string total_item_Exibicao { get; set; }
        public string total_pedido_Exibicao { get; set; }

        // BINDINGS FIXOS *******************************************
        public static string lbl_Desconto = "Pço Desconto: ";
        public string Lbl_Desconto
        {
            get { return lbl_Desconto; }
            set { lbl_Desconto = value; }
        }

        public static string lbl_perc_Desconto = "Perc Desc: ";
        public string Lbl_Perc_Desconto
        {
            get { return lbl_perc_Desconto; }
            set { lbl_perc_Desconto = value; }
        }

        public static string lbl_Preco = "Preço: ";
        public string Lbl_Preco
        {
            get { return lbl_Preco; }
            set { lbl_Preco = value; }
        }

        public static string lbl_Promocional;
        public string Lbl_Promocional
        {
            get { return lbl_Promocional; }
            set { lbl_Promocional = value; }
        }

        // **********************************************************

        // PARÂMETROS XAML*******************************************
        public static string isVisible;
        public string IsVisible
        {
            get { return isVisible; }
            set { isVisible = value; }
        }

        public static string colorLBL;
        public string ColorLBL
        {
            get { return colorLBL; }
            set { colorLBL = value; }
        }
        // **********************************************************

        // IMAGEM
        public ImageSource imagem { get; set; }
        
        public string colorItem { get; set; }

        public bool PromocaoValida
        {
            get
            {
                //DateTime dtini = Convert.ToDateTime(dt_ini);
                //DateTime dtfim = Convert.ToDateTime(dt_fim);
                //DateTime dtnow = DateTime.Now;
                if(preco_promocional == null || preco_promocional == "") {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            
        }
        public string V_desc
        {
            get
            {
                return perc_desc + "%";
            }
        }
        

       
    }
}
