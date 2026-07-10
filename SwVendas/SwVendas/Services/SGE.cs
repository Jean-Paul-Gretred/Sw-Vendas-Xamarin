using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;

using System;
using System.Collections.Generic;
using System.Threading;

using Xamarin.Essentials;



using ceTe.DynamicPDF;
using ceTe.DynamicPDF.PageElements;
using System.IO;

using System.Threading.Tasks;
using System.Net.Mail;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Collections.ObjectModel;

namespace SwVendas.Services
{
    public class SGE // CLASSE DE (Serviço Geral Estático)
    {
        private static List<T_PRODUTO> prdt_list;
        private static T_PRODUTO prdt;
        
        public static bool eliminador_Promocao_ativo = false;
        public static bool Eliminador_Promocao_ativo
        {
            get { return eliminador_Promocao_ativo; }
            set { eliminador_Promocao_ativo = value; }
        }

        public static void Eliminar_Promocoes_Vencidas()
        {
            DateTime dt;
            Eliminador_Promocao_ativo = true;
            prdt_list = App.Database.Get_Pordutos_Promocoes_NoAsync();

            int tam = prdt_list.Count;

            for (int i = 0; i < tam; i++)
            {
                prdt = prdt_list[i];

                try
                {
                    dt = Convert.ToDateTime(prdt.PM_DAT_FIM);

                    if (dt.Ticks < DateTime.Now.Ticks)
                    {
                        prdt.PM_DAT_INICIO = null;
                        prdt.PM_DAT_FIM = null;
                        prdt.IM_VLR_UNIT = null;

                        App.Database.Eliminar_Promocoes(prdt);
                    }
                }
                catch (Exception) { }

                Thread.Sleep(40);
            }

            Eliminador_Promocao_ativo = false;
        }

