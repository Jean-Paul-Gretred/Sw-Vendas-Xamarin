
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SwVendas.Models_API
{
    public class Ultimos_Pedidos
    {
        public string filial { get; set; }
        public string va_data { get; set; }
        public string pr_cod { get; set; }
        public string emb { get; set; }
        public string descrição { get; set; }
        public Decimal iv_qtd { get; set; }
        public Decimal iv_vlr_unit { get; set; }
        public Decimal total_item { get; set; }
        public string cor { get; set; }
        public string VA_DATA_Convertido
        {
            get
            {
                DateTime dataConvertida;
                DateTime.TryParse(va_data, out dataConvertida);
                string dataFormatada = dataConvertida.ToString("dd/MM/yyyy");
                return dataFormatada;
            }
        }
        public string cor_Convertido
        {
            get
            {
                string corConvertida;
                if (cor == "0")
                {
                    corConvertida = "White";
                    return corConvertida;
                }
                else
                {
                    corConvertida = "#FA8072";
                    return corConvertida;

                }
                
            }
        }
        public string vlr_unit_Convertido
        {
            get
            {
                return iv_vlr_unit.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
        public string qtd_Convertido
        {
            get
            {
                return iv_qtd.ToString("0");

            }
        }
        public string vlr_total_Convertido
        {
            get
            {
                return total_item.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
        public string descrição_Convertido
        {
            get
            {
                return descrição.Substring(0, Math.Min(descrição.Length, 50));

            }
        }
    }

}
