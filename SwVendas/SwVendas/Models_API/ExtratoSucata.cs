using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace SwVendas.Models_API
{
    public class ExtratoSucata
    {
        public string cL_COD { get; set; }
        public DateTime vA_DATA { get; set; }
        public string tV_COD { get; set; }
        public string vA_COD { get; set; }
        public float saldO_ANTERIOR { get; set; }
        public float pesO_BRUTO_ENTRADA { get; set; }
        public float pesO_BRUTO_SAIDA { get; set; }
        public string devoluçãO_REF { get; set; }
        public float saldo { get; set; }
        
        public string VA_DATA_Convertido
        {
            get
            {
                
                string dataFormatada = vA_DATA.ToString("dd/MM/yyyy");
                return dataFormatada;
            }
        }
        public string Venda_Convertido
        {
            get
            {

                string vendaFormatada = tV_COD + "-" + vA_COD;
                return vendaFormatada;
            }
        }
        public string Saldo_Convertido
        {
            get
            {
                return saldo.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
        public string SaldoAnterior_Convertido
        {
            get
            {
                return saldO_ANTERIOR.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
        public string Cod_Dev_Convertido
        {
            get
            {
                if (devoluçãO_REF == null)
                {
                    return "-";
                }
                else
                {
                    return devoluçãO_REF;
                }

            }
        }
        public string Peso_E_Convertido
        {
            get
            {
                return pesO_BRUTO_ENTRADA.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
        public string Peso_S_Convertido
        {
            get
            {
                return pesO_BRUTO_SAIDA.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));

            }
        }
    }
   
}

