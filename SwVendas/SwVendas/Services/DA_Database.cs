using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SQLite;
using SwVendas.Models_Exibicao_Controle;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Android.Content.ClipData;
using static Xamarin.Forms.Internals.Profile;

namespace SwVendas
{
    public class DA_Database
    {
        //DEFINA UMA CONEXAO E O  NOME DO BANCO DE DADOS
        public static SQLiteAsyncConnection sqliteconnection;
        public static SQLiteAsyncConnection sqliteconnection_instancia_2;
        public const string DbFileName = "BSIG2_LITE.db3";
        public static int _offset = 0;
        public static List<string> FotosCompartilhar = new List<string>(); 
        List<Lista_PV> infiniteList = new List<Lista_PV>();
        
        public static SQLiteConnection sqliteconnection_No_Async;

        Image webImage;

        public string caminhoFoto = "";

        public DA_Database(string dbPath)
        {
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();
            //cria o arquivo
            var arquivo = pasta.CreateFile(DbFileName, CreationCollisionOption.OpenIfExists);
            //ABRE O BD
            sqliteconnection = new SQLiteAsyncConnection(arquivo.Path);
            sqliteconnection_instancia_2 = new SQLiteAsyncConnection(arquivo.Path);
            sqliteconnection_No_Async = new SQLiteConnection(arquivo.Path); // NÃO ASSINCRONO

            caminhoFoto = Services.Imagens.GetPastaImagens();
        }

        public void Close() { sqliteconnection.CloseAsync(); }
        // Remove itens de alguma tabela
        public async Task<bool> Zera_tabela(string nomeTabela)
        {
            await sqliteconnection.ExecuteAsync("DELETE FROM " + nomeTabela);
            return true;
        }

        // **************** temporario ***************************************************************************************************************************

        public bool TEMP_T_TIPO_VENDA_Tabelas()
        {
            try
            {
                sqliteconnection_No_Async.Query<T_TIPO_VENDA>("INSERT INTO T_TIPO_VENDA (TV_COD, TV_DESCRICAO, TV_PAGA_ADICIONAL2) " +
                                                            "VALUES('1', 'VENDA', 'N'), " +
                                                                   "('2', 'ORÇAMENTO', 'S'), " +
                                                                   "('3', 'VENDA ECF', 'N'), " +
                                                                   "('4', 'ORÇAMENTO4', 'S'), " +
                                                                   "('5', 'VENDA SERIE D', 'N'), " +
                                                                   "('55', 'VENDA', 'N'), " +
                                                                   "('9', 'DEVOLUCAO', 'S')");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool TEMP_T_UNID_PRODUTO_Tabelas()
        {
            try
            {
                sqliteconnection_No_Async.Query<T_UNID_PRODUTO>("INSERT INTO T_UNID_PRODUTO (UN_COD, UN_DESCRICAO, UN_COD_IMP) " +
                                                            "VALUES('BL', 'BLOCO', NULL), " +
                                                                    "('BO', 'BOBINA', NULL), " +
                                                                    "('CJ', 'CONJUNTO', NULL), " +
                                                                    "('CT', 'CARTELA', NULL), " +
                                                                    "('CX', 'CAIXA', NULL), " +
                                                                    "('DZ', 'DUZIA', NULL), " +
                                                                    "('EM', 'EMBAJAGEM', NULL), " +
                                                                    "('JG', 'JOGO', NULL), " +
                                                                    "('KG', 'KILO', NULL), " +
                                                                    "('PC', 'PACOTE', NULL), " +
                                                                    "('PT', 'POTE', NULL), " +
                                                                    "('UN', 'UNIDADE', NULL)");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // **********************************************************************************************************************************
        // *********************************************************** UPDATES DB ***********************************************************
        // **********************************************************************************************************************************

       

        public async Task<bool> ALTERTABLE05_TEMP_T_PRODUTO()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table T_PRODUTO add PR_SAI_TAB_EXT varchar(1)");

                // RESET DE TRANSPORTE DE DADOS --------------------------
                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();
                tat.data = "2000/01/01 00:00:00";
                tat.data_check = "2000/01/01 00:00:00";

                tat.tabela = "T_PRODUTO";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Update_Atualizacao_Tabelas(tat);
                //--------------------------------------------------------
                App.MdgOculta = "Houve uma modificação de update na tabela de produtos do banco de dados, todos os produtos serão transportados novamente. Obrigado pela compreensão!";

                return true;
            }
            catch (Exception) { return false; }
        }

        

        public async Task<bool> ALTERTABLE_04_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add nome_empresa varchar(200)");

                // RESET DE TRANSPORTE DE DADOS --------------------------
                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();
                tat.data = "2000/01/01 00:00:00";
                tat.data_check = "2000/01/01 00:00:00";

                tat.tabela = "T_CONDICAO_PAGAMENTO";
                // FAZ INSSERT SOMENTE SE NÃO EXISTIR (CHAVE -> TABELA)
                await App.Database.Update_Atualizacao_Tabelas(tat);
                //--------------------------------------------------------

                //TransporteDados.CheckEmpresa();
                return true;
            }
            catch (Exception) { return false; }
        }

