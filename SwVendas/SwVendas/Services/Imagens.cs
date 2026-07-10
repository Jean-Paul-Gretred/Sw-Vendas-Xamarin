using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SwVendas.Models_API;
using SwVendas.Models_Exibicao_Controle;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;
using ZXing.Rendering;
using static Android.Hardware.Camera;

namespace SwVendas.Services
{
    public static class Imagens
    {
        
       

        public static string GetPastaImagens()
        {
            var diretorioAtual = new LocalRootFolder();
            string pastaImagens = "Imagens";
            diretorioAtual.CreateFolder(pastaImagens, CreationCollisionOption.OpenIfExists);
            return System.IO.Path.Combine(diretorioAtual.Path + "/" + pastaImagens + "/");
        }

        // DOWNLOAD FOTOS ------------------------------------------------------------------------------------------
        public static string percent = " ";
        public static string Percent
        {
            get { return percent; }
            set { percent = value; }
        }

        public static bool controle = true;
        public static bool Controle
        {
            get { return controle; }
            set { controle = value; }
        }

        public static async Task BaixarFotosAsync()
        {
          Models_Exibicao_Controle.Opcoes opc = new Models_Exibicao_Controle.Opcoes();
            SERVER svr = new SERVER();  
            svr = await API.API_Server.GetServer(App.uri_Servidor);
            opc = App.Database.Get_OPCOES_Especifica(1);
            List<T_VENDEDOR_PS> parametro = new List<T_VENDEDOR_PS>();

            Percent = "Baixando...";
            controle = true;
            string caminhoFoto = GetPastaImagens();
            DateTime dtAux = Convert.ToDateTime(opc.data_ultima_att_fotos);
            string data = dtAux.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string URI_numero = App.uri_Numero_fotos_atualizadas + data;
            string URI = App.uri_fotos_atualizadas + data + "/";
            int total_fotos = await API.API_Fotos.GetNumeroFotos(URI_numero);
            parametro = await API_Vendedor_PS.GetVendedor_PS(App.uri_Vendedores_PS2);
            int qtd_por_busca = Convert.ToInt32(parametro[2].VP_VALOR);
            int j = (int)Math.Ceiling((double)total_fotos / qtd_por_busca);
            int qtdFotosBaixadas = 0;
            int t = 0, percent = 0, totalProdutos = total_fotos;
            decimal p = 0.00M;
            int i = 0;
            while (j>i)
            {                
                List<Models_API.Foto> fotos = await API.API_Fotos.GetFotos(URI+i);
                if (fotos != null)
                {                 
                    foreach (var item in fotos)
                    {
                        try
                        {
                            var byteArray = Convert.FromBase64String(item.byteS_FOTO);

                            string foto = caminhoFoto + item.nomE_ARQUIVO;

                            if (!System.IO.File.Exists(foto))
                            {
                                File.WriteAllBytes(foto, byteArray);
                                qtdFotosBaixadas++;
                                //return 0; // ARQUIVO GRAVADO COM SUCESSO
                            }
                            else
                            {
                                //return 2; // ARQUIVO JÁ EXISTE

                                File.Delete(foto);
                                File.WriteAllBytes(foto, byteArray);
                                qtdFotosBaixadas++;
                            }
                        }
                        catch (Exception)
                        {
                            // return 1; // ERRO AO TENTAR GRAVAR O ARQUIVO
                        }

                        // CALCULO PORCENTAGEM +++++++++++++++++++++++++++++++++++++++++++++++++++
                        if (p <= t && percent <= 100)
                        {
                            p = ((decimal)totalProdutos / 100) + p;
                            if (t != 0)
                            {
                                if (totalProdutos <= 100) { percent += 100 / totalProdutos; }
                                else { percent++; }

                                Percent = percent.ToString() + "%";
                            }
                        }
                        t++;
                    }                   
                }
                Percent = "100%\nTotal de Fotos Novas: " + total_fotos + "\nFotos Baixadas: " + qtdFotosBaixadas;
                i=i+1;
            }
            
            opc.data_ultima_att_fotos = svr.dataAtualServidor.ToString("yyyy-MM-dd HH:mm:ss.fff");
            App.Database.Update_Opcoes(opc);
            //Thread.Sleep(100000);
            controle = false;
        }
    }
}