        public static async Task<bool> Eliminar_Promocao_Se_Vencida(string codProd)
        {
            try
            {
                T_PRODUTO prod = await App.Database.GetProduto_EspecificoAsync(codProd);

                prod.PM_DAT_INICIO = null;
                prod.PM_DAT_FIM = null;
                prod.IM_VLR_UNIT = null;

                App.Database.Eliminar_Promocoes(prod);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // GOOGLE DRIVE
        public static async void CreateJSON()
        {
            //declarando a variavel do tipo StreamWriter para 
            //abrir ou criar um arquivo para escrita 
            StreamWriter x;

            //Gerando o arquivo
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();

            //cria o arquivo
            var arquivo = pasta.CreateFolder("credential", CreationCollisionOption.OpenIfExists).CreateFile("client_id.json", CreationCollisionOption.OpenIfExists);

            //utilizando o método para criar um arquivo texto
            //e associando o caminho e nome ao metodo
            x = File.CreateText(arquivo.Path);

            string token = "{\"installed\":{\"client_id\":\"194355550294-esqd4re30ms0hpin88183ghlssvngb84.apps.googleusercontent.com\",\"project_id\":\"swvendas\",\"auth_uri\":\"https://accounts.google.com/o/oauth2/auth\",\"token_uri\":\"https://oauth2.googleapis.com/token\",\"auth_provider_x509_cert_url\":\"https://www.googleapis.com/oauth2/v1/certs\",\"client_secret\":\"r-Wcyw1jowPq2aR-MXRduj8j\",\"redirect_uris\":[\"urn:ietf:wg:oauth:2.0:oob\",\"http://localhost\"]}}";
            //string token = "{\"installed\":{\"client_id\":\"194355550294-ibjckcgd2vccku7s47k0q90jiseqd1vt.apps.googleusercontent.com\",\"project_id\":\"swvendas\",\"auth_uri\":\"https://accounts.google.com/o/oauth2/auth\",\"token_uri\":\"https://oauth2.googleapis.com/token\",\"auth_provider_x509_cert_url\":\"https://www.googleapis.com/oauth2/v1/certs\",\"client_secret\":\"Q1NzxD7p4EFkilVa8RHAudOy\",\"redirect_uris\":[\"urn:ietf:wg:oauth:2.0:oob\",\"http://localhost\"]}}";

            x.WriteLine(token);
            //x.WriteLine();

            //fechando o arquivo texto com o método .Close()
            x.Close();

            //GetService();

            //UserCredential crdt = AutenticarAsync();

            string stop = "";
            //Console.ReadKey();


            List<string> recipients = new List<string>();
            recipients.Add("prgomes97@gmail.com");

            //await SendEmail("Batatinha", "Tem que funcionar", recipients);

            //Send_Problem();

        }

        


        public static async Task SendEmail(string subject, string body, List<string> recipients)
        {
            try
            {
                var message = new EmailMessage
                {
                    Subject = subject,
                    Body = body,
                    To = recipients,
                    //Cc = ccRecipients,
                    //Bcc = bccRecipients
                };
                await Email.ComposeAsync(message);
            }
            catch (FeatureNotSupportedException fbsEx)
            {
                // Email is not supported on this device
            }
            catch (Exception ex)
            {
                // Some other exception occurred
            }
        }

        public static bool LogSys(bool updt, Models_Exibicao_Controle.Opcoes opcs, string status, string id_vendedor, string num_venda, string cod_venda, string dat_pedido, string dat_envio, string dataAgora, string mensagem)
        {
            // TO MAKE FILE
            // ID_VENDEDOR
            // **
            // TO MAKE LOG TXT
            // NUM_VENDA, COD_VENDA, DATA_LOG

            bool statusRetorno = false;

            DateTime dt_Log = new DateTime(), dtAgora = DateTime.Now; ;

            try
            {
                opcs = App.Database.Get_OPCOES_Especifica(1);

                try
                {
                    dt_Log = Convert.ToDateTime(opcs.log_data);
                }
                catch (Exception)
                {
                    dt_Log = Convert.ToDateTime("2001/01/01 00:00:00");
                }
            }
            catch (Exception) { }

            if (dtAgora > dt_Log || opcs.log_data == null || updt)
            {
                try
                {
                    dt_Log = dtAgora.AddSeconds(86400); // 24 HORAS

                    if (dt_Log == null || dtAgora == null)
                    {
                        dt_Log = DateTime.Now;
                        dt_Log = dt_Log.AddSeconds(86400);
                    }

                    opcs.id = 1;
                    opcs.log_data = dt_Log.ToString("yyyy/MM/dd HH:mm:ss");

                    App.Database.Update_Opcoes(opcs);
                }
                catch (Exception) { }

                var diretorioAtual = new LocalRootFolder();

                diretorioAtual.CreateFolder(id_vendedor + "_log", CreationCollisionOption.OpenIfExists);

                try // LIMPANDO O ÚLTIMO LOG
                {
                    var file_Delete = System.IO.Path.Combine(diretorioAtual.Path, id_vendedor + "_log.zip");
                    System.IO.File.Delete(file_Delete);
                }
                catch (Exception) { }

                //BSIG2_LITE.db3
                var diretorio_File = System.IO.Path.Combine(diretorioAtual.Path, "BSIG2_LITE.db3");
                var diretorio_Log = System.IO.Path.Combine(diretorioAtual.Path + "/" + id_vendedor + "_log", "BSIG2_LITE.db3");

                try
                {
                    System.IO.File.Copy(diretorio_File, diretorio_Log, true);
                }
                catch (Exception) { }

                try
                {
                    //BSIG2_LITE.db3-shm
                    diretorio_File = System.IO.Path.Combine(diretorioAtual.Path, "BSIG2_LITE.db3-shm");
                    diretorio_Log = System.IO.Path.Combine(diretorioAtual.Path + "/" + id_vendedor + "_log", "BSIG2_LITE.db3-shm");
                    System.IO.File.Copy(diretorio_File, diretorio_Log, true);
                }
                catch (Exception) { }

                try
                {
                    //BSIG2_LITE.db3-wal
                    diretorio_File = System.IO.Path.Combine(diretorioAtual.Path, "BSIG2_LITE.db3-wal");
                    diretorio_Log = System.IO.Path.Combine(diretorioAtual.Path + "/" + id_vendedor + "_log", "BSIG2_LITE.db3-wal");
                    System.IO.File.Copy(diretorio_File, diretorio_Log, true);
                }
                catch (Exception) { }

                try
                {
                    diretorio_File = System.IO.Path.Combine(diretorioAtual.Path + "/" + id_vendedor + "_log");
                    var diretorio_Zip = System.IO.Path.Combine(diretorioAtual.Path, id_vendedor + "_log.zip");
                    ZipFile.CreateFromDirectory(diretorio_File, diretorio_Zip);
                }
                catch (Exception) { }

                MailMessage mail = new MailMessage();

                try
                {
                    diretorio_File = System.IO.Path.Combine(diretorioAtual.Path, id_vendedor + "_log.zip");

                    Attachment file = new Attachment(diretorio_File);

                    mail.Attachments.Add(file);
                }
                catch (Exception) { }

                try
                {
                    SmtpClient SmtpServer = new SmtpClient("smtp.swsoftware.com.br");

                    // Device Model (SMG-950U, iPhone10,6)
                    string device = DeviceInfo.Model;

                    // Manufacturer (Samsung)
                    string manufacturer = DeviceInfo.Manufacturer;

                    // Operating System Version Number (7.0)
                    string version = DeviceInfo.VersionString;

                    // Platform (Android)
                    string platform = DeviceInfo.Platform.ToString();

                    mail.From = new MailAddress("tecnico@swsoftware.com.br");
                    mail.To.Add("atendimento@swsoftware.com.br");

                    //mail.Subject = opcs.nome_empresa + " - ID " + id_vendedor + " " + opcs.nome_empresa + " - " + dat_envio;
                    mail.Subject = App.EmpresaCompilada + " - ID " + id_vendedor + " " + App.EmpresaCompilada + " - " + dat_envio;

                    mail.Body = "- - - - - - - - - - RELATÓRIO - - - - - - - - - -" +
                                "\n\nVersão: ---------------- " + HomePage.versao +
                                "\nCategoria: ------------- " + status +
                                "\nVendedor: ------------- " + id_vendedor +
                                "\nNúmero da Venda: ---- " + num_venda +
                                "\nCódigo da Venda: ----- " + cod_venda +
                                "\nData do pedido: ------ " + dat_pedido +
                                "\nData do envio: -------- " + dat_envio +
                                "\n\nDATA DO LOG: " + dataAgora +
                                "\nMensagem do vendedor: " + mensagem +

                                "\n\nInformações técnicas ---------------------" + 
                                "\nDispositivo: --------- " + manufacturer + " - " + device +
                                "\nPlataforma: --------- " + platform + " " + version;

                    SmtpServer.Port = 587;
                    SmtpServer.Host = "smtp.swsoftware.com.br";
                    SmtpServer.EnableSsl = false;
                    SmtpServer.UseDefaultCredentials = false;
                    SmtpServer.Credentials = new System.Net.NetworkCredential("tecnico@swsoftware.com.br", "Software@1986");

                    SmtpServer.Send(mail);

                    statusRetorno = true;
                }
                catch (Exception) { }
            }
            return statusRetorno;
        }

        // FUNÇÃO TEMPORÁRIA ============================================================================
        public static void DeletarCondicoesPagamentoInadequadas()
        {
            List<T_CONDICAO_PAGAMENTO> cp = new List<T_CONDICAO_PAGAMENTO>();

            cp = App.Database.GetCondPagamento_NoAsync();

            foreach (var item in cp)
            {
                if (!item.CP_COD.Equals("1") && !item.CP_COD.Equals("2") && !item.CP_COD.Equals("4") && !item.CP_COD.Equals("5") && !item.CP_COD.Equals("17") && !item.CP_COD.Equals("30") && !item.CP_COD.Equals("76"))
                {
                    Thread.Sleep(100);
                    App.Database.Delete_CondicaoPagamento_Async(item.CP_COD);
                }
            }
        }

        public static void PDF(string titulo, ObservableCollection<Lista_PV> ipv, string extNome)
        {
            string labelText = "", total = "";
            int posicaoTotal = -1, numPag = ipv.Count, multiploSEIS = 7, y = 100;
            float paginas = numPag;

            // DETERMINA A QUANTIDADE DE PÁGINAS NECESSÁRIAS
            paginas = paginas / 8;
            numPag = (int)paginas;
            if (paginas >= numPag || numPag == 0) { numPag++; }

            //Create a Document object
            Document document = new Document();

            //Create a Page object with required sizes
            Page page = new Page(PageSize.Letter, PageOrientation.Portrait, 54.0f); // 3º parametro é margin

            Label label;

            // ESCREVE OS ITENS
            foreach (var item in ipv)
            {
                posicaoTotal++;
                labelText += "\n\nCód: " + item.codigo_produto + " - Item: " + item.descricao_produto +
                "\nFornecedor: " + item.pr_cod_for + "    Unid: " + item.unidade_produto + "    Quantidade: " + item.qtd_pedida +
                "\nPreço Unitário " + item.valor_exibicao + "   Valor Total Itens: " + item.total_item_Exibicao;

                if (posicaoTotal + 1 == multiploSEIS)
                {
                    page = new Page(PageSize.Letter, PageOrientation.Portrait, 54.0f); // 3º parametro é margin
                    document.Pages.Add(page);

                    if (posicaoTotal + 1 == 7) // ESCREVE O TÍTULO APENAS UMA VEZ
                    {
                        // parametros numericos (x, y, width, height)
                        label = new Label(titulo, 0, 0, 504, 100, Font.Helvetica, 18, TextAlign.Center);
                        page.Elements.Add(label);
                    }

                    label = new Label(labelText, 10, y, 504, 600, Font.TimesRoman, 14, TextAlign.Left);
                    page.Elements.Add(label);

                    y = 0;
                    numPag--;
                    multiploSEIS += 8;
                    labelText = "";
                }

            }

            bool criarUmaPagina = true;

            if(posicaoTotal + 1 < 7) // TÍTULO PARA PEDIDOS COM MENOS DE 6 ITENS
            {
                page = new Page(PageSize.Letter, PageOrientation.Portrait, 54.0f); // 3º parametro é margin
                document.Pages.Add(page);

                // parametros numericos (x, y, width, height)
                label = new Label(titulo, 0, 0, 504, 100, Font.Helvetica, 18, TextAlign.Center);
                page.Elements.Add(label);

                criarUmaPagina = false;
            }

            if (numPag == 1) // SIGNIFICA QUE AINDA FALTA 1 PAGINA PARA SER ESCRITA
            {
                if (criarUmaPagina)
                {
                    y = 0;
                    page = new Page(PageSize.Letter, PageOrientation.Portrait, 54.0f); // 3º parametro é margin
                    document.Pages.Add(page);
                }
                else { y = 100; }

                label = new Label(labelText, 10, y, 504, 600, Font.TimesRoman, 14, TextAlign.Left);
                page.Elements.Add(label);
            }

            label = new Label("\n\n\nTOTAL DO PEDIDO: " + ipv[posicaoTotal].total_pedido_Exibicao, 10, 600, 504, 100, Font.TimesBold, 16, TextAlign.Left);
            page.Elements.Add(label);

            //Gerando o arquivo PDF
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();

            //cria o arquivo
            var arquivo = pasta.CreateFolder("orcamentos", CreationCollisionOption.OpenIfExists).CreateFile("Orcamento_"+ extNome + ".pdf", CreationCollisionOption.OpenIfExists);

            //Save the document.
            document.Draw(arquivo.Path);

            Xamarin.Forms.Device.BeginInvokeOnMainThread(async () =>
            {
                await Launcher.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), arquivo.Path))
                });
            });
        }

        // SISTEMA DE CARGA E ATUALIZAÇÃO DE ESTOQUE COMPLETO ***********************************************************
        public static bool atualização_Estoque_Iniciado = false;
        public static bool Atualização_Estoque_Iniciado
        {
            get { return atualização_Estoque_Iniciado; }
            set { atualização_Estoque_Iniciado = value; }
        }

        public static string percentagem = "0%";
        public static string Percentagem
        {
            get { return percentagem; }
            set { percentagem = value; }
        }

        public static bool connAPI = true;
        public static bool ConnAPI
        {
            get { return connAPI; }
            set { connAPI = value; }
        }

        public static void AtualizarEstoque_Completo()
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(async () =>
            {
                List<Models_API.T_ESTOQUE> est;
                try
                {
                    est = await API_Estoque.Get_Estoque_Completo(App.uri_Estoque_Completo);
                }
                catch (Exception) { est = null; }
                
                if (est != null)
                {
                    ConnAPI = true;
                    atualização_Estoque_Iniciado = true;

                    List<T_PRODUTO> pr = await App.Database.GetProdutosAsync();
                    //List<T_PRODUTO> prUPDATE = new List<T_PRODUTO>();

                    int t = 0, percent = 0;
                    decimal p = 0.00M;

                    int tamanho = pr.Count;

                    for (int i = 0; i < tamanho; i++)
                    {
                        Models_API.T_ESTOQUE estoque = est.Find(c => c.PR_COD.Equals(pr[i].PR_COD));

                        Thread.Sleep(10);

                        if (estoque != null)
                        {
                            if (estoque.PR_COD == pr[i].PR_COD)
                            {
                                pr[i].VD_QTD_EST = estoque.VD_QTD_EST;
                                pr[i].DATA_ESTOQUE = DateTime.Now.ToString("yyyy/mm/dd HH:mm:ss");

                                await App.Database.Update_ProdutoAsync(pr[i]);
                            }
                        }

                        // CALCULO PORCENTAGEM -> LEMBRAR DE TRABALHAR EM VALORES TOTAIS MENORES QUE 100
                        if (p <= t && percent <= 100)
                        {
                            p = ((decimal)tamanho / 100) + p;
                            if (t != 0)
                            {
                                if (tamanho <= 100) { percent += 100 / tamanho; }
                                else { percent++; }
                                Percentagem = percent.ToString() + "%";
                            }
                        }
                        t++;
                    }

                    atualização_Estoque_Iniciado = false;

                    Percentagem = "100%";

                    Thread.Sleep(2000);
                }
                else
                {
                    ConnAPI = false;
                }
            });
        }

        public static void AtualizarEstoque_Completo_NoAsync(List<Models_API.T_ESTOQUE> est)
        {
            if (est != null)
            {
                ConnAPI = true;
                atualização_Estoque_Iniciado = true;

                List<T_PRODUTO> pr = App.Database.GetProdutos_NoAsync();
                //List<T_PRODUTO> prUPDATE = new List<T_PRODUTO>();

                int t = 0, percent = 0;
                decimal p = 0.00M;

                int tamanho = pr.Count;

                for (int i = 0; i < tamanho; i++)
                {
                    Models_API.T_ESTOQUE estoque = est.Find(c => c.PR_COD.Equals(pr[i].PR_COD));

                    Thread.Sleep(20);

                    if (estoque != null)
                    {
                        if (estoque.PR_COD == pr[i].PR_COD)
                        {
                            pr[i].VD_QTD_EST = estoque.VD_QTD_EST;
                            pr[i].DATA_ESTOQUE = DateTime.Now.ToString("yyyy/mm/dd HH:mm:ss");

                            try
                            {
                                App.Database.Update_Estoque(pr[i]);
                            }
                            catch (Exception) { }
                        }
                    }

                    // CALCULO PORCENTAGEM -> LEMBRAR DE TRABALHAR EM VALORES TOTAIS MENORES QUE 100
                    if (p <= t && percent <= 100)
                    {
                        p = ((decimal)tamanho / 100) + p;
                        if (t != 0)
                        {
                            if (tamanho <= 100) { percent += 100 / tamanho; }
                            else { percent++; }
                            Percentagem = percent.ToString() + "%";
                        }
                    }
                    t++;
                }

                atualização_Estoque_Iniciado = false;

                Percentagem = "100%";

                Thread.Sleep(2000);
            }
            else
            {
                ConnAPI = false;
            }
        }

        public static DateTime GetNetworkDateTime(string ntpServer)
        {
            try
            {
                var ntpData = new byte[48];
                ntpData[0] = 0x1B; //LeapIndicator = 0 (no warning), VersionNum = 3 (IPv4 only), Mode = 3 (Client Mode)

                var addresses = Dns.GetHostEntry(ntpServer).AddressList;
                var ipEndPoint = new IPEndPoint(addresses[0], 123);
                var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                socket.Connect(ipEndPoint);
                socket.Send(ntpData);
                socket.Receive(ntpData);
                socket.Close();

                ulong intPart = (ulong)ntpData[40] << 24 | (ulong)ntpData[41] << 16 | (ulong)ntpData[42] << 8 | (ulong)ntpData[43];
                ulong fractPart = (ulong)ntpData[44] << 24 | (ulong)ntpData[45] << 16 | (ulong)ntpData[46] << 8 | (ulong)ntpData[47];

                var milliseconds = (intPart * 1000) + ((fractPart * 1000) / 0x100000000L);
                var networkDateTime = (new DateTime(1900, 1, 1)).AddMilliseconds((long)milliseconds);

                return networkDateTime;
            }
            catch (Exception)
            {
                DateTime dt = new DateTime(2000, 1, 1, 0, 0, 0);
                return dt;
            }
        }

        public static async void SaveImage()
        {
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();

            string extNome = "teste";
            //cria o arquivo



            //Stream stream = GetImageStreamFromUrl("https://pmg-pc:8081/api/produtos/foto?vd_cod_bar=7896871901620");

            var arquivo = pasta.CreateFolder("imgs", CreationCollisionOption.OpenIfExists).CreateFile("Orcamento_" + extNome + ".jpg", CreationCollisionOption.OpenIfExists);

            //stream.CopyTo(stream);
        }

        //Método para transformar a imagem da URL em Stream
        private static Stream GetImageStreamFromUrl(string url)
        {
            Uri image_url_format = new Uri(url);
            WebClient webClient_w = new WebClient();
            try
            {
                webClient_w.DownloadDataAsync(image_url_format);
               // webClient.DownloadDataCompleted += webClient_DownloadDataCompleted;
            }
            catch (Exception ex)
            {
                string deuruim = "";
            }

            using (var webClient = new WebClient())
            {
                var imageBytes = webClient.DownloadData(url);
                if (imageBytes != null && imageBytes.Length > 0)
                {
                    Stream stream = new MemoryStream(imageBytes);
                    return stream;
                }
            }
            return null;
        }
    }
}