        public async Task<bool> ALTERTABLE_05_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add log_data datetime");
                return true;
            }
            catch (Exception) { return false; }
        }

        public async Task<bool> ALTERTABLE_06_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add update_controle varchar(20)");
                return true;
            }
            catch (Exception) { return false; }
        }
        
        public async Task<bool> ALTERTABLE_07_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add data_util datetime");
                return true;
            }
            catch (Exception) { return false; }
        }

        public async Task<bool> ALTERTABLE_08_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add data_transporte datetime");
                return true;
            }
            catch (Exception) { return false; }
        }

        public async Task<bool> ALTERTABLE_09_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add download_foto_controle INTEGER");
                return true;
            }
            catch (Exception) { 
                return false; 
            }
        }

        public async Task<bool> ALTERTABLE_10_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add pr_sai_tab VARCHAR(1)");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ALTERTABLE_10_TEMP_PRODUTO()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("DROP TABLE T_PRODUTO");
                await sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PRODUTO ( " +
                                                    "PR_COD varchar(15) NOT NULL," +
                                                    "UN_COD varchar(6) NOT NULL," +
                                                    "PR_DESCRICAO varchar(120) NOT NULL," +
                                                    "PR_DAT_ALTER datetime," +
                                                    "VD_VLR_UNIT money," +
                                                    "VD_QTD_EST decimal(18,8) NOT NULL," +
                                                    "PR_DESC_MAX decimal(18,8)," +
                                                    "VLR_AVISTA_TAB1 decimal(18,8) NOT NULL," +
                                                    "PR_COD_FOR varchar(100)," +
                                                    "PR_MOD_FOR varchar(100)," +
                                                    "PM_DAT_INICIO datetime," +
                                                    "PM_DAT_FIM datetime," +
                                                    "IM_VLR_UNIT money," +
                                                    "DATA_ESTOQUE datetime," +
                                                    "VD_COD_BAR varchar(30)," +
                                                    "PR_SAI_TAB_EXT varchar(1)," +
                                                    "VD_ETIQUETA varchar(1)," +
                                                    "GP_COD varchar(10)," +
                                                    "EMB_MASTER varchar(10)," +

                                                    "PRIMARY KEY(PR_COD,UN_COD)" +
                                                    ");"
                                                 );
                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
                tat.data_check = "2000/01/01 00:00:00";
                tat.data = "2000/01/01 00:00:00";
                tat.tabela = "T_PRODUTO";
                await App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ALTERTABLE_11_TEMP_PRODUTO()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("DROP TABLE T_PRODUTO");
                await sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PRODUTO ( " +
                                                    "PR_COD varchar(15) NOT NULL," +
                                                    "UN_COD varchar(6) NOT NULL," +
                                                    "PR_DESCRICAO varchar(120) NOT NULL," +
                                                    "PR_DAT_ALTER datetime," +
                                                    "VD_VLR_UNIT money," +
                                                    "VD_QTD_EST decimal(18,8) NOT NULL," +
                                                    "PR_DESC_MAX decimal(18,8)," +
                                                    "VLR_AVISTA_TAB1 decimal(18,8) NOT NULL," +
                                                    "PR_COD_FOR varchar(100)," +
                                                    "PR_MOD_FOR varchar(100)," +
                                                    "PM_DAT_INICIO datetime," +
                                                    "PM_DAT_FIM datetime," +
                                                    "IM_VLR_UNIT money," +
                                                    "DATA_ESTOQUE datetime," +
                                                    "VD_COD_BAR varchar(30)," +
                                                    "PR_SAI_TAB_EXT varchar(1)," +
                                                    "VD_ETIQUETA varchar(1)," +
                                                    "GP_COD varchar(10)," +
                                                    "EMB_MASTER varchar(10)," +
                                                    "VLR_UNIT_ULT_COMPRA money," +

                                                    "PRIMARY KEY(PR_COD,UN_COD)" +
                                                    ");"
                                                 );
                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
                tat.data_check = "2001/01/01 00:00:00";
                tat.data = "2001/01/01 00:00:00";
                tat.tabela = "T_PRODUTO";
                await App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ALTERTABLE_12_TEMP_PRODUTO()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("DROP TABLE T_PRODUTO");
                await sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PRODUTO ( " +
                                                    "PR_COD varchar(15) NOT NULL," +
                                                    "UN_COD varchar(6) NOT NULL," +
                                                    "PR_DESCRICAO varchar(120) NOT NULL," +
                                                    "PR_DAT_ALTER datetime," +
                                                    "VD_VLR_UNIT money," +
                                                    "VD_QTD_EST decimal(18,8) NOT NULL," +
                                                    "PR_DESC_MAX decimal(18,8)," +
                                                    "VLR_AVISTA_TAB1 decimal(18,8) NOT NULL," +
                                                    "PR_COD_FOR varchar(100)," +
                                                    "PR_MOD_FOR varchar(100)," +
                                                    "PM_DAT_INICIO datetime," +
                                                    "PM_DAT_FIM datetime," +
                                                    "IM_VLR_UNIT money," +
                                                    "DATA_ESTOQUE datetime," +
                                                    "VD_COD_BAR varchar(30)," +
                                                    "PR_SAI_TAB_EXT varchar(1)," +
                                                    "VD_ETIQUETA varchar(1)," +
                                                    "GP_COD varchar(10)," +
                                                    "EMB_MASTER varchar(10)," +
                                                    "VLR_UNIT_ULT_COMPRA money," +
                                                    "VD_VENDIDO_EXT varchar(10)," +

                                                    "PRIMARY KEY(PR_COD,UN_COD)" +
                                                    ");"
                                                 );
                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
                tat.data_check = "2001/01/01 00:00:00";
                tat.data = "2001/01/01 00:00:00";
                tat.tabela = "T_PRODUTO";
                await App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ALTERTABLE_13_TEMP_PRODUTO()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("DROP TABLE T_PRODUTO");
                await sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PRODUTO ( " +
                                                    "PR_COD varchar(15) NOT NULL," +
                                                    "UN_COD varchar(6) NOT NULL," +
                                                    "PR_DESCRICAO varchar(120) NOT NULL," +
                                                    "PR_DAT_ALTER datetime," +
                                                    "VD_VLR_UNIT money," +
                                                    "VD_QTD_EST decimal(18,8) NOT NULL," +
                                                    "PR_DESC_MAX decimal(18,8)," +
                                                    "VLR_AVISTA_TAB1 decimal(18,8) NOT NULL," +
                                                    "PR_COD_FOR varchar(100)," +
                                                    "PR_MOD_FOR varchar(100)," +
                                                    "PM_DAT_INICIO datetime," +
                                                    "PM_DAT_FIM datetime," +
                                                    "IM_VLR_UNIT money," +
                                                    "DATA_ESTOQUE datetime," +
                                                    "VD_COD_BAR varchar(30)," +
                                                    "PR_SAI_TAB_EXT varchar(1)," +
                                                    "VD_ETIQUETA varchar(1)," +
                                                    "GP_COD varchar(10)," +
                                                    "EMB_MASTER varchar(10)," +
                                                    "VLR_UNIT_ULT_COMPRA money," +
                                                    "VD_VENDIDO_EXT varchar(10)," +
                                                    "DAT_CAD datetime," +

                                                    "PRIMARY KEY(PR_COD,UN_COD)" +
                                                    ");"
                                                 );
                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
                tat.data_check = "2001/01/01 00:00:00";
                tat.data = "2001/01/01 00:00:00";
                tat.tabela = "T_PRODUTO";
                await App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ALTERTABLE_11_TEMP_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add estq_zerado VARCHAR(5)");
                Opcoes opc = new Opcoes();
                opc = Get_OPCOES_Especifica(1);
                opc.estq_zerado = "n";
                Update_Opcoes(opc);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ALTERTABLE_12_TEMP_OPCOES()
        {
            try
            {
                
                Opcoes opc = new Opcoes();
                opc = Get_OPCOES_Especifica(1);
                opc.estq_zerado = "n";
                Update_Opcoes(opc);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UPDATE_TEMP_CONDICAO_PAGAMENTO()
        {
            try
            {
                T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

                tat = await App.Database.Get_Atualizacao_Tabelas_EspecificoAsync("T_CONDICAO_PAGAMENTO");
                tat.data_check = "2000/01/01 00:00:00";
                tat.data = "2000/01/01 00:00:00";
                tat.tabela = "T_CONDICAO_PAGAMENTO";
                await App.Database.Update_Atualizacao_Tabelas(tat); // COM O AWAIT AS VEZES NÃO FAZ
                return true;
            }
            catch (Exception) { return false; }
        }
        

        public async Task<bool> ALTERTABLE_07_TEMP_PROCUTOS()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table T_PRODUTO add DATA_ESTOQUE datetime");
                return true;
            }
            catch (Exception) { return false; }
        }

        public async Task<bool> ALTERTABLE_08_TEMP_PROCUTOS()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table T_PRODUTO add VD_COD_BAR varchar(30)");
                return true;
            }
            catch (Exception) { return false; }
        }
        public async Task<bool> ALTERTABLE_09_TEMP_PROCUTOS()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table T_PRODUTO add GP_COD varchar(10)");
                await sqliteconnection.ExecuteAsync("alter table T_PRODUTO add EMB_MASTER varchar(10)");
                T_ATUALIZACAO_TABELA aux = await Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
          
                aux.data = "2000/01/01 00:00:00";
                aux.data_check = "2000/01/01 00:00:00";
                Update_Atualizacao_Tabelas_NoAsync(aux);
                return true;
            }
            catch (Exception) { return false; }
        }
        public async Task<bool> ALTERTABLE_10_TEMP_PROCUTOS()
        {
            try
            {
                //await sqliteconnection.ExecuteAsync("alter table T_PRODUTO add GP_COD varchar(10)");
                //await sqliteconnection.ExecuteAsync("alter table T_PRODUTO add EMB_MASTER varchar(10)");
                T_ATUALIZACAO_TABELA aux = await Get_Atualizacao_Tabelas_EspecificoAsync("T_PRODUTO");
                aux.data = "2000/01/01 00:00:00";
                aux.data_check = "2000/01/01 00:00:00";
                Update_Atualizacao_Tabelas_NoAsync(aux);
                return true;
            }
            catch (Exception) { return false; }
        }

        public async Task<bool> ALTERTABLE_T_ITEM_PEDIDO_VENDA_VENDEDOR()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table T_ITEM_PEDIDO_VENDA_VENDEDOR add IP_VLR_UNIT_INFO money");
                return true;
            }
            catch (Exception) { return false; }
        }
        public async Task<bool> ALTERTABLE_T_PEDIDO_VENDA()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table T_PEDIDO_VENDA add IT_COD varchar(25)");
                await sqliteconnection.ExecuteAsync("alter table T_PEDIDO_VENDA add PV_COD_RASTREIO varchar(50)");
                return true;
            }
            catch (Exception) { return false; }
        }
        public async Task<bool> ALTERTABLE_T_Opcoes()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add loja_controle varchar(30)");
                
                return true;
            }
            catch (Exception) { return false; }
        }
        public async Task<bool> ALTERTABLE_T_OPCOES()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add data_ultima_att_fotos datetime");
                DateTime data_ultima_att_fotos = new DateTime(2000, 1, 1);
                string data = data_ultima_att_fotos.ToString("yyyy-MM-dd HH:mm:ss.fff");
                //await sqliteconnection.QueryAsync<Models_Exibicao_Controle.Opcoes>("INSERT OR IGNORE INTO OPCOES (id, data_ultima_att_fotos) VALUES(1,'" + data_ultima_att_fotos + "')");
                Opcoes opc = new Opcoes();
                opc= Get_OPCOES_Especifica(1);
                opc.data_ultima_att_fotos = data;
                Update_Opcoes(opc);
                return true;
            }
            catch (Exception) { return false; }
        }
        public async Task<bool> ALTERTABLE_T_OPCOES2()
        {
            try
            {
                try
                {
                    await sqliteconnection.ExecuteAsync("ALTER TABLE OPCOES ADD COLUMN sucata VARCHAR(1)");
                }
                catch (Exception ex)
                {
                    // Lidar com a exceção ou simplesmente ignorá-la
                    Console.WriteLine($"Erro ao executar a alteração na tabela: {ex.Message}");
                }

                Opcoes opc = new Opcoes();
                opc = Get_OPCOES_Especifica(1);
                RetornoSimples rt = new RetornoSimples();
                rt = await API.API_Server.GetParametro(App.uri_ParametroSistema + "549");
                opc.sucata = rt.retorno;
                App.sucata = rt.retorno;
                Update_Opcoes(opc);
                return true;
            }
            catch (Exception e) { return false; }
        }



        public async Task<bool> ALTERTABLE_01_TEMP_T_PEDIDO_VENDA_VENDEDOR()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table T_PEDIDO_VENDA_VENDEDOR add PV_PROCESSO varchar(1)");
                return true;
            }
            catch (Exception) { return false; }
        }

       
      

        // **********************************************************************************************************************************
        // **************************************************** FIM UPDATES DB **************************************************************
        // **********************************************************************************************************************************


        // OPCOES ----------------------------------------
        public async Task<bool> Insert_Opcoes_Padrao(string ddns, string nomeEmpresa, string pr_sai_tab, DateTime data_ultima_att_fotos, string loja, string estq, string sucata)
        {
            try
            {
                await sqliteconnection.QueryAsync<Models_Exibicao_Controle.Opcoes>("INSERT OR IGNORE INTO OPCOES (id, transporte_tempo, transporte_ativo, ddns, nome_empresa, pr_sai_tab,data_ultima_att_fotos,loja_controle,estq_zerado,sucata) VALUES(1, 660, 'Y', '" + ddns + "', '" + nomeEmpresa + "', '" + pr_sai_tab + "', '" + data_ultima_att_fotos + "', '" + loja + "', '" + estq + "', '" + sucata + "')");

                
                return true;
            }
            catch { return false; }
        }

        // COM THREADS
        public Task<Models_Exibicao_Controle.Opcoes> Get_OPCOES_EspecificaAsync(int id)
        {
            try
            {
                return sqliteconnection.Table<Models_Exibicao_Controle.Opcoes>().Where(i => i.id == id).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        // SEM THREADS
        public Models_Exibicao_Controle.Opcoes Get_OPCOES_Especifica(int id)
        {
            try
            {
                return sqliteconnection_No_Async.Table<Models_Exibicao_Controle.Opcoes>().Where(i => i.id == id).FirstOrDefault();
            }
            catch (Exception)
            {
                return new Models_Exibicao_Controle.Opcoes();
            }
        }

        public bool Update_Opcoes(Models_Exibicao_Controle.Opcoes opc)
        {
            try
            {
                sqliteconnection_No_Async.Query<Models_Exibicao_Controle.Opcoes>("UPDATE OPCOES SET transporte_tempo = '" + opc.transporte_tempo.ToString() + "', transporte_ativo = '" + opc.transporte_ativo + "', data_transporte = '" + opc.data_transporte + "', ddns = '" + opc.ddns + "', ip = '" + opc.ip + "', ip_ativo = '" + opc.ip_ativo + "', nome_empresa = '" + opc.nome_empresa + "', log_data = '" + opc.log_data + "', update_controle = '" + opc.update_controle + "', download_foto_controle = '" + opc.download_foto_controle + "', pr_sai_tab = '" + opc.pr_sai_tab + "', data_ultima_att_fotos = '" + opc.data_ultima_att_fotos + "', loja_controle = '" +opc.loja_controle + "', estq_zerado = '" + opc.estq_zerado + "', sucata = '" + opc.sucata + "' WHERE id = '" + opc.id.ToString() + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // TABELA ATUALIZAÇÃO TABELAS --------------------
        public Task<List<T_ATUALIZACAO_TABELA>> Get_Atualizacao_Tabelas()
        {
            return sqliteconnection.Table<T_ATUALIZACAO_TABELA>().ToListAsync();
        }

        public Task<T_ATUALIZACAO_TABELA> Get_Atualizacao_Tabelas_EspecificoAsync(string tbl)
        {
            return sqliteconnection.Table<T_ATUALIZACAO_TABELA>().Where(i => i.tabela == tbl).FirstOrDefaultAsync();
        }

        public async Task<bool> Insert_Atualizacao_Tabelas(T_ATUALIZACAO_TABELA istTable)
        {
            await sqliteconnection.QueryAsync<T_ATUALIZACAO_TABELA>("INSERT OR IGNORE INTO T_ATUALIZACAO_TABELA(tabela, data, data_check) VALUES('" + istTable.tabela + "', '" + istTable.data + "', '" + istTable.data_check + "')");
            return true;
        }

        public bool Update_Atualizacao_Tabelas_NoAsync(T_ATUALIZACAO_TABELA updtTable)
        {
            sqliteconnection_No_Async.Query<T_ITEM_PEDIDO_VENDA_VENDEDOR>("UPDATE T_ATUALIZACAO_TABELA" +
                                                                            " SET data = '" + updtTable.data + "'," +
                                                                            " data_check = '" + updtTable.data_check + "'" +
                                                                            " WHERE tabela = '" + updtTable.tabela + "'"); 
            return true;
        }

        public async Task<bool> Update_Atualizacao_Tabelas(T_ATUALIZACAO_TABELA updtTable)
        {
            try
            {
                await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("UPDATE T_ATUALIZACAO_TABELA" +
                                                   " SET data = '" + updtTable.data + "'," +
                                                   " data_check = '" + updtTable.data_check + "'" +
                                                   " WHERE tabela = '" + updtTable.tabela + "'");
                return true;
            }
            catch { return false; }
        }

        // TABELA CLIENTES
        public Task<List<T_CLIENTE>> GetClienteOffLineAsync()
        {
            try
            {
                //return sqliteconnection.QueryAsync<T_CLIENTE>("SELECT CL_COD FROM T_CLIENTE WHERE CL_COD LIKE '#%' ORDER BY CL_RAZ_SOCIAL DESC LIMIT 1");
                return sqliteconnection.QueryAsync<T_CLIENTE>("SELECT CL_COD FROM T_CLIENTE WHERE CL_COD LIKE '#%' ORDER BY CL_RAZ_SOCIAL DESC");
            }
            catch (Exception)
            {
                return null;
            }
        }

        public Task<List<T_CLIENTE>> GetCliente_LIKE_Async(string thisCli)
        {
            try
            {
                //return sqliteconnection.QueryAsync<T_CLIENTE>("SELECT CL_COD FROM T_CLIENTE WHERE CL_COD LIKE '#%' ORDER BY CL_RAZ_SOCIAL DESC LIMIT 1");
                return sqliteconnection.QueryAsync<T_CLIENTE>("SELECT * FROM T_CLIENTE WHERE CL_COD LIKE '"+ thisCli + "%' ORDER BY CL_RAZ_SOCIAL DESC");
            }
            catch (Exception)
            {
                return null;
            }
        }

        
        public Task<List<T_CLIENTE>> GetClientesAsync()
        {
            return sqliteconnection.Table<T_CLIENTE>().Where(c => c.CL_RAZ_SOCIAL != null).OrderBy(c => c.CL_RAZ_SOCIAL).ToListAsync();
        }
        public Task<List<T_CLIENTE>> GetClientesFantasiaAsync()
        {
            return sqliteconnection.Table<T_CLIENTE>().Where(c => c.CL_NOM_FANTASIA != null && c.CL_NOM_FANTASIA != "").OrderBy(c => c.CL_NOM_FANTASIA).ToListAsync();
        }

        public async Task<bool> Insert_Or_Update_Cliente_Async(T_CLIENTE cliente)
        {
            try
            {
                await sqliteconnection.InsertAsync(cliente);
                return true;
            }
            catch (Exception)
            {
                
                cliente.CL_RAZ_SOCIAL = cliente.CL_RAZ_SOCIAL.Replace("\'", "`");

                if (cliente.CL_NOM_FANTASIA != null)
                    cliente.CL_NOM_FANTASIA = cliente.CL_NOM_FANTASIA.Replace("\'", "`");
                if (cliente.CL_OBS != null)
                    cliente.CL_OBS = cliente.CL_OBS.Replace("\'", "`");

                await sqliteconnection.QueryAsync<T_CLIENTE>("UPDATE T_CLIENTE SET " +
                                                             " CL_RAZ_SOCIAL = '" + cliente.CL_RAZ_SOCIAL + "'," +
                                                             " CL_NOM_FANTASIA = '" + cliente.CL_NOM_FANTASIA + "'," +
                                                             " CL_CGC = '" + cliente.CL_CGC + "'," +
                                                             " CL_INSC_EST = '" + cliente.CL_INSC_EST + "'," +
                                                             " CL_DAT_CAD = '" + cliente.CL_DAT_CAD + "'," +
                                                             " CL_CREDIBILIDADE = '" + cliente.CL_CREDIBILIDADE + "'," +
                                                             " CL_FATURA = '" + cliente.CL_FATURA + "'," +
                                                             " CL_HOMEPAGE = '" + cliente.CL_HOMEPAGE + "'," +
                                                             " CL_OBS = '" + cliente.CL_OBS + "'," +
                                                             " RA_COD = '" + cliente.RA_COD + "'," +
                                                             " CG_COD = '" + cliente.CG_COD + "'," +
                                                             " CC_COD = '" + cliente.CC_COD + "'," +
                                                             " CL_VLR_LIM_CRED = '" + cliente.CL_VLR_LIM_CRED + "'," +
                                                             " CL_CAE = '" + cliente.CL_CAE + "'," +
                                                             " CL_STATUS = '" + cliente.CL_STATUS + "'," +
                                                             " CL_DESC_MAX = '" + cliente.CL_DESC_MAX + "'," +
                                                             " VE_COD = '" + cliente.VE_COD + "'," +
                                                             " CL_DAT_ALTER = '" + cliente.CL_DAT_ALTER + "'," +
                                                             " TP_COD = '" + cliente.TP_COD + "'," +
                                                             " CL_ENQUADRAMENTO = '" + cliente.CL_ENQUADRAMENTO + "'," +
                                                             " SV_NUM = '" + cliente.SV_NUM + "'," +
                                                             " CL_VLR_LIM_CRED_DIARIO = '" + cliente.CL_VLR_LIM_CRED_DIARIO + "'," +
                                                             " CL_ENVIAR_CARTA_COBRANCA = '" + cliente.CL_ENVIAR_CARTA_COBRANCA + "'," +
                                                             " GC_COD = '" + cliente.GC_COD + "'," +
                                                             " FX_COD = '" + cliente.FX_COD + "'," +
                                                             " CL_PERC_RET_PIS = '" + cliente.CL_PERC_RET_PIS + "'," +
                                                             " CL_PERC_RET_CONFINS = '" + cliente.CL_PERC_RET_CONFINS + "'," +
                                                             " CL_PERC_RET_CSLL = '" + cliente.CL_PERC_RET_CSLL + "'," +
                                                             " CL_PERC_RET_IRRF = '" + cliente.CL_PERC_RET_IRRF + "'," +
                                                             " CL_PERC_RET_PREV = '" + cliente.CL_PERC_RET_PREV + "'," +
                                                             " CL_COMISSAO = '" + cliente.CL_COMISSAO + "'," +
                                                             " CL_COD_AUX = '" + cliente.CL_COD_AUX + "'," +
                                                             " CL_PAGA_DESP_BOLETA = '" + cliente.CL_PAGA_DESP_BOLETA + "'," +
                                                             " CL_CAD_SITE = '" + cliente.CL_CAD_SITE + "'," +
                                                             " CP_COD_DIARIO = '" + cliente.CP_COD_DIARIO + "'," +
                                                             " CL_PERC_DESC_MSG_BO = '" + cliente.CL_PERC_DESC_MSG_BO + "'" +
                                                             " WHERE CL_COD = '" + cliente.CL_COD + "'");
                return false;
            }
        }

        public async Task<bool> Update_Cliente_Async(T_CLIENTE cliente, string cod)
        {
            
            cliente.CL_RAZ_SOCIAL = cliente.CL_RAZ_SOCIAL.Replace("\'", "`");

            if (cliente.CL_NOM_FANTASIA != null)
                cliente.CL_NOM_FANTASIA = cliente.CL_NOM_FANTASIA.Replace("\'", "`");
            if (cliente.CL_OBS != null)
                cliente.CL_OBS = cliente.CL_OBS.Replace("\'", "`");

            await sqliteconnection.QueryAsync<T_CLIENTE>("UPDATE T_CLIENTE SET " +
                                                         " CL_COD = '" + cliente.CL_COD + "'," +
                                                         " CL_RAZ_SOCIAL = '" + cliente.CL_RAZ_SOCIAL + "'," +
                                                         " CL_NOM_FANTASIA = '" + cliente.CL_NOM_FANTASIA + "'," +
                                                         " CL_CGC = '" + cliente.CL_CGC + "'," +
                                                         " CL_INSC_EST = '" + cliente.CL_INSC_EST + "'," +
                                                         " CL_DAT_CAD = '" + cliente.CL_DAT_CAD + "'," +
                                                         " CL_CREDIBILIDADE = '" + cliente.CL_CREDIBILIDADE + "'," +
                                                         " CL_FATURA = '" + cliente.CL_FATURA + "'," +
                                                         " CL_HOMEPAGE = '" + cliente.CL_HOMEPAGE + "'," +
                                                         " CL_OBS = '" + cliente.CL_OBS + "'," +
                                                         " RA_COD = '" + cliente.RA_COD + "'," +
                                                         " CG_COD = '" + cliente.CG_COD + "'," +
                                                         " CC_COD = '" + cliente.CC_COD + "'," +
                                                         " CL_VLR_LIM_CRED = '" + cliente.CL_VLR_LIM_CRED + "'," +
                                                         " CL_CAE = '" + cliente.CL_CAE + "'," +
                                                         " CL_STATUS = '" + cliente.CL_STATUS + "'," +
                                                         " CL_DESC_MAX = '" + cliente.CL_DESC_MAX + "'," +
                                                         " VE_COD = '" + cliente.VE_COD + "'," +
                                                         " CL_DAT_ALTER = '" + cliente.CL_DAT_ALTER + "'," +
                                                         " TP_COD = '" + cliente.TP_COD + "'," +
                                                         " CL_ENQUADRAMENTO = '" + cliente.CL_ENQUADRAMENTO + "'," +
                                                         " SV_NUM = '" + cliente.SV_NUM + "'," +
                                                         " CL_VLR_LIM_CRED_DIARIO = '" + cliente.CL_VLR_LIM_CRED_DIARIO + "'," +
                                                         " CL_ENVIAR_CARTA_COBRANCA = '" + cliente.CL_ENVIAR_CARTA_COBRANCA + "'," +
                                                         " GC_COD = '" + cliente.GC_COD + "'," +
                                                         " FX_COD = '" + cliente.FX_COD + "'," +
                                                         " CL_PERC_RET_PIS = '" + cliente.CL_PERC_RET_PIS + "'," +
                                                         " CL_PERC_RET_CONFINS = '" + cliente.CL_PERC_RET_CONFINS + "'," +
                                                         " CL_PERC_RET_CSLL = '" + cliente.CL_PERC_RET_CSLL + "'," +
                                                         " CL_PERC_RET_IRRF = '" + cliente.CL_PERC_RET_IRRF + "'," +
                                                         " CL_PERC_RET_PREV = '" + cliente.CL_PERC_RET_PREV + "'," +
                                                         " CL_COMISSAO = '" + cliente.CL_COMISSAO + "'," +
                                                         " CL_COD_AUX = '" + cliente.CL_COD_AUX + "'," +
                                                         " CL_PAGA_DESP_BOLETA = '" + cliente.CL_PAGA_DESP_BOLETA + "'," +
                                                         " CL_CAD_SITE = '" + cliente.CL_CAD_SITE + "'," +
                                                         " CP_COD_DIARIO = '" + cliente.CP_COD_DIARIO + "'," +
                                                         " CL_PERC_DESC_MSG_BO = '" + cliente.CL_PERC_DESC_MSG_BO + "'" +
                                                         " WHERE CL_COD = '" + cod + "'");
            return true;
        }

        public Task<T_CLIENTE> GetCliente_EspecificoAsync(string id)
        {
            if(id == null) { id = "99999999999"; } // NUNCA ENCONTRADÁ
            try
            {
                return sqliteconnection.Table<T_CLIENTE>().Where(i => i.CL_COD == id).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<T_CLIENTE>> GetCliente_Especifico_TipoList(string id)
        {
            
            return await sqliteconnection.Table<T_CLIENTE>().Where(i => i.CL_COD == id).ToListAsync();
        }

        public async Task<bool> Insert_ClienteAsync(T_CLIENTE cliente)
        {
            try
            {
                await sqliteconnection.QueryAsync<T_CLIENTE>("INSERT INTO T_CLIENTE (CL_COD, CL_RAZ_SOCIAL, CL_NOM_FANTASIA, CL_CGC, CL_INSC_EST, " +
                                                                                    "CL_DAT_CAD, CL_CREDIBILIDADE, CL_FATURA, CL_HOMEPAGE, CL_OBS, " +
                                                                                    "RA_COD, CG_COD, CC_COD, CL_VLR_LIM_CRED, CL_CAE, CL_STATUS, CL_DESC_MAX, " +
                                                                                    "VE_COD, CL_DAT_ALTER, TP_COD, CL_ENQUADRAMENTO, SV_NUM, CL_VLR_LIM_CRED_DIARIO, " +
                                                                                    "CL_ENVIAR_CARTA_COBRANCA, GC_COD, FX_COD, CL_PERC_RET_PIS, CL_PERC_RET_CONFINS, " +
                                                                                    "CL_PERC_RET_CSLL, CL_PERC_RET_IRRF, CL_PERC_RET_PREV, CL_COMISSAO, CL_COD_AUX, " +
                                                                                    "CL_PAGA_DESP_BOLETA, CL_CAD_SITE, CP_COD_DIARIO, CL_PERC_DESC_MSG_BO) " +
                                                                                    "VALUES('" + cliente.CL_COD + "', '" + cliente.CL_RAZ_SOCIAL + "', '" + cliente.CL_NOM_FANTASIA + "', " +
                                                                                    "'" + cliente.CL_CGC + "', '" + cliente.CL_INSC_EST + "', '" + cliente.CL_DAT_CAD + "', " +
                                                                                    "'" + cliente.CL_CREDIBILIDADE + "', '" + cliente.CL_FATURA + "', '" + cliente.CL_HOMEPAGE + "', " +
                                                                                    "'" + cliente.CL_OBS + "', '" + cliente.RA_COD + "', '" + cliente.CG_COD + "', '" + cliente.CC_COD + "', " +
                                                                                    "'" + cliente.CL_VLR_LIM_CRED + "', '" + cliente.CL_CAE + "', '" + cliente.CL_STATUS + "', " +
                                                                                    "'" + cliente.CL_DESC_MAX + "', '" + cliente.VE_COD + "', '" + cliente.CL_DAT_ALTER + "', '" + cliente.TP_COD + "', " +
                                                                                    "'" + cliente.CL_ENQUADRAMENTO + "', '" + cliente.SV_NUM + "', '" + cliente.CL_VLR_LIM_CRED_DIARIO + "', " +
                                                                                    "'" + cliente.CL_ENVIAR_CARTA_COBRANCA + "', '" + cliente.GC_COD + "', '" + cliente.FX_COD + "', '" + cliente.CL_PERC_RET_PIS + "', " +
                                                                                    "'" + cliente.CL_PERC_RET_CONFINS + "', '" + cliente.CL_PERC_RET_CSLL + "', '" + cliente.CL_PERC_RET_IRRF + "', " +
                                                                                    "'" + cliente.CL_PERC_RET_PREV + "', '" + cliente.CL_COMISSAO + "', '" + cliente.CL_COD_AUX + "', '" + cliente.CL_PAGA_DESP_BOLETA + "', " +
                                                                                    "'" + cliente.CL_CAD_SITE + "', '" + cliente.CP_COD_DIARIO + "', '" + cliente.CL_PERC_DESC_MSG_BO + "')");
                return true;
            }
            catch { return false; }
        }

        public bool Delete_Cliente_No_Async(string id)
        {
            try
            {
                sqliteconnection_No_Async.Query<T_CLIENTE>("DELETE FROM T_CLIENTE WHERE CL_COD ='" + id + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //-----------------

        // TABELA CONTATO CLIENTE
        public async Task<bool> Insert_ContatoClienteAsync(T_CONTATO_CLIENTE contatoCliente)
        {
            try
            {
                await sqliteconnection.QueryAsync<T_CONTATO_CLIENTE>("INSERT INTO T_CONTATO_CLIENTE(CL_COD, CC_NUM, CC_NOME, CC_TEL, CC_EMAIL) VALUES('" + contatoCliente.CL_COD + "', '" + contatoCliente.CC_NUM + "', '" + contatoCliente.CC_NOME + "', '" + contatoCliente.CC_TEL + "', '" + contatoCliente.CC_EMAIL + "')");
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> Update_ContatoCliente_Async(T_CONTATO_CLIENTE contatoCliente, string cod)
        {
            await sqliteconnection.QueryAsync<T_CONTATO_CLIENTE>("UPDATE T_CONTATO_CLIENTE SET " +
                                                                 " CL_COD = '" + contatoCliente.CL_COD + "'," +
                                                                 " CC_NUM = '" + contatoCliente.CC_NUM + "'," +
                                                                 " CC_NOME = '" + contatoCliente.CC_NOME + "'," +
                                                                 " CC_TEL = '" + contatoCliente.CC_TEL + "'," +
                                                                 " CC_EMAIL = '" + contatoCliente.CC_EMAIL + "'" +
                                                                 " WHERE CL_COD = '" + cod + "'");
            return false;
        }

        public async Task<bool> Insert_Or_Update_ContatoCliente_Async(T_CONTATO_CLIENTE contatoCliente)
        {
            try
            {
                await sqliteconnection.QueryAsync<T_CONTATO_CLIENTE>("INSERT OR REPLACE INTO T_CONTATO_CLIENTE(CL_COD, CC_NUM, CC_NOME, CC_TEL, CC_EMAIL) VALUES('" + contatoCliente.CL_COD + "', '" + contatoCliente.CC_NUM + "', '" + contatoCliente.CC_NOME + "', '" + contatoCliente.CC_TEL + "', '" + contatoCliente.CC_EMAIL + "')");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
            
        }

        public Task<T_CONTATO_CLIENTE> GetContatoCliente_EspecificoAsync(string id)
        {
            return sqliteconnection.Table<T_CONTATO_CLIENTE>().Where(i => i.CL_COD == id).FirstOrDefaultAsync();
        }

        public bool Delete_ContatoCliente_No_Async(string Cl_Cod, string Cc_Num)
        {
            try
            {
                sqliteconnection_No_Async.Query<T_CONTATO_CLIENTE>("DELETE FROM T_CONTATO_CLIENTE WHERE CL_COD ='" + Cl_Cod + "' AND CC_NUM ='" + Cc_Num + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //-----------------

        // TABELA ENDEREÇO CLIENTE

        public Task<List<T_END_CLIENTE>> Get_EnderecoCliente_Async()
        {
            return sqliteconnection.Table<T_END_CLIENTE>().ToListAsync();
        }

        public Task<int> Insert_EnderecoCliente_Async(T_END_CLIENTE end_cliente)
        {
            return sqliteconnection.InsertAsync(end_cliente);
        }

        public async Task<bool> Insert_Or_Update_EnderecoCliente_Async(T_END_CLIENTE end_cliente)
        {
            try
            {
                await sqliteconnection.InsertAsync(end_cliente);
                return true;
            }
            catch (Exception)
            {
                await sqliteconnection.QueryAsync<T_END_CLIENTE>("UPDATE T_END_CLIENTE SET " +
                                                                " CL_COD = '" + end_cliente.CL_COD + "'," +
                                                                " EC_NUM = '" + end_cliente.EC_NUM + "'," +
                                                                " EC_END = '" + end_cliente.EC_END + "'," +
                                                                " UF_SIGLA = '" + end_cliente.UF_SIGLA + "'," +
                                                                " CI_NOME = '" + end_cliente.CI_NOME + "'," +
                                                                " BA_NOME = '" + end_cliente.BA_NOME + "'," +
                                                                " EC_CEP = '" + end_cliente.EC_CEP + "'," +
                                                                " EC_DAT_ALTER = '" + end_cliente.EC_DAT_ALTER + "'," +
                                                                " EC_LOGRADOURO = '" + end_cliente.EC_LOGRADOURO + "'," +
                                                                " EC_NUMERO = '" + end_cliente.EC_NUMERO + "'," +
                                                                " EC_COMPLEMENTO = '" + end_cliente.EC_COMPLEMENTO + "'" +
                                                                " WHERE CL_COD = '" + end_cliente.CL_COD + "'");
                return false;
            }
        }

        public Task<T_END_CLIENTE> GetEnderecoCliente_EspecificoAsync(string id)
        {
            return sqliteconnection.Table<T_END_CLIENTE>().Where(i => i.CL_COD == id).FirstOrDefaultAsync();
        }

        public async Task<bool> Insert_Or_Update_Promocao_Async(T_PROMOCAO pm)
        {
            try
            {
                //await sqliteconnection.InsertOrReplaceAsync(pm);
                await sqliteconnection.QueryAsync<T_PROMOCAO>("INSERT OR REPLACE INTO T_PROMOCAO(PM_COD, PM_DESCRICAO, PM_DAT_INICIO, PM_DAT_FIM, PM_DAT_ALTER, PM_VALIDADE_TAB, PM_VALIDADE_CP, PM_VALIDADE_CL) VALUES('" + pm.PM_COD + "', '" + pm.PM_DESCRIÇÃO + "', '" + pm.PM_DAT_INICIO + "', '" + pm.PM_DAT_FIM + "', '"  + pm.PM_DAT_ALTER + "', '" +  pm.PM_VALIDADE_TAB + "', '" + pm.PM_VALIDADE_CP + "', '" + pm.PM_VALIDADE_CL + "')");

                return true;
            }
            catch (Exception e)
            {
                return false;
            }

        }
        public async Task<bool> Insert_Or_Update_Itens_Promocao_Async(T_ITEM_PROMOCAO pm)
        {
            try
            {
                await sqliteconnection.InsertOrReplaceAsync(pm);

                //await sqliteconnection.QueryAsync<T_ITEM_PROMOCAO>("INSERT OR REPLACE INTO T_ITEM_PROMOCAO(PM_COD, PR_COD,UN_COD,IM_VLR_UNIT,IM_DAT_ALTER) VALUES('" + pm.PM_COD + "', '" + pm.PR_COD + "', '" + pm.UN_COD + "', '" + pm.IM_VLR_UNIT+ "', '" + pm.IM_DAT_ALTER + "')");

                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        //-----------------------------------------------------

        // TABELA GRUPO PRODUTO

        public Task<List<T_GRUPO>> Get_GrupoProduto_Async()
        {
            return sqliteconnection.Table<T_GRUPO>().OrderBy(g => g.GP_DESCRIÇÃO).ToListAsync();

        }

        public Task<int> Insert_GrupoProduto_Async(T_GRUPO gp)
        {
            return sqliteconnection.InsertAsync(gp);
        }

        public async Task<bool> Insert_Or_Update_GrupoProduto_Async(T_GRUPO gp)
        {
            try
            {
                //await sqliteconnection.QueryAsync<T_CONTATO_CLIENTE>("INSERT INTO T_CONTATO_CLIENTE(CL_COD, CC_NUM, CC_NOME, CC_TEL, CC_EMAIL) VALUES('" + contatoCliente.CL_COD + "', '" + contatoCliente.CC_NUM + "', '" + contatoCliente.CC_NOME + "', '" + contatoCliente.CC_TEL + "', '" + contatoCliente.CC_EMAIL + "')");
                await sqliteconnection.InsertAsync(gp);
                return true;
            }
            catch (Exception)
            {
                
                    //await sqliteconnection.UpdateAsync(prmt);
                    await sqliteconnection.QueryAsync<T_GRUPO>("UPDATE T_GRUPO SET " +
                                                                    " GP_COD = '" + gp.GP_COD + "'," +
                                                                    " GP_DESCRIÇÃO = '" + gp.GP_DESCRIÇÃO + "'," +
                                                                    " GP_COMISSÃO = '" + gp.GP_COMISSÃO + "'," +
                                                                    " GP_CLAS_IMP = '" + gp.GP_CLAS_IMP + "'," +
                                                                    " GP_DAT_ALTER = '" + gp.GP_DAT_ALTER + "'" +
                                                                    " WHERE GP_COD = '" + gp.GP_COD + "'");
                    return false;
                
            }
        }

        public Task<T_GRUPO> GetGrupoProduto_EspecificoAsync(string id)
        {
            try
            {
                return sqliteconnection.Table<T_GRUPO>().Where(i => i.GP_COD == id).FirstOrDefaultAsync();
            }catch (Exception) { return null; }
        
            }
        //-----------------

        // SISTEMA DE LOGIN FIXO---------------------------------------------------------------------------
        // INSERT
        public Task<int> Insert_LoginFIXO_Async(LOGADO usuario)
        {
            return sqliteconnection.InsertAsync(usuario);
        }
        // UPDATE
        public Task<int> Update_LoginFIXO_Async(LOGADO usuario)
        {
            return sqliteconnection.UpdateAsync(usuario);
        }
        // SELECT
        public Task<LOGADO> GetLoginFIXO_ID_Async(int id)
        {
            return sqliteconnection.Table<LOGADO>().Where(i => i.id == id).FirstOrDefaultAsync();
        }
        // DELETE LOGIN
        public int Delete_Logado()
        {
            int linhas = sqliteconnection_No_Async.DeleteAll<LOGADO>();
            Console.WriteLine("LOGADO apagados: " + linhas);
            return linhas;
        }

        public int Delete_Vendedor()
        {
            int linhas = sqliteconnection_No_Async.DeleteAll<T_VENDEDOR>();
            Console.WriteLine("T_VENDEDOR apagados: " + linhas);
            return linhas;
        }

        // SELECT ESPECÍFICO
        public bool GetLogin_Automatico()
        {
            bool existe = false;

            var select = sqliteconnection_No_Async.Query<LOGADO>("SELECT * FROM LOGADO WHERE status_Login = 'A'");

            foreach (var info in select)
            {
                existe = true;
                break;
            }

            return existe;
        }

        public string[] GetLogin_Retorna_ID_Nome()
        {
            string[] info = new string[2]; 
            var select = sqliteconnection_No_Async.Query<LOGADO>("SELECT * FROM LOGADO WHERE status_Login = 'A' AND id = 1");

            try
            {
                info[0] = select[0].cod_Ve_FIXO;
                info[1] = select[0].nome_Vendedor_FIXO;
            }
            catch (Exception)
            {
                info[0] = "Favor fazer login!!";
                info[1] = "--";
            }

            return info;
        }

        public async Task<string> GetLogin_Retorna_ID()
        {
            var select = sqliteconnection.QueryAsync<LOGADO>("SELECT * FROM LOGADO WHERE status_Login = 'A' AND id = 1");
            return select.Result[0].cod_Ve_FIXO;
        }

        public string GetLogin_Retorna_ID_NoAsync()
        {
            try
            {
                var select = sqliteconnection_No_Async.Query<LOGADO>("SELECT * FROM LOGADO WHERE status_Login = 'A' AND id = 1");
                return select[0].cod_Ve_FIXO;
            }
            catch (Exception) { return null; }
        }

        //-----------------

        // TABELA USUARIO ---------------------------------------------------------------------------------
        public Task<List<T_USUARIO>> GetUsuariosAsync()
        {
            return sqliteconnection.Table<T_USUARIO>().ToListAsync();
        }

        public List<T_VENDEDOR> GetVendedorNoAsync()
        {
            return sqliteconnection_No_Async.Table<T_VENDEDOR>().ToList();
        }

        public Task<List<T_USUARIO>> GetUsuarioAsync()
        {
            try
            {
                return sqliteconnection.QueryAsync<T_USUARIO>("SELECT * FROM [T_USUARIO] WHERE [us_cod] = 0");
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string[] GetUsuario(string nome)
        {
            string cod = "";
            string[] informacao = new string[2];

            var test = sqliteconnection_No_Async.Query<T_USUARIO>("SELECT * FROM T_USUARIO WHERE us_nome = '" + nome + "'");

            foreach (var info in test)
            {
                informacao[0] = info.US_NOME;
                cod = info.US_COD;
            }

            if (cod != null)
            {
                test = sqliteconnection_No_Async.Query<T_USUARIO>("SELECT * FROM T_USUARIO WHERE us_cod = '" + cod + "'");
                //db.Close();
            }

            foreach (var info in test)
            {
                informacao[1] = info.US_SENHA;
            }

            return informacao;
        }


        public Task<T_USUARIO> GetUsuario_NomeAsync(string nome)
        {
            try
            {
                return sqliteconnection.Table<T_USUARIO>().Where(info => info.US_NOME.Equals(nome)).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return null;
            }

        }

        public Task<T_USUARIO> GetUsuario_IdAsync(string id)
        {
            try
            {
                return sqliteconnection.Table<T_USUARIO>().Where(i => i.US_COD == id).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return null;
            }

        }

        public bool Insert_UsuarioAsync(T_USUARIO usuario)
        {
            try
            {
                sqliteconnection_No_Async.Insert(usuario);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Task<int> Update_UsuarioAsync(T_USUARIO usuario)
        {
            return sqliteconnection.UpdateAsync(usuario);
        }

        public Task<int> Delete_UsuarioAsync(T_USUARIO usuario)
        {
            return sqliteconnection.DeleteAsync(usuario);
        }


        // TABELA VENDEDOR --------------------------------------------------------------------------------
        public Task<List<T_VENDEDOR>> GetVendedorAsync()
        {
            return sqliteconnection.Table<T_VENDEDOR>().ToListAsync();
        }

        public string[] GetVendedor(string cod)
        {
            string[] info_VE = new string[2];

            var vendedor = sqliteconnection_No_Async.Query<T_VENDEDOR>("SELECT * FROM T_VENDEDOR WHERE ve_cod = '" + cod + "'");

            foreach (var info in vendedor)
            {
                info_VE[0] = info.VE_COD;
                info_VE[1] = info.VE_NOME;                
            }

            return info_VE;
        }

        public Task<T_VENDEDOR> GetVendedor_EspecificoAsync(string id)
        {
            return sqliteconnection.Table<T_VENDEDOR>().Where(i => i.VE_COD == id).FirstOrDefaultAsync();
        }

        public Task<int> Insert_Vendedor_Async(T_VENDEDOR vendedor)
        {
            return sqliteconnection.InsertAsync(vendedor);
        }

        public Task<int> Update_Vendedor_Async(T_VENDEDOR vendedor)
        {
            return sqliteconnection.UpdateAsync(vendedor);
        }

        public Task<int> Delete_VendedorAsync(T_VENDEDOR vendedor)
        {
            return sqliteconnection.DeleteAsync(vendedor);
        }

        // TABELA VENDEDOR PS -----------------------------------------------------------------------------
        public Task<List<T_VENDEDOR_PS>> Get_VendedorPS_Async()
        {
            return sqliteconnection.Table<T_VENDEDOR_PS>().ToListAsync();
        }

        public Task<T_VENDEDOR_PS> Get_VendedorPS_Especifico_Async(string ve_cod, string vp_cod)
        {
            return sqliteconnection.FindWithQueryAsync<T_VENDEDOR_PS>("SELECT * FROM T_VENDEDOR_PS WHERE VE_COD = '" + ve_cod + "' AND VP_COD = '" + vp_cod + "'");
        }
        // ------------------------------------------------------------------------------------------------

        // TABELA CONDIÇÃO DE PAGAMENTO
        public Task<List<T_CONDICAO_PAGAMENTO>> GetCondPagamentoAsync()
        {
            return sqliteconnection.Table<T_CONDICAO_PAGAMENTO>().ToListAsync();
        }

        public List<T_CONDICAO_PAGAMENTO> GetCondPagamento_NoAsync()
        {
            return sqliteconnection_No_Async.Table<T_CONDICAO_PAGAMENTO>().ToList();
        }

        public Task<T_CONDICAO_PAGAMENTO> Get_CondicaoPagamento_EspecificaAsync(string id)
        {
            if (id == null) { id = "0"; }
            try
            {
                return sqliteconnection.Table<T_CONDICAO_PAGAMENTO>().Where(i => i.CP_COD == id).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return null;
            }
        }
        public T_CONDICAO_PAGAMENTO Get_CondicaoPagamento_EspecificaNoAsync(string id)
        {
            if (id == null) { id = "0"; }
            try
            {
                return sqliteconnection_No_Async.Table<T_CONDICAO_PAGAMENTO>().Where(i => i.CP_COD == id).FirstOrDefault();
            }
            catch (Exception)
            {
                return null;
            }
        }
        public T_FORMA_PAGAMENTO Get_FormaPagamento_EspecificaNoAsync(string id)
        {
            if (id == null) { id = "0"; }
            try
            {
                return sqliteconnection_No_Async.Table<T_FORMA_PAGAMENTO>().Where(i => i.FP_COD == id).FirstOrDefault();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> Insert_Or_Update_CondPagamento_Async(T_CONDICAO_PAGAMENTO cp)
        {
            try
            {
                await sqliteconnection.InsertOrReplaceAsync(cp);

                return true;
            }
            catch (Exception)
            {
                //await sqliteconnection.UpdateAsync(prmt);
                await sqliteconnection.QueryAsync<T_VENDEDOR_PS>("UPDATE T_CONDICAO_PAGAMENTO " +
                                                                "SET CP_COD = '" + cp.CP_COD + "'," +
                                                                "CP_DESCRICAO = '" + cp.CP_DESCRICAO + "'," +
                                                                "CP_PAGA_ADICIONAL1 = '" + cp.CP_PAGA_ADICIONAL1 + "'," +
                                                                "CP_VENDIDO = '" + cp.CP_VENDIDO + "'" +
                                                                "CP_PERC_APRAZO = '" + cp.CP_PERC_APRAZO + "'" +
                                                                "CP_PERC_AF = '" + cp.CP_PERC_AF + "'," +
                                                                "CP_DESC_MAX = '" + cp.CP_DESC_MAX + "'," +
                                                                "CP_VLR_MINIMO = '" + cp.CP_VLR_MINIMO + "'" +
                                                                "CP_CLAS = '" + cp.CP_CLAS + "'," +
                                                                "CP_VENDIDO_OFFLINE = '" + cp.CP_VENDIDO_OFFLINE + "'," +
                                                                "CP_VENDIDO_PDV = '" + cp.CP_VENDIDO_PDV + "'," +
                                                                "CP_DAT_ALTER = '" + cp.CP_DAT_ALTER + "'" +
                                                                " WHERE CP_COD = '" + cp.CP_COD + "'");
                return false;
            }
        }

        public bool Insert_Or_Update_CondPagamento_NO_Async(T_CONDICAO_PAGAMENTO cp)
        {
            try
            {
                sqliteconnection_No_Async.InsertOrReplace(cp);

                return true;
            }
            catch (Exception)
            {
                //await sqliteconnection.UpdateAsync(prmt);
                sqliteconnection_No_Async.Query<T_VENDEDOR_PS>("UPDATE T_CONDICAO_PAGAMENTO " +
                                                                "SET CP_COD = '" + cp.CP_COD + "'," +
                                                                "CP_DESCRICAO = '" + cp.CP_DESCRICAO + "'," +
                                                                "CP_PAGA_ADICIONAL1 = '" + cp.CP_PAGA_ADICIONAL1 + "'," +
                                                                "CP_VENDIDO = '" + cp.CP_VENDIDO + "'" +
                                                                "CP_PERC_APRAZO = '" + cp.CP_PERC_APRAZO + "'" +
                                                                "CP_PERC_AF = '" + cp.CP_PERC_AF + "'," +
                                                                "CP_DESC_MAX = '" + cp.CP_DESC_MAX + "'," +
                                                                "CP_VLR_MINIMO = '" + cp.CP_VLR_MINIMO + "'" +
                                                                "CP_CLAS = '" + cp.CP_CLAS + "'," +
                                                                "CP_VENDIDO_OFFLINE = '" + cp.CP_VENDIDO_OFFLINE + "'," +
                                                                "CP_VENDIDO_PDV = '" + cp.CP_VENDIDO_PDV + "'," +
                                                                "CP_DAT_ALTER = '" + cp.CP_DAT_ALTER + "'" +
                                                                " WHERE CP_COD = '" + cp.CP_COD + "'");
                return false;
            }
        }

        // TABELA TIPO DE VENDA
        public Task<List<T_TIPO_VENDA>> GetTipoVendaAsync()
        {
            return sqliteconnection.Table<T_TIPO_VENDA>().ToListAsync();
        }

        //// TABELA FORMA DE PAGAMENTO
        public Task<List<T_FORMA_PAGAMENTO>> GetFormasPagamentoAsync()
        {
            return sqliteconnection.Table<T_FORMA_PAGAMENTO>().ToListAsync();
        }

        public List<T_FORMA_PAGAMENTO> GetFormasPagamento_No_Async()
        {
            return sqliteconnection_No_Async.Table<T_FORMA_PAGAMENTO>().ToList();
        }

        public async Task<bool> Insert_Or_Update_FormaPagamento_Async(T_FORMA_PAGAMENTO fp)
        {
            try
            {
                await sqliteconnection.InsertOrReplaceAsync(fp);

                return true;
            }
            catch (Exception)
            {
                //await sqliteconnection.UpdateAsync(prmt);
                await sqliteconnection.QueryAsync<T_FORMA_PAGAMENTO>("UPDATE T_FORMA_PAGAMENTO " +
                                                                "SET FP_COD = '" + fp.FP_COD + "'," +
                                                                "FP_DESCRICAO = '" + fp.FP_DESCRICAO + "'," +
                                                                "FP_VENDIDO = '" + fp.FP_VENDIDO + "'," +
                                                                "FP_GARANTIDO = '" + fp.FP_GARANTIDO + "'," +
                                                                "FP_DAT_ALTER = '" + fp.FP_DAT_ALTER + "'" +
                                                                " WHERE FP_COD = '" + fp.FP_COD + "'");
                return false;
            }
        }

        public bool Delete_FormaPagamento_No_Async(string id)
        {
            try
            {
                sqliteconnection_No_Async.Query<T_FORMA_PAGAMENTO>("DELETE FROM T_FORMA_PAGAMENTO WHERE FP_COD ='" + id + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //// TABELA CONDIÇÃO DE PAGAMENTO
        public bool Delete_CondicaoPagamento_Async(string id)
        {
            try
            {
                sqliteconnection.QueryAsync<T_CONDICAO_PAGAMENTO>("DELETE FROM T_CONDICAO_PAGAMENTO WHERE CP_COD ='" + id + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //// TABELA ITEM PEDIDO DE VENDA VENDEDOR

        public Task<List<T_ITEM_PEDIDO_VENDA_VENDEDOR>> Get_Itens_PVV_Async()
        {
            return sqliteconnection.Table<T_ITEM_PEDIDO_VENDA_VENDEDOR>().ToListAsync();
        }

        public Task<List<T_ITEM_PEDIDO_VENDA_VENDEDOR>> Get_IPVV_Atual_Async(string cod)
        {
            try
            {
                return sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("SELECT * FROM T_ITEM_PEDIDO_VENDA_VENDEDOR WHERE PV_COD = '" + cod + "'");
                //return await sqliteconnection.Table<T_ITEM_PEDIDO_VENDA_VENDEDOR>().Where(i => i.PV_COD == cod).ToListAsync();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public Task<List<T_ITEM_PEDIDO_VENDA_VENDEDOR>> Get_Ultimo_IPVV_Async(string cod)
        {
            try
            {
                return sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("SELECT * FROM [T_ITEM_PEDIDO_VENDA_VENDEDOR] WHERE [PV_COD] = '" + cod + "' ORDER BY rowid DESC LIMIT 1");
            }
            catch (Exception)
            {
                return null;
            }
        }

        // PEGA VALOR TOTAL DE CADA VENDA
        public async Task<Decimal> Get_PrecoTotal_IPVV(string codPedido)
        {
            Decimal vlrVenda = 0;
            var tipvv = await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("SELECT IP_QTD_PEDIDA, IP_VLR_UNIT, IP_PERC_DESC FROM T_ITEM_PEDIDO_VENDA_VENDEDOR WHERE PV_COD = '" + codPedido + "'");

            //var pr = await sqliteconnection.Table<T_PRODUTO>().ToListAsync();

            Decimal vlr = 0;

            foreach (var info in tipvv)
            {
                if (info.IP_PERC_DESC != null) // DESCONTO
                {
                    info.IP_VLR_UNIT = info.IP_VLR_UNIT - ((info.IP_VLR_UNIT * info.IP_PERC_DESC) / 100);
                }
                vlr += info.IP_QTD_PEDIDA * (decimal)info.IP_VLR_UNIT;
            }

            vlrVenda = vlr;

            return vlrVenda;
        }

        // PEGA VALOR TOTAL DE CADA VENDA
        public async Task<int> Checar_IPVV(string codPedido)
        {
            var tipvv = await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("SELECT * FROM T_ITEM_PEDIDO_VENDA_VENDEDOR WHERE PV_COD = '" + codPedido + "'");

            if (tipvv.Count == 0)
                return 0;
            else
                return 1;
        }

        public bool Insert_IPVV(T_ITEM_PEDIDO_VENDA_VENDEDOR item_pedido_venda_vendedor)
        {
            try
            {
                sqliteconnection_instancia_2.InsertAsync(item_pedido_venda_vendedor).Wait();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> Insert_IPVV_COPY(T_ITEM_PEDIDO_VENDA_VENDEDOR_copy item_pedido_venda_vendedor)
        {
            try
            {
                

                await sqliteconnection_instancia_2.InsertAsync(item_pedido_venda_vendedor);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> Insert_IPVV_Async(T_ITEM_PEDIDO_VENDA_VENDEDOR item_pedido_venda_vendedor)
        {
            

            await sqliteconnection_instancia_2.InsertAsync(item_pedido_venda_vendedor);
            
            
            return true;
        }

        public async Task<bool> Update_IPVV_Async(T_ITEM_PEDIDO_VENDA_VENDEDOR item_pedido_venda_vendedor)
        {
            await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("UPDATE T_ITEM_PEDIDO_VENDA_VENDEDOR" +
                                               " SET IP_QTD_PEDIDA = '" + item_pedido_venda_vendedor.IP_QTD_PEDIDA + "', IP_QTD_ATENDIDA = '" + item_pedido_venda_vendedor.IP_QTD_ATENDIDA + "', IP_VLR_UNIT = '" + item_pedido_venda_vendedor.IP_VLR_UNIT + "', IP_PERC_DESC = '" + item_pedido_venda_vendedor.IP_PERC_DESC + "'" +
                                               " WHERE VE_COD = '" + item_pedido_venda_vendedor.VE_COD + "' AND PV_COD = '" + item_pedido_venda_vendedor.PV_COD + "' AND PR_COD = '" + 
                                               item_pedido_venda_vendedor.PR_COD + "' AND UN_COD = '" + item_pedido_venda_vendedor.UN_COD + "'");
            return true;
        }

        public async Task<bool> Update_IPVV_IPItem_Async(T_ITEM_PEDIDO_VENDA_VENDEDOR item_pedido_venda_vendedor)
        {
            try
            {
                await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("UPDATE T_ITEM_PEDIDO_VENDA_VENDEDOR" +
                                               " SET IP_ITEM = '" + item_pedido_venda_vendedor.IP_ITEM + "'" +
                                               " WHERE PR_COD = '" + item_pedido_venda_vendedor.PR_COD + "' AND PV_COD = '" + item_pedido_venda_vendedor.PV_COD + "'");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> Update_IPVV_Preco_Async(T_ITEM_PEDIDO_VENDA_VENDEDOR item_pedido_venda_vendedor)
        {
            try
            {
                await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("UPDATE T_ITEM_PEDIDO_VENDA_VENDEDOR" +
                                               " SET IP_VLR_UNIT = '" + item_pedido_venda_vendedor.IP_VLR_UNIT + "'" +
                                               " WHERE PR_COD = '" + item_pedido_venda_vendedor.PR_COD + "' AND PV_COD = '" + item_pedido_venda_vendedor.PV_COD + "'");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete_ItemVenda(T_ITEM_PEDIDO_VENDA_VENDEDOR item_pedido_venda_vendedor)
        {
            sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("DELETE FROM T_ITEM_PEDIDO_VENDA_VENDEDOR" +
                                               " WHERE VE_COD = '" + item_pedido_venda_vendedor.VE_COD + "' AND PV_COD = '" + item_pedido_venda_vendedor.PV_COD + "' AND PR_COD = '" + item_pedido_venda_vendedor.PR_COD + "' AND IP_ITEM = '" + item_pedido_venda_vendedor.IP_ITEM + "'");
            return true;
        }

        public async Task<bool> Delete_ItemVenda_Async(T_ITEM_PEDIDO_VENDA_VENDEDOR item_pedido_venda_vendedor)
        {
            await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("DELETE FROM T_ITEM_PEDIDO_VENDA_VENDEDOR" +
                                               " WHERE VE_COD = '" + item_pedido_venda_vendedor.VE_COD + "' AND PV_COD = '" + item_pedido_venda_vendedor.PV_COD + "' AND PR_COD = '" + item_pedido_venda_vendedor.PR_COD + "' AND IP_ITEM = '" + item_pedido_venda_vendedor.IP_ITEM + "'");
            return true;
        }

        // ========================================================================================================
        // TABELA PEDIDO DE VENDA VENDEDOR
        public Task<List<T_PEDIDO_VENDA_VENDEDOR>> GetPVVAsync()
        {
            return sqliteconnection.Table<T_PEDIDO_VENDA_VENDEDOR>().ToListAsync();
        }

        public List<T_PEDIDO_VENDA_VENDEDOR> GetPVV_NoAsync()
        {
            return sqliteconnection_No_Async.Table<T_PEDIDO_VENDA_VENDEDOR>().ToList();
        }

        public Task<List<T_PEDIDO_VENDA_VENDEDOR>> GetPVVNotDoneAsync()
        {
            return sqliteconnection.QueryAsync<T_PEDIDO_VENDA_VENDEDOR>("SELECT * FROM [T_PEDIDO_VENDA_VENDEDOR] WHERE [Done] = 0");
        }

        public Task<List<T_PEDIDO_VENDA_VENDEDOR>> GetPVV_UltimoRegistro_Async()
        {
            return sqliteconnection.QueryAsync<T_PEDIDO_VENDA_VENDEDOR>("SELECT * FROM T_PEDIDO_VENDA_VENDEDOR ORDER BY rowid DESC LIMIT 1");
        }

        public List<T_PEDIDO_VENDA_VENDEDOR> GetPVV_UltimoRegistro_No_Async()
        {
            return sqliteconnection_No_Async.Query<T_PEDIDO_VENDA_VENDEDOR>("SELECT * FROM T_PEDIDO_VENDA_VENDEDOR ORDER BY rowid DESC LIMIT 1");
        }

        public Task<T_PEDIDO_VENDA_VENDEDOR> GetPVV_EspecificoAsync(string id)
        {
            return sqliteconnection.Table<T_PEDIDO_VENDA_VENDEDOR>().Where(i => i.PV_COD == id).FirstOrDefaultAsync();
        }

        public Task<T_PEDIDO_VENDA_VENDEDOR> GetPVV_Especifico_FiltroVendedor_Async(string id, string veCod)
        {
            return sqliteconnection.Table<T_PEDIDO_VENDA_VENDEDOR>().Where(i => i.PV_COD == id && i.VE_COD == veCod).FirstOrDefaultAsync();
        }

        public T_PEDIDO_VENDA_VENDEDOR GetPVV_Especifico_NoAsync(string id)
        {
            return sqliteconnection_No_Async.Table<T_PEDIDO_VENDA_VENDEDOR>().Where(i => i.PV_COD == id).FirstOrDefault();
        }

        public Task<int> Insert_PVV_Async(T_PEDIDO_VENDA_VENDEDOR pedido_venda_vendedor)
        {
            return sqliteconnection.InsertAsync(pedido_venda_vendedor);
        }

        public async Task<bool> Update_PVV_Async(T_PEDIDO_VENDA_VENDEDOR ipvv)
        {
            await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("UPDATE T_PEDIDO_VENDA_VENDEDOR " +
                                                "SET PV_COD_SERVIDOR = '" + ipvv.PV_COD_SERVIDOR + "'," +
                                                "PV_STATUS = '" + ipvv.PV_STATUS + "'," +
                                                "CL_COD = '" + ipvv.CL_COD + "'" +
                                                " WHERE VE_COD = '" + ipvv.VE_COD + "' AND TV_COD = '" + ipvv.TV_COD + "' AND PV_COD = '" + ipvv.PV_COD + "'");
            return true;
        }

        public async Task<bool> Delete_PVVAsync(T_PEDIDO_VENDA_VENDEDOR pedido_venda_vendedor)
        {
            //return sqliteconnection.DeleteAsync(pedido_venda_vendedor);
            await sqliteconnection.QueryAsync<T_PEDIDO_VENDA_VENDEDOR>("DELETE FROM T_PEDIDO_VENDA_VENDEDOR" +
                                               " WHERE VE_COD = '" + pedido_venda_vendedor.VE_COD + "' AND TV_COD = '" + pedido_venda_vendedor.TV_COD + "' AND PV_COD = '" + pedido_venda_vendedor.PV_COD + "'");
            return true;
        }

        // ========================================================================================================
        // TABELA PEDIDO DE VENDA VENDEDOR
        public Task<List<T_PEDIDO_VENDA>> GetPVAsync()
        {
            return sqliteconnection.Table<T_PEDIDO_VENDA>().ToListAsync();
        }

        public Task<T_PEDIDO_VENDA> GetPV_EspecificoAsync(string id)
        {
            return sqliteconnection.Table<T_PEDIDO_VENDA>().Where(i => i.PV_COD == id).FirstOrDefaultAsync();
        }

        // NÃO ACEITA VARIÁVEL DO TIPO DATA
        public async Task<int> Insert_PV_Async2(T_PEDIDO_VENDA pedido_venda)
        {
            return await sqliteconnection.InsertAsync(pedido_venda);
        }

        // ACEITA VARIÁVEL DO TIPO DATA (SOMENTE STRING PERMITIDO)
        public async Task<bool> Insert_PV_Async(T_PEDIDO_VENDA pedido_venda)
        {
            await sqliteconnection.QueryAsync<T_PEDIDO_VENDA>("INSERT INTO T_PEDIDO_VENDA(TV_COD, PV_COD, PV_DATA, CL_COD, VE_COD, CP_COD, PV_PERC_DESC, PV_VLR_DESC, FP_COD, CC_NUM, PV_OBS, PV_STATUS, VE_COD_CONF, PV_QTD_VOLUME, PV_DESC_VOLUME, PV_NOM_CLIENTE, PV_FRETE_POR_CONTA, PV_VLR_FRETE, VE_COD_AUX, PV_DAT_ENVIO, NA_COD, IT_COD, PV_COD_RASTREIO)" +
                                                              " VALUES('" + pedido_venda.TV_COD + "', '" + pedido_venda.PV_COD + "', '" + pedido_venda.PV_DATA + "', '" + pedido_venda.CL_COD + "', '" + pedido_venda.VE_COD + "', '" + pedido_venda.CP_COD + "', '" + pedido_venda.PV_PERC_DESC + "', '" + pedido_venda.PV_VLR_DESC + "', '" + pedido_venda.FP_COD + "', '" + pedido_venda.CC_NUM + "','" + pedido_venda.PV_OBS + "','" + pedido_venda.PV_STATUS + "', '" + pedido_venda.VE_COD_CONF + "', '" + pedido_venda.PV_QTD_VOLUME + "','" + pedido_venda.PV_DESC_VOLUME + "','" + pedido_venda.PV_NOM_CLIENTE + "', '" + pedido_venda.PV_FRETE_POR_CONTA + "', '" + pedido_venda.PV_VLR_FRETE + "','" + pedido_venda.VE_COD_AUX + "','" + pedido_venda.PV_DAT_ENVIO + "','" + pedido_venda.NA_COD + "','" + pedido_venda.IT_COD + "','" + pedido_venda.PV_COD_RASTREIO + "'");
            return true;
        }

        public async Task<bool> Update_PV_Async_Reenvio(T_PEDIDO_VENDA ipv, string PV_COD_Original)
        {
            await sqliteconnection.QueryAsync<T_PEDIDO_VENDA>("UPDATE T_PEDIDO_VENDA " +
                                                "SET PV_COD = '" + ipv.PV_COD + "'" +
                                                " WHERE TV_COD = '" + ipv.TV_COD + "' AND PV_COD = '" + PV_COD_Original + "'");
            return true;
        }

        public async Task<bool> Update_PV_Async(T_PEDIDO_VENDA ipv)
        {
            await sqliteconnection.QueryAsync<T_PEDIDO_VENDA>("UPDATE T_PEDIDO_VENDA " +
                                                "SET CL_COD = '" + ipv.CL_COD + "'," +
                                                "PV_DATA = '" + ipv.PV_DATA + "'," +
                                                "PV_DAT_ENVIO = '" + ipv.PV_DAT_ENVIO + "'" +
                                                " WHERE TV_COD = '" + ipv.TV_COD + "' AND PV_COD = '" + ipv.PV_COD + "'");
            return true;
        }

        // ========================================================================================================
        // TABELA PRODUTOS
        public async Task<List<T_PRODUTO>> GetProdutosAsync()
        {
            List<T_PRODUTO> produtosOrdenados = await sqliteconnection.Table<T_PRODUTO>().OrderBy(Lista_PV => Lista_PV.PR_DESCRICAO).ToListAsync();
            return produtosOrdenados;
        }

        public List<T_PRODUTO> GetProdutos_NoAsync()
        {
            return sqliteconnection_No_Async.Table<T_PRODUTO>().ToList();
        }

        public async Task<List<T_PRODUTO>> GetProdutos_QueryAsync()
        {
            return await sqliteconnection.QueryAsync<T_PRODUTO>("SELECT * FROM [T_PRODUTO]");
        }

        public async Task<List<T_PRODUTO>> GetProdutoNotDoneAsync() // LIXO
        {
            return await sqliteconnection.QueryAsync<T_PRODUTO>("SELECT * FROM [T_PRODUTO] WHERE [Done] = 0");
        }

        public async Task<List<T_PRODUTO>> Get_Produto_Ultima_Data_Async()
        {
            try
            {
                return await sqliteconnection.QueryAsync<T_PRODUTO>("SELECT * FROM T_PRODUTO ORDER BY PR_DAT_ALTER DESC LIMIT 1");
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<T_PRODUTO> GetProduto_EspecificoAsync(string id)
        {
            try
            {
                return await sqliteconnection.Table<T_PRODUTO>().Where(i => i.PR_COD == id).FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                return new T_PRODUTO();
            }
        }
        public async Task<T_PRODUTO> GetProduto_EspecificoAsync2(string id, string un)
        {
            try
            {       T_PRODUTO pr = await sqliteconnection.Table<T_PRODUTO>().Where(i => i.PR_COD == id && i.UN_COD == un).FirstOrDefaultAsync();
                return pr;
            }
            catch (Exception)
            {
                return new T_PRODUTO();
            }
        }
        public async Task<List<T_PRODUTO>> Get_Pordutos_Promocoes()
        {
            return await sqliteconnection.QueryAsync<T_PRODUTO>("SELECT * FROM T_PRODUTO WHERE " +
                                                                                "PM_DAT_INICIO IS NOT NULL AND " +
                                                                                "PM_DAT_FIM IS NOT NULL AND " +
                                                                                "IM_VLR_UNIT IS NOT NULL");
        }

        public List<T_PRODUTO> Get_Pordutos_Promocoes_NoAsync()
        {
            return sqliteconnection_No_Async.Query<T_PRODUTO>("SELECT * FROM T_PRODUTO WHERE " +
                                                                                "PM_DAT_FIM IS NOT NULL");
        }

        //public async Task<List<T_PRODUTO>> GetProduto_Especifico_FormaListaAsync(string id)
        //{
        //    return await sqliteconnection.Table<T_PRODUTO>().Where(i => i.PR_COD == id).ToListAsync();
        //}

        public async Task<bool> Insert_Or_Update_ProdutoAsync(T_PRODUTO produto)
        {
            try
            {
                await sqliteconnection.InsertOrReplaceAsync(produto);
                // OBS: COM O QUERYASYNC A INFORMAÇÃO DECIMAL É GRAVADA COM VIRGULA E NÃO COM PONTO (CUIDADO)
                //await sqliteconnection.QueryAsync<T_PRODUTO>("INSERT INTO T_PRODUTO(PR_COD, UN_COD, PR_DESCRICAO, PR_DAT_ALTER, VD_VLR_UNIT, VD_QTD_EST) VALUES('" + produto.PR_COD + "', '" + produto.UN_COD + "', '" + produto.PR_DESCRICAO + "', '" + produto.PR_DAT_ALTER + "', '" + produto.VD_VLR_UNIT + "', '" + produto.VD_QTD_EST + "')");

                return true;
            }
            catch (Exception)
            {
                await sqliteconnection.UpdateAsync(produto);
                
                return false;
            }
        }

        public async Task<bool> Update_ProdutoAsync(T_PRODUTO produto)
        {
            try
            {
                await sqliteconnection.UpdateAsync(produto);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Eliminar_Promocoes(T_PRODUTO produto)
        {
            //try
            //{
            //    sqliteconnection_No_Async.Update(produto);
            //}
            //catch (Exception) { }
        }

        public async Task<bool> Update_Estoque(T_PRODUTO produto)
        {
            try
            {
                await sqliteconnection.QueryAsync<T_PRODUTO>("UPDATE T_PRODUTO " +
                                                            "SET VD_QTD_EST = '" + produto.VD_QTD_EST + "'," +
                                                            "DATA_ESTOQUE = '" + produto.DATA_ESTOQUE + "'" +
                                                            " WHERE PR_COD = '" + produto.PR_COD + "'");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

       
        public Task<int> Delete_ProdutoAsync(T_PRODUTO produto)
        {
            return sqliteconnection.DeleteAsync(produto);
        }

        // SELECTS
        public Task<List<T_PEDIDO_VENDA_VENDEDOR>> GetLista_PVV()
        {
            return sqliteconnection.Table<T_PEDIDO_VENDA_VENDEDOR>().ToListAsync();
        }

        public Task<List<T_PEDIDO_VENDA_VENDEDOR>> Get_Lista_PVV_Async()
        {
            return sqliteconnection.QueryAsync<T_PEDIDO_VENDA_VENDEDOR>("SELECT pv.[TV_DESCRICAO] FROM [T_TIPO_VENDA] pv, [T_PEDIDO_VENDA_VENDEDOR] pvv WHERE pvv.[TV_COD] = pv.[TV_COD]");
        }

        public bool Insert_Or_Update_PVV(T_PEDIDO_VENDA_VENDEDOR pvv)
        {
            try
            {
                sqliteconnection_No_Async.Insert(pvv);
                return true;
            }
            catch (Exception)
            {
                sqliteconnection_No_Async.Query<T_PEDIDO_VENDA_VENDEDOR>("UPDATE T_PEDIDO_VENDA_VENDEDOR " +
                                                                    "SET CP_COD = '" + pvv.CP_COD + "'," +
                                                                    "FP_COD = '" + pvv.FP_COD + "'" +
                                                                    " WHERE VE_COD = '" + pvv.VE_COD + "' AND TV_COD = '" + pvv.TV_COD + "' AND PV_COD = '" + pvv.PV_COD + "'");
                return false;
            }
        }

        public bool Update_PVV(T_PEDIDO_VENDA_VENDEDOR pvv)
        {
            try
            {
                sqliteconnection_No_Async.Query<T_PEDIDO_VENDA_VENDEDOR>("UPDATE T_PEDIDO_VENDA_VENDEDOR " +
                                                                          "SET PV_DATA = '" + pvv.PV_DATA + "'," +
                                                                          "CL_COD = '" + pvv.CL_COD + "'," +
                                                                          "CP_COD = '" + pvv.CP_COD + "'," +
                                                                          "FP_COD = '" + pvv.FP_COD + "'," +
                                                                          "PV_OBS = '" + pvv.PV_OBS + "'," +
                                                                          "PV_PROCESSO = '" + pvv.PV_PROCESSO + "'" +
                                                                          " WHERE PV_COD = '" + pvv.PV_COD + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Insert_PVV(T_PEDIDO_VENDA_VENDEDOR pvv)
        {
            try
            {
                string query = "INSERT INTO T_PEDIDO_VENDA_VENDEDOR(VE_COD, " +
                                                                                "TV_COD, " +
                                                                                "PV_COD, " +
                                                                                "PV_DATA, " +
                                                                                "CL_COD, " +
                                                                                "CP_COD, " +
                                                                                "PV_PERC_DESC, " +
                                                                                "PV_VLR_DESC, " +
                                                                                "FP_COD, " +
                                                                                "CC_NUM, " +
                                                                                "PV_OBS, " +
                                                                                "PV_STATUS, " +
                                                                                "VE_COD_CONF, " +
                                                                                "PV_QTD_VOLUME, " +
                                                                                "PV_DESC_VOLUME, " +
                                                                                "PV_COD_SERVIDOR, " +
                                                                                "PV_NOM_CLIENTE, " +
                                                                                "PV_FRETE_POR_CONTA, " +
                                                                                "PV_VLR_FRETE, " +
                                                                                "NA_COD, " +
                                                                                "PV_PROCESSO) " +
                                                                                "VALUES('" + pvv.VE_COD + "', " +
                                                                                        "'" + pvv.TV_COD + "', " +
                                                                                        "'" + pvv.PV_COD + "', " +
                                                                                        "'" + pvv.PV_DATA + "', " +
                                                                                        "'" + pvv.CL_COD + "', " +
                                                                                        "'" + pvv.CP_COD + "', " +
                                                                                        "'" + pvv.PV_PERC_DESC + "', " +
                                                                                        "'" + pvv.PV_VLR_DESC + "', " +
                                                                                        "'" + pvv.FP_COD + "', " +
                                                                                        "'" + pvv.CC_NUM + "', " +
                                                                                        "'" + pvv.PV_OBS + "', " +
                                                                                        "null, " + // PV_STATUS PRECISA SER NULL
                                                                                        "'" + pvv.VE_COD_CONF + "', " +
                                                                                        "'" + pvv.PV_QTD_VOLUME + "', " +
                                                                                        "'" + pvv.PV_DESC_VOLUME + "', " +
                                                                                        "'" + pvv.PV_COD_SERVIDOR + "', " +
                                                                                        "'" + pvv.PV_NOM_CLIENTE + "', " +
                                                                                        "'" + pvv.PV_FRETE_POR_CONTA + "', " +
                                                                                        "'" + pvv.PV_VLR_FRETE + "', " +
                                                                                        "'" + pvv.NA_COD + "', " +
                                                                                        "'" + pvv.PV_PROCESSO + "')";
                sqliteconnection_No_Async.Query<T_PEDIDO_VENDA_VENDEDOR>(query);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> Insert_Or_Update_PVV_Async(T_PEDIDO_VENDA_VENDEDOR pvv)
        {
            try
            {
                await sqliteconnection.InsertAsync(pvv);
                //await sqliteconnection.QueryAsync<T_PEDIDO_VENDA_VENDEDOR>("INSERT INTO T_PRODUTO(PR_COD, UN_COD, PR_DESCRICAO, PR_DAT_ALTER, VD_VLR_UNIT, VD_QTD_EST) VALUES('" + produto.PR_COD + "', '" + produto.UN_COD + "', '" + produto.PR_DESCRICAO + "', '" + produto.PR_DAT_ALTER + "', '" + produto.VD_VLR_UNIT + "', '" + produto.VD_QTD_EST + "')");
                return true;
            }
            catch (Exception)
            {
                await sqliteconnection.QueryAsync<T_PEDIDO_VENDA_VENDEDOR>("UPDATE T_PEDIDO_VENDA_VENDEDOR " +
                                                                          "SET CP_COD = '" + pvv.CP_COD + "'," +
                                                                          "FP_COD = '" + pvv.FP_COD + "'" +
                                                                          " WHERE VE_COD = '" + pvv.VE_COD + "' AND TV_COD = '" + pvv.TV_COD + "' AND PV_COD = '" + pvv.PV_COD + "'");
                return false;
            }
        }

        // **************************************************************************************************************************
        // **************** OUTROS TIPOS DE QUERYs **********************************************************************************
        // **************************************************************************************************************************

        // SELECT INCLUINDO VÁRIAS TABELAS (SELECT COM JOIN)
        public async Task<List<Lista_PVV>> Get_ListaPedidos()
        {
            // QUERY
            var query = from pvv in await sqliteconnection.Table<T_PEDIDO_VENDA_VENDEDOR>().ToListAsync()
                        join pv in await sqliteconnection.Table<T_TIPO_VENDA>().ToListAsync()
                        on pvv.TV_COD equals pv.TV_COD
                        join cl in await sqliteconnection.Table<T_CLIENTE>().ToListAsync()
                        on pvv.CL_COD equals cl.CL_COD
                        join ve in await sqliteconnection.Table<T_VENDEDOR>().ToListAsync()
                        on pvv.VE_COD equals ve.VE_COD
                        select new
                        {
                            tv = pvv.TV_COD,
                            cod = pvv.PV_COD,
                            data_Emiss = pvv.PV_DATA,
                            cliente_cod = pvv.CL_COD,
                            razSocial = cl.CL_RAZ_SOCIAL,
                            vendedor = ve.VE_NOME,
                            status = pvv.PV_STATUS,
                            codPedServidor = pvv.PV_COD_SERVIDOR
                        };

            List<Lista_PVV> resultList = new List<Lista_PVV>();

            // CARREGA A LISTA COMPLETA
            foreach (var item in query)
            {
                decimal vlrVenda = (decimal)await Get_PrecoTotal_IPVV(item.cod);
                resultList.Add(new Lista_PVV
                {
                    tipoVenda = item.tv,
                    codigo = item.cod,
                    emiss = Convert.ToDateTime(item.data_Emiss).ToString("dd/MM/yyyy"),
                    cliente_Cod = item.cliente_cod,
                    razao_Social = item.razSocial,
                    vlr_Venda = vlrVenda,
                    vlr_Venda_Representacao = await App.cultInfo(vlrVenda),
                    vendedor = item.vendedor,
                    status = item.status == null ? "" : item.status,
                    cod_Ped_Serv = item.codPedServidor == null ? "0" : item.codPedServidor,
                    pv_data = Convert.ToDateTime(item.data_Emiss)
                });
            }
            return resultList;
        }

        
        public async Task<List<Lista_PVV>> GetPVV_POR_DATA_Async(string dataIni, string dataFim)
        {
            List<ListaPVV_Data> query = new List<ListaPVV_Data>();

            query = await sqliteconnection.QueryAsync<ListaPVV_Data>("SELECT pvv.TV_COD, pvv.PV_COD, PV_DATA, pvv.CL_COD, cl.CL_RAZ_SOCIAL, ve.VE_NOME, pvv.PV_STATUS, pvv.PV_COD_SERVIDOR, pvv.PV_PROCESSO" +
                                                                " FROM T_PEDIDO_VENDA_VENDEDOR AS pvv" +
                                                                //" INNER JOIN T_TIPO_VENDA AS pv ON pvv.TV_COD = pv.TV_COD" +
                                                                " INNER JOIN T_CLIENTE AS cl ON pvv.CL_COD = cl.CL_COD" +
                                                                " INNER JOIN T_VENDEDOR AS ve ON pvv.VE_COD = ve.VE_COD" +
                                                                " WHERE PV_STATUS = 'E' AND PV_DATA BETWEEN '" + dataIni + "00:00:00" + "' AND '" + dataFim + "23:59:59" + "'");

            //string teste = "";

            List<Lista_PVV> resultList = new List<Lista_PVV>();

            // CARREGA A LISTA COMPLETA
            foreach (var item in query)
            {
                if (item.PV_PROCESSO != "C")
                {
                    decimal vlrVenda = (decimal)await Get_PrecoTotal_IPVV(item.PV_COD);
                    resultList.Add(new Lista_PVV
                    {
                        tipoVenda = item.TV_COD,
                        codigo = item.PV_COD,
                        emiss = Convert.ToDateTime(item.PV_DATA).ToString("dd/MM/yyyy"),
                        cliente_Cod = item.CL_COD,
                        razao_Social = item.CL_RAZ_SOCIAL,
                        vlr_Venda = vlrVenda,
                        vlr_Venda_Representacao = await App.cultInfo(vlrVenda),
                        vendedor = item.VE_NOME,
                        status = item.PV_STATUS == null ? "" : item.PV_STATUS,
                        cod_Ped_Serv = item.PV_COD_SERVIDOR == null ? "0" : item.PV_COD_SERVIDOR,
                        pv_data = Convert.ToDateTime(item.PV_DATA)
                    });
                }
            }
             var resultList1 = resultList.OrderByDescending(item => item.pv_data).ToList();
            return resultList1;
            //return t;
        }

        public async Task<List<Lista_PVV>> GetPVV_NULL_POR_DATA_Async(string dataIni, string dataFim)
        {
            List<ListaPVV_Data> query = new List<ListaPVV_Data>();

            query = await sqliteconnection.QueryAsync<ListaPVV_Data>("SELECT pvv.TV_COD, pvv.PV_COD, PV_DATA, pvv.CL_COD, cl.CL_RAZ_SOCIAL, ve.VE_NOME, pvv.PV_STATUS, pvv.PV_COD_SERVIDOR, pvv.PV_PROCESSO" +
                                                                " FROM T_PEDIDO_VENDA_VENDEDOR AS pvv" +
                                                                //" INNER JOIN T_TIPO_VENDA AS pv ON pvv.TV_COD = pv.TV_COD" +
                                                                " INNER JOIN T_CLIENTE AS cl ON pvv.CL_COD = cl.CL_COD" +
                                                                " INNER JOIN T_VENDEDOR AS ve ON pvv.VE_COD = ve.VE_COD" +
                                                                " WHERE PV_STATUS IS NULL AND PV_DATA BETWEEN '" + dataIni + "00:00:00" + "' AND '" + dataFim + "23:59:59" + "'");

            //string teste = "";

            List<Lista_PVV> resultList = new List<Lista_PVV>();

            // CARREGA A LISTA COMPLETA
            foreach (var item in query)
            {
                if (item.PV_PROCESSO != "C")
                {
                    decimal vlrVenda = (decimal)await Get_PrecoTotal_IPVV(item.PV_COD);
                    resultList.Add(new Lista_PVV
                    {
                        tipoVenda = item.TV_COD,
                        codigo = item.PV_COD,
                        emiss = Convert.ToDateTime(item.PV_DATA).ToString("dd/MM/yyyy"),
                        cliente_Cod = item.CL_COD,
                        razao_Social = item.CL_RAZ_SOCIAL,
                        vlr_Venda = vlrVenda,
                        vlr_Venda_Representacao = await App.cultInfo(vlrVenda),
                        vendedor = item.VE_NOME,
                        status = item.PV_STATUS == null ? "" : item.PV_STATUS,
                        cod_Ped_Serv = item.PV_COD_SERVIDOR == null ? "0" : item.PV_COD_SERVIDOR,
                        pv_data = Convert.ToDateTime(item.PV_DATA)
                    });
                }
            }
            var resultList1 = resultList.OrderByDescending(item => item.pv_data).ToList();
            return resultList1;
            
            //return t;
        }
        public async Task<List<T_PRODUTO>> Get_Total_Produto()
        {
            List<T_PRODUTO> data = sqliteconnection_No_Async.Query<T_PRODUTO>($"SELECT * FROM T_PRODUTO ORDER BY PR_DESCRICAO ASC");
            return data;
        }

        public async Task<ObservableCollection<ImagensSource>> Get_Todas_Fotos(string termo)
        {
            var listaImagens = new ObservableCollection<ImagensSource>();
            if (termo == "" || termo == null)
            {
                string caminhoImagem = "nao_encontrado.png";
                ImageSource imageSource = new FileImageSource { File = caminhoImagem };
                ImagensSource imagemaux = new ImagensSource();
                imagemaux.Imagem1 = imageSource;
                listaImagens.Add(imagemaux);
                return listaImagens;

            }
            else
            {
                var arquivos = Directory.GetFiles(caminhoFoto, $"{termo}*", SearchOption.TopDirectoryOnly)
                                        .Where(arquivo => Path.GetExtension(arquivo).Equals(".jpg", StringComparison.OrdinalIgnoreCase) 
                                                        || Path.GetExtension(arquivo).Equals(".webp", StringComparison.OrdinalIgnoreCase)
                                                        || Path.GetExtension(arquivo).Equals(".png", StringComparison.OrdinalIgnoreCase))
                                        .ToList();

                
                FotosCompartilhar = arquivos;
                foreach (var arquivo in arquivos)
                {
                    ImagensSource imagemaux = new ImagensSource();
                    if (System.IO.File.Exists(arquivo))
                        imagemaux.Imagem1 = ImageSource.FromFile(arquivo);
                    else { }


                    listaImagens.Add(imagemaux);
                }
                if (listaImagens.Count > 0)
                {
                    return listaImagens;
                }
                else
                {
                    string caminhoImagem = "nao_encontrado.png";
                    ImageSource imageSource = new FileImageSource { File = caminhoImagem };
                    ImagensSource imagemaux = new ImagensSource();
                    imagemaux.Imagem1 = imageSource;
                    listaImagens.Add(imagemaux);
                    return listaImagens;
                }
            }
            
        }
        //IMPLEMENTAÇÂO BUSCA POR PARTES 03/04/23 -- JEAN  /\
        // INFORMAÇÕES SOBRE O PEDIDO (REVISAR)
        
       

        // INFORMAÇÕES DO ITEM DO PEDIDO ATUAL
        public async Task<ObservableCollection<Lista_PV>> Get_Info_Item_Pedido(string cod)
        {
            // QUERY
            var query = from ipvv in await sqliteconnection.Table<T_ITEM_PEDIDO_VENDA_VENDEDOR>().ToListAsync()
                        join tp in await sqliteconnection.Table<T_PRODUTO>().ToListAsync()
                        on ipvv.PR_COD equals tp.PR_COD where ipvv.PR_COD == tp.PR_COD && ipvv.PV_COD == cod && ipvv.UN_COD == tp.UN_COD
                        select new
                        {
                            codigo = ipvv.PR_COD,
                            descricao = tp.PR_DESCRICAO,
                            unidade = ipvv.UN_COD,
                            preco = (ipvv.IP_VLR_UNIT),
                            qtd_pedida = ipvv.IP_QTD_PEDIDA,
                            percentual_desconto = ipvv.IP_PERC_DESC,
                            pr_cod_for = tp.PR_COD_FOR,
                            pr_mod_for = tp.PR_MOD_FOR,
                            cod_barra = tp.VD_COD_BAR,
                            preco_promocao = ipvv.IP_VLR_UNIT_INFO,
                            qtd_estoque = tp.VD_QTD_EST
                        };

            //List<T_ITEM_PEDIDO_VENDA_VENDEDOR> l = await sqliteconnection.QueryAsync<T_ITEM_PEDIDO_VENDA_VENDEDOR>("SELECT * FROM [T_ITEM_PEDIDO_VENDA_VENDEDOR]");

            ObservableCollection<Lista_PV> resultList = new ObservableCollection<Lista_PV>();

            Decimal? total = 0, calcDesconto = 0;

            string codBar;

            // CARREGA A LISTA COMPLETA
            foreach (var item in query)
            {
                if (item.percentual_desconto != null)
                {
                    calcDesconto = item.preco - ((item.preco * item.percentual_desconto) / 100);
                    total += calcDesconto * item.qtd_pedida;
                }
                else
                {
                    total += item.preco * item.qtd_pedida;
                }

                

                codBar = item.cod_barra;

                ImageSource imagemaux = null;

                if (System.IO.File.Exists(caminhoFoto + item.cod_barra + ".jpg"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.cod_barra + ".jpg");
                else if (System.IO.File.Exists(caminhoFoto + item.cod_barra + ".png"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.cod_barra + ".png");
                else if (System.IO.File.Exists(caminhoFoto + item.cod_barra + ".webp"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.cod_barra + ".webp");
                else
                    imagemaux = "nao_encontrado.png";

                //float vlrVenda = await Get_PrecoTotal(item.cod);
                resultList.Add(new Lista_PV
                {
                    codigo_produto = item.codigo,
                    descricao_produto = item.descricao,
                    unidade_produto = item.unidade,
                    valor_unitario = (float)item.preco,
                    valor_exibicao = await App.cultInfo(item.preco),
                    valor_com_desconto = await App.cultInfo(calcDesconto),
                    qtd_pedida = (float)item.qtd_pedida,
                    perc_desc = item.percentual_desconto.ToString(),
                    pr_cod_for = item.pr_cod_for,
                    pr_mod_for = item.pr_mod_for,
                    //imagem = codBar == null ? "default_Img.png" : (App.uri_imagem_produto + item.cod_barra),
                    imagem = imagemaux,
                    codigo_barra = item.cod_barra,
                    preco_promocional = await App.cultInfo(item.preco_promocao),
                    total_item = (float)(item.preco * item.qtd_pedida),
                    total_pedido = (float)total,
                    total_item_Exibicao = await App.cultInfo(calcDesconto * item.qtd_pedida),
                    total_pedido_Exibicao = await App.cultInfo(total),
                    qtd_estoque = item.qtd_estoque
                });

                calcDesconto = 0;
            }
            return resultList;
        }

        // PEGAR PRODUTO ESPECÍFICO
        public async Task<List<Lista_PV>> Get_Info_Produto_Especifico(string cod)
        {
           

            var query = await sqliteconnection.Table<T_PRODUTO>().Where(i => i.PR_COD == cod).ToListAsync();

            List<Lista_PV> resultList = new List<Lista_PV>();

            if(query.Count == 0)
            {
                resultList.Add(new Lista_PV
                {
                    codigo_produto = "",
                    descricao_produto = "Item " + cod + " não encontrado.",
                    unidade_produto = "0",
                    valor_unitario = 0,
                    valor_exibicao = "R$ 0,00",
                    qtd_estoque = "0",
                    pr_cod_for = "",
                    pr_mod_for = ""
                });
            }

            string codBar;

            // CARREGA A LISTA COMPLETA
            foreach (var item in query)
            {
                

                codBar = item.VD_COD_BAR;

                ImageSource imagemaux = null;

                if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".jpg"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".jpg");
                else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".png"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".png");
                else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".webp"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".webp");
                else
                    imagemaux = "nao_encontrado.png";

                //float vlrVenda = await Get_PrecoTotal(item.cod);
                resultList.Add(new Lista_PV
                {
                    codigo_produto = item.PR_COD,
                    descricao_produto = item.PR_DESCRICAO,
                    unidade_produto = item.UN_COD,
                    valor_unitario = item.PM_DAT_INICIO != null && item.PM_DAT_FIM != null && item.IM_VLR_UNIT != null ? (float)item.IM_VLR_UNIT : (float)item.VD_VLR_UNIT,
                    valor_exibicao = item.PM_DAT_INICIO != null && item.PM_DAT_FIM != null && item.IM_VLR_UNIT != null ? await App.cultInfo(item.IM_VLR_UNIT) : await App.cultInfo(item.VD_VLR_UNIT),
                    qtd_estoque = item.VD_QTD_EST,
                    pr_cod_for = item.PR_COD_FOR,
                    imagem = imagemaux,
                    pr_mod_for = item.PR_MOD_FOR,
                    //data_promocao = item.PM_DAT_INICIO,
                    data_fim_promocao = item.PM_DAT_FIM
                });
            }
            return resultList;
        }


        public async Task<bool> Insert_Or_Update_Parametros_Async(T_VENDEDOR_PS prmt)
        {
            try
            {
                await sqliteconnection.InsertOrReplaceAsync(prmt);
                
                return true;
            }
            catch (Exception)
            {
                //await sqliteconnection.UpdateAsync(prmt);
                await sqliteconnection.QueryAsync<T_VENDEDOR_PS>("UPDATE T_VENDEDOR_PS " +
                                                                "SET VE_COD = '" + prmt.VE_COD + "'," +
                                                                "VP_COD = '" + prmt.VP_COD + "'," +
                                                                "VP_VALOR = '" + prmt.VP_VALOR + "'," +
                                                                "VP_DAT_ALTER = '" + prmt.VP_DAT_ALTER + "'" +
                                                                " WHERE VE_COD = '" + prmt.VE_COD + "' AND VP_COD = '" + prmt.VP_COD + "'");
                return false;
            }
        }
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ///                     BUSCA DE PRODUTOS NOVA    04/04/23 JEAN                      ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public async Task<List<T_PRODUTO>> Get_Total_Produto_NOVO(string sql)
        {
            try
            {
                List<T_PRODUTO> data = sqliteconnection_No_Async.Query<T_PRODUTO>(sql);
                return data;
            }
            catch { return new List<T_PRODUTO>(); }
        }
        //IMPLEMENTAÇÂO BUSCA POR PARTES 03/04/23 -- JEAN
        public async Task<ObservableCollection<Lista_PV>> Get_Busca_Produtos(string sql, int offset)
        {
            sql = sql + $" LIMIT 20 OFFSET {offset}";
            //string sql = $"SELECT * FROM T_PRODUTO ORDER BY PR_DESCRICAO ASC LIMIT 20 OFFSET {_offset}";
            try
            {
                List<T_PRODUTO> data = sqliteconnection_No_Async.Query<T_PRODUTO>(sql);
            
            string codBar;
            decimal prc_promocao = 0;

                ObservableCollection<Lista_PV> lista_PVs = new ObservableCollection<Lista_PV>();

            // CARREGA A LISTA COMPLETA
            foreach (var item in data)
            {
                codBar = item.VD_COD_BAR;

                prc_promocao = 0;

                try
                {
                    prc_promocao = (decimal)item.IM_VLR_UNIT2;
                }
                catch (Exception)
                {
                    prc_promocao = 0;
                }
                    if (App.t_vendedor.Count > 0)
                    {
                        if (App.t_vendedor[0].TP_COD == "1")
                        {
                            item.VD_VLR_UNIT = item.VLR_AVISTA_TAB1;
                        }
                    }
                    else
                    {
                        if (LoginPage.ve.TP_COD == "1")
                        {
                            item.VD_VLR_UNIT = item.VLR_AVISTA_TAB1;
                        }
                    }


                ImageSource imagemaux = null;

                if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".jpg"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".jpg");
                else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".png"))
                    imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".png");
                    else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".webp"))
                        imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".webp");
                    else
                    imagemaux = "nao_encontrado.png";

                lista_PVs.Add(new Lista_PV
                {
                    codigo_produto = item.PR_COD,
                    descricao_produto = item.PR_DESCRICAO,
                    unidade_produto = item.UN_COD,
                    valor_unitario =  item.IM_VLR_UNIT2 != null ? (float)item.IM_VLR_UNIT2 : (float)item.VD_VLR_UNIT,
                    valor_exibicao = await App.cultInfo(item.VD_VLR_UNIT),
                    preco_promocional = item.IM_VLR_UNIT2 != null ? await App.cultInfo(item.IM_VLR_UNIT2) : "",
                    valor_reposicao = await App.cultInfo(item.VLR_UNIT_ULT_COMPRA),
                    qtd_estoque = item.VD_QTD_EST,
                    pr_cod_for = item.PR_COD_FOR,
                    pr_mod_for = item.PR_MOD_FOR,
                    dt_ini = item.PM_DAT_INICIO,
                    dt_fim = item.PM_DAT_FIM,
                    imagem = imagemaux,
                    qtd_embalagem = item.EMB_MASTER,
                    codigo_barra = item.VD_COD_BAR,
                    dat_cad = item.DAT_CAD
                });
            }
                if (lista_PVs.Count() > 0)
                {
                    return lista_PVs;
                }
                else
                {
                    return new ObservableCollection<Lista_PV>();
                }
            }
            catch( Exception e) 
            {              
                return new ObservableCollection<Lista_PV>();
            }
        }

        public async Task<ObservableCollection<Lista_PV>> LoadLoadMoreItems2(Lista_PV currentItem, string sql)
        {
            try
            {
                int itemIndex = ProdutosPage.item_Para_Adicionar_Lista.IndexOf(currentItem);

                int offset = ProdutosPage.item_Para_Adicionar_Lista.Count;
                sql = sql + $" LIMIT 20 OFFSET {offset}";
                //string sql = $"SELECT * FROM T_PRODUTO LIMIT 20 OFFSET {_offset}";
                List<T_PRODUTO> data = sqliteconnection_No_Async.Query<T_PRODUTO>(sql);
                string codBar;
                decimal prc_promocao = 0;

                //CARREGA MAIS 20 ITENS
                foreach (var item in data)
                {
                    if (App.NomeEmpresa == "Ponto Mágico") { codBar = null; }
                    else { codBar = item.VD_COD_BAR; }



                    prc_promocao = 0;

                    try
                    {
                        prc_promocao = (decimal)item.IM_VLR_UNIT2;
                    }
                    catch (Exception)
                    {
                        prc_promocao = 0;
                    }
                    if (App.t_vendedor[0].TP_COD == "1")
                    {
                        item.VD_VLR_UNIT = item.VLR_AVISTA_TAB1;
                    }

                    ImageSource imagemaux = null;

                    if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".jpg"))
                        imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".jpg");
                    else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".png"))
                        imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".png");
                    else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".webp"))
                        imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".webp");
                    else
                        imagemaux = "nao_encontrado.png";


                    ProdutosPage.item_Para_Adicionar_Lista.Add(new Lista_PV
                    {
                        codigo_produto = item.PR_COD,
                        descricao_produto = item.PR_DESCRICAO,
                        unidade_produto = item.UN_COD,
                        valor_unitario =  item.IM_VLR_UNIT2 != null ? (float)item.IM_VLR_UNIT2 : (float)item.VD_VLR_UNIT,
                        valor_exibicao =  await App.cultInfo(item.VD_VLR_UNIT),
                        preco_promocional = item.IM_VLR_UNIT2 != null ? await App.cultInfo(item.IM_VLR_UNIT2) : "",
                        valor_reposicao = await App.cultInfo(item.VLR_UNIT_ULT_COMPRA),
                        qtd_estoque = item.VD_QTD_EST,
                        pr_cod_for = item.PR_COD_FOR,
                        pr_mod_for = item.PR_MOD_FOR,
                        dt_ini = item.PM_DAT_INICIO,
                        dt_fim = item.PM_DAT_FIM,
                        imagem = imagemaux,
                        qtd_embalagem = item.EMB_MASTER,
                        codigo_barra = item.VD_COD_BAR,
                        dat_cad = item.DAT_CAD
                    });
                }


                return ProdutosPage.item_Para_Adicionar_Lista;
            }
            catch
            {
                return ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
            }
        }
        public async Task<ObservableCollection<Lista_PV>> Get_Item_Pedido_CodProduto(string prCod)
        {
            try
            {
                List<T_PRODUTO> data = sqliteconnection_No_Async.Query<T_PRODUTO>("SELECT * FROM T_PRODUTO WHERE PR_COD = " + prCod + " AND VD_VENDIDO_EXT != 'N' ");

                string codBar;
                decimal prc_promocao = 0;

                // CARREGA A LISTA COMPLETA
                foreach (var item in data)
                {
                    if (item.PR_SAI_TAB_EXT == "S")
                    {
                        prCod = item.PR_COD;

                        prc_promocao = 0;

                        try
                        {
                            prc_promocao = (decimal)item.IM_VLR_UNIT;
                        }
                        catch (Exception)
                        {
                            prc_promocao = 0;
                        }
                        if (App.t_vendedor[0].TP_COD == "1")
                        {
                            item.VD_VLR_UNIT = item.VLR_AVISTA_TAB1;
                        }


                        ImageSource imagemaux = null;

                        if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".jpg"))
                            imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".jpg");
                        else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".png"))
                            imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".png");
                        else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".webp"))
                            imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".webp");
                        else
                            imagemaux = "nao_encontrado.png";

                        ProdutosPage.item_Para_Adicionar_Lista.Add(new Lista_PV
                        {
                            codigo_produto = item.PR_COD,
                            descricao_produto = item.PR_DESCRICAO,
                            unidade_produto = item.UN_COD,
                            valor_unitario = item.PM_DAT_INICIO != "" && item.PM_DAT_FIM != "" && item.IM_VLR_UNIT != null ? (float)item.IM_VLR_UNIT : (float)item.VD_VLR_UNIT,
                            valor_exibicao = await App.cultInfo(item.VD_VLR_UNIT),
                            preco_promocional = item.IM_VLR_UNIT != null ? await App.cultInfo(item.IM_VLR_UNIT) : "",
                            valor_reposicao = await App.cultInfo(item.VLR_UNIT_ULT_COMPRA),
                            qtd_estoque = item.VD_QTD_EST,
                            pr_cod_for = item.PR_COD_FOR,
                            pr_mod_for = item.PR_MOD_FOR,
                            dt_ini = item.PM_DAT_INICIO,
                            dt_fim = item.PM_DAT_FIM,
                            imagem = imagemaux,
                            qtd_embalagem = item.EMB_MASTER,
                            codigo_barra = item.VD_COD_BAR,
                            dat_cad = item.DAT_CAD
                        });
                    }
                }
                return ProdutosPage.item_Para_Adicionar_Lista;
            }
            catch
            {
                return new ObservableCollection<Lista_PV>(); 
            }
            
            
        }
        public async Task<ObservableCollection<Lista_PV>> Get_Item_Pedido_CodBarra(string prCod)
        {
            try
            {
                List<T_PRODUTO> data = sqliteconnection_No_Async.Query<T_PRODUTO>("SELECT * FROM T_PRODUTO WHERE VD_COD_BAR = " + prCod + " AND VD_VENDIDO_EXT != 'N' ");

                string codBar;
                decimal prc_promocao = 0;

                // CARREGA A LISTA COMPLETA
                foreach (var item in data)
                {
                    if (item.PR_SAI_TAB_EXT == "S")
                    {
                        prCod = item.PR_COD;

                        prc_promocao = 0;

                        try
                        {
                            prc_promocao = (decimal)item.IM_VLR_UNIT;
                        }
                        catch (Exception)
                        {
                            prc_promocao = 0;
                        }
                        if (App.t_vendedor[0].TP_COD == "1")
                        {
                            item.VD_VLR_UNIT = item.VLR_AVISTA_TAB1;
                        }

                        ImageSource imagemaux = null;

                        if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".jpg"))
                            imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".jpg");
                        else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".png"))
                            imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".png");
                        else if (System.IO.File.Exists(caminhoFoto + item.VD_COD_BAR + ".webp"))
                            imagemaux = ImageSource.FromFile(caminhoFoto + item.VD_COD_BAR + ".webp");
                        else
                            imagemaux = "nao_encontrado.png";
                        ProdutosPage.item_Para_Adicionar_Lista = new ObservableCollection<Lista_PV>();
                        ProdutosPage.item_Para_Adicionar_Lista.Add(new Lista_PV
                        {
                            codigo_produto = item.PR_COD,
                            descricao_produto = item.PR_DESCRICAO,
                            unidade_produto = item.UN_COD,
                            valor_unitario = item.PM_DAT_INICIO != "" && item.PM_DAT_FIM != "" && item.IM_VLR_UNIT != null ? (float)item.IM_VLR_UNIT : (float)item.VD_VLR_UNIT,
                            valor_exibicao = await App.cultInfo(item.VD_VLR_UNIT),
                            preco_promocional = item.IM_VLR_UNIT != null ? await App.cultInfo(item.IM_VLR_UNIT) : "",
                            valor_reposicao = await App.cultInfo(item.VLR_UNIT_ULT_COMPRA),
                            qtd_estoque = item.VD_QTD_EST,
                            pr_cod_for = item.PR_COD_FOR,
                            pr_mod_for = item.PR_MOD_FOR,
                            dt_ini = item.PM_DAT_INICIO,
                            dt_fim = item.PM_DAT_FIM,
                            imagem = imagemaux,
                            qtd_embalagem = item.EMB_MASTER,
                            codigo_barra = item.VD_COD_BAR,
                            dat_cad = item.DAT_CAD
                        });
                    }
                }
                return ProdutosPage.item_Para_Adicionar_Lista;
            }
            catch
            {
                return new ObservableCollection<Lista_PV>();
            }


        }
       


    }
}
