using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SQLite;
using System;
using System.Threading.Tasks;

namespace SwVendas
{
    public class CreatingDB
    {
        public static SQLiteAsyncConnection sqliteconnection;

        public const string DbFileName = "BSIG2_LITE.db3";

        public void Database()
        {
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();
            //cria o arquivo
            var arquivo = pasta.CreateFile(DbFileName, CreationCollisionOption.OpenIfExists);
            //ABRE O BD
            sqliteconnection = new SQLiteAsyncConnection(arquivo.Path);

            // CRIA AS TABELAS NO BD SE NÃO EXISTIREM
            // TABELAS DE USUARIOS
            Android_Metadata().Wait();
            Create_OPCOES().Wait();
            Create_T_VENDEDOR_PS().Wait();
            Create_T_ATUALIZACAO_TABELA().Wait();
            Create_T_USUARIO().Wait();
            Create_LOGADO().Wait();
            //Create_T_BAIRRO().Wait();
            //Create_T_CIDADE().Wait();
            Create_T_VENDEDOR().Wait();
            // DEMAIS TABELAS
            Create_T_CLIENTE().Wait();
            Create_T_CONTATO_CLIENTE();
            Create_T_GRUPO().Wait();
            Create_T_CONDICAO_PAGAMENTO().Wait();
            Create_T_END_CLIENTE().Wait();
            Create_T_FORMA_PAGAMENTO().Wait();
            Create_T_PEDIDO_VENDA_VENDEDOR().Wait();
            Create_T_PEDIDO_VENDA().Wait();
            //Create_T_UF().Wait();
            create_T_UNID_PRODUTO().Wait();
            Create_T_PRODUTO().Wait();
            Create_T_PROMOCAO().Wait();
            Create_T_ITEM_PROMOCAO().Wait();
            //create_T_SEQUENCIA_AUTOMATICA().Wait();
            Create_T_TIPO_VENDA().Wait();
            //Create_T_VENDIDO().Wait();
            Create_T_ITEM_PEDIDO_VENDA_VENDEDOR().Wait();
        }

        private Task<int> Create_T_ITEM_PROMOCAO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_ITEM_PROMOCAO ( " +
                                                    "PM_COD varchar(5) NOT NULL," +
                                                    "PR_COD varchar(15) NOT NULL," +
                                                    "UN_COD varchar(6) NOT NULL," +
                                                    "IM_VLR_UNIT money NOT NULL," +
                                                    "IM_DAT_ALTER datetime," +                                                    

                                                    "PRIMARY KEY(PM_COD, PR_COD, UN_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_PROMOCAO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PROMOCAO ( " +
                                                    "PM_COD varchar(5) NOT NULL," +
                                                    "PM_DESCRICAO varchar(100)," +
                                                    "PM_DAT_INICIO datetime," +
                                                    "PM_DAT_FIM datetime," +
                                                    "PM_DAT_ALTER datetime," +
                                                    "PM_VALIDADE_TAB varchar(20)," +
                                                    "PM_VALIDADE_CP varchar(100)," +
                                                    "PM_VALIDADE_CL varchar(300)," +

                                                    "PRIMARY KEY(PM_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Android_Metadata()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists android_metadata (locale TEXT);");
        }

        private Task<int> Create_T_VENDEDOR_PS()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_VENDEDOR_PS ( " +
                                                    "VE_COD varchar(3) NOT NULL," +
                                                    "VP_COD varchar(3) NOT NULL," +
                                                    "VP_VALOR varchar(2000)," +
                                                    "VP_DAT_ALTER datetime," +

                                                    "PRIMARY KEY(VE_COD, VP_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_ATUALIZACAO_TABELA()
        {
            
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_ATUALIZACAO_TABELA (" +
                                                    "tabela varchar(50) PRIMARY KEY ON CONFLICT ABORT," +
                                                    "data datetime," +
                                                    "data_check datetime" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_LOGADO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists LOGADO ( " +
                                                    "id integer," +
                                                    "nome_Usuario_FIXO varchar," +
                                                    "nome_Vendedor_FIXO varchar, " +
                                                    "senha_FIXO varchar," +
                                                    "cod_Ve_FIXO varchar," +
                                                    "status_Login varchar," +

                                                    "PRIMARY KEY(id)" +
                                                    ");"
                                                 );
        }

        

        private Task<int> Create_T_CLIENTE()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_CLIENTE ( " +
                                                    "CL_COD varchar(8) NOT NULL," +
                                                    "CL_RAZ_SOCIAL varchar(60) NOT NULL," +
                                                    "CL_NOM_FANTASIA varchar(40)," +
                                                    "CL_CGC varchar(18)," +
                                                    "CL_INSC_EST varchar(20)," +
                                                    "CL_DAT_CAD datetime NOT NULL," +
                                                    "CL_CREDIBILIDADE char(1) NOT NULL," +
                                                    "CL_FATURA char(1) NOT NULL," +
                                                    "CL_HOMEPAGE varchar(100)," +
                                                    "CL_OBS text," +
                                                    "RA_COD varchar(3)," +
                                                    "CG_COD varchar(15) NOT NULL," +
                                                    "CC_COD varchar(8) NOT NULL," +
                                                    "CL_VLR_LIM_CRED money," +
                                                    "CL_CAE varchar(11)," +
                                                    "CL_STATUS char(1)," +
                                                    "CL_DESC_MAX decimal(5,2)," +
                                                    "VE_COD varchar(3)," +
                                                    "CL_DAT_ALTER datetime," +
                                                    "TP_COD varchar(2)," +
                                                    "CL_ENQUADRAMENTO varchar(1)," +
                                                    "SV_NUM varchar(4)," +
                                                    "CL_VLR_LIM_CRED_DIARIO money," +
                                                    "CL_ENVIAR_CARTA_COBRANCA varchar(1)," +
                                                    "GC_COD varchar(3)," +
                                                    "FX_COD varchar(2)," +
                                                    "CL_PERC_RET_PIS decimal(18,8)," +
                                                    "CL_PERC_RET_CONFINS decimal(18,8)," +
                                                    "CL_PERC_RET_CSLL decimal(18,8)," +
                                                    "CL_PERC_RET_IRRF decimal(18,8)," +
                                                    "CL_PERC_RET_PREV decimal(18,8)," +
                                                    "CL_COMISSAO decimal(5,2)," +
                                                    "CL_COD_AUX varchar(3)," +
                                                    "CL_PAGA_DESP_BOLETA varchar(1)," +
                                                    "CL_CAD_SITE varchar(1)," +
                                                    "CP_COD_DIARIO varchar(6)," +
                                                    "CL_PERC_DESC_MSG_BO decimal(5,2)," +

                                                    "PRIMARY KEY(CL_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_CONTATO_CLIENTE()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_CONTATO_CLIENTE ( " +
                                                    "CL_COD varchar(8) NOT NULL," +
                                                    "CC_NUM varchar(2) NOT NULL," +
                                                    "CC_NOME varchar(500)," +
                                                    "CC_TEL varchar(14)," +
                                                    "CC_EMAIL varchar(100)," +
                                                    "CC_DAT_ALTER datetime," +

                                                    "PRIMARY KEY(CL_COD, CC_NUM)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_CONDICAO_PAGAMENTO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_CONDICAO_PAGAMENTO ( " +
                                                    "CP_COD varchar(6) NOT NULL," +
                                                    "CP_DESCRICAO varchar(30) NOT NULL," +
                                                    "CP_PAGA_ADICIONAL1 varchar(1) NOT NULL," +
                                                    "CP_VENDIDO varchar(1)," +
                                                    "CP_PERC_APRAZO float," +
                                                    "CP_PERC_AF float," +
                                                    "CP_DESC_MAX decimal(5,2)," +
                                                    "CP_VLR_MINIMO money," +
                                                    "CP_CLAS int," +
                                                    "CP_VENDIDO_OFFLINE verchar(1)," +
                                                    "CP_VENDIDO_PDV varchar(1)," +
                                                    "CP_DAT_ALTER datetime," +

                                                    "PRIMARY KEY(CP_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_END_CLIENTE()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_END_CLIENTE ( " +
                                                    "CL_COD varchar(8) NOT NULL," +
                                                    "EC_NUM varchar(2) NOT NULL," +
                                                    "EC_END varchar(50)," +
                                                    "UF_SIGLA char(1) NOT NULL," +
                                                    "CI_NOME varchar(50) NOT NULL," +
                                                    "BA_NOME varchar(50) NOT NULL," +
                                                    "EC_CEP varchar(9)," +
                                                    "EC_DAT_ALTER datetime," +
                                                    "EC_LOGRADOURO varchar(60)," +
                                                    "EC_NUMERO varchar(60)," +
                                                    "EC_COMPLEMENTO varchar(60)," +

                                                    "PRIMARY KEY(CL_COD, EC_NUM)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_FORMA_PAGAMENTO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_FORMA_PAGAMENTO ( " +
                                                    "FP_COD varchar(2) NOT NULL," +
                                                    "FP_DESCRICAO varchar(20) NOT NULL," +
                                                    "FP_VENDIDO varchar(1)," +
                                                    "FP_GARANTIDO varchar(1)," +
                                                    "FP_DAT_ALTER datetime," +

                                                    "PRIMARY KEY(FP_COD)" +
                                                    ");"
                                                 );
        }

       

        private Task<int> Create_T_ITEM_PEDIDO_VENDA_VENDEDOR()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_ITEM_PEDIDO_VENDA_VENDEDOR ( " +
                                                    "VE_COD varchar(3) NOT NULL," +
                                                    "TV_COD varchar(7) NOT NULL," +
                                                    "PV_COD varchar(9) NOT NULL," +
                                                    "IP_ITEM int NOT NULL," +
                                                    "PR_COD varchar(15) NOT NULL," +
                                                    "UN_COD varchar(6) NOT NULL," +
                                                    "IP_QTD_PEDIDA decimal(18,3) NOT NULL," +
                                                    "IP_QTD_ATENDIDA decimal(18,3)," +
                                                    "IP_VLR_UNIT money NOT NULL," +
                                                    "IP_PERC_DESC decimal(18,3)," +
                                                    "IP_VLR_DESC money," +
                                                    "IP_QTD_CONFERIDA decimal(18,3)," +
                                                    "PR_COD_KIT varchar(15)," +
                                                    "IP_VLR_UNIT_INFO money," +

                                                    "PRIMARY KEY(VE_COD, TV_COD, PV_COD, IP_ITEM)" +
                                                    //"PRIMARY KEY(VE_COD, TV_COD, PV_COD, PR_COD, UN_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_PEDIDO_VENDA_VENDEDOR()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PEDIDO_VENDA_VENDEDOR ( " +
                                                    "VE_COD varchar(3) NOT NULL," +
                                                    "TV_COD varchar(7) NOT NULL," +
                                                    "PV_COD varchar(9) NOT NULL," +
                                                    "PV_DATA datetime NOT NULL," +
                                                    "CL_COD varchar(8) NOT NULL," +
                                                    "CP_COD varchar(6) NOT NULL," +
                                                    "PV_PERC_DESC decimal(18,8)," +
                                                    "PV_VLR_DESC money," +
                                                    "FP_COD varchar(2) NOT NULL," +
                                                    "CC_NUM varchar(2)," +
                                                    "PV_OBS text," +
                                                    "PV_STATUS varchar(2)," +
                                                    "VE_COD_CONF varchar(3)," +
                                                    "PV_QTD_VOLUME int," +
                                                    "PV_DESC_VOLUME varchar(30)," +
                                                    "PV_COD_SERVIDOR varchar(9)," +
                                                    "PV_NOM_CLIENTE varchar(50)," +
                                                    "PV_FRETE_POR_CONTA varchar(1)," +
                                                    "PV_VLR_FRETE money," +
                                                    "NA_COD varchar(6)," +
                                                    "PV_PROCESSO varchar(1)," +

                                                    "PRIMARY KEY(VE_COD, TV_COD, PV_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_PEDIDO_VENDA()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PEDIDO_VENDA ( " +
                                                    "TV_COD varchar(7) NOT NULL," +
                                                    "PV_COD varchar(9) NOT NULL," +
                                                    "PV_DATA datetime NOT NULL," +
                                                    "CL_COD varchar(8) NOT NULL," +
                                                    "VE_COD varchar(3) NOT NULL," +
                                                    "CP_COD varchar(6) NOT NULL," +
                                                    "PV_PERC_DESC decimal(18, 8)," +
                                                    "PV_VLR_DESC money," +
                                                    "FP_COD varchar(2) NOT NULL," +
                                                    "CC_NUM varchar(2)," +
                                                    "PV_OBS text," +
                                                    "PV_STATUS varchar(2)," +
                                                    "VE_COD_CONF varchar(3)," +
                                                    "PV_QTD_VOLUME int," +
                                                    "PV_DESC_VOLUME varchar(30)," +
                                                    "PV_NOM_CLIENTE varchar(50)," +
                                                    "PV_FRETE_POR_CONTA varchar(50)," +
                                                    "PV_VLR_FRETE money," +
                                                    "VE_COD_AUX varchar(3)," +
                                                    "PV_DAT_ENVIO datetime," +
                                                    "NA_COD varchar(6)," +
                                                    "IT_COD varchar(25)," +
                                                    "PV_COD_RASTREIO varchar(50)," +

                                                    "PRIMARY KEY(TV_COD, PV_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_PRODUTO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_PRODUTO ( " +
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
                                                    "VD_VENDIDO_EXT varchar(5)," +
                                                    "DAT_CAD datetime," +
                                                    "IM_VLR_UNIT2 money," +

                                                    "PRIMARY KEY(PR_COD,UN_COD)" +
                                                    ");"
                                                 );
        }
        private Task<int> Create_T_GRUPO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_GRUPO ( " +
                                                    "GP_COD varchar(15) NOT NULL," +
                                                    "GP_DESCRIÇÃO varchar(60) NOT NULL," +
                                                    "GP_COMISSÃO decimal(18,8)," +
                                                    "GP_CLAS_IMP decimal(18,8)," +
                                                    "GP_DAT_ALTER datetime NOT NULL," +
                                                   
                                                    "PRIMARY KEY(GP_COD)" +
                                                    ");"
                                                 );
        }

        

        private Task<int> Create_T_TIPO_VENDA()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_TIPO_VENDA ( " +
                                                    "TV_COD varchar(7) NOT NULL," +
                                                    "TV_DESCRICAO varchar(30) NOT NULL," +
                                                    "TV_PAGA_ADICIONAL2 varchar(1) NOT NULL," +

                                                    "PRIMARY KEY(TV_COD)" +
                                                    ");"
                                                 );
        }

       

        private Task<int> create_T_UNID_PRODUTO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_UNID_PRODUTO ( " +
                                                    "UN_COD varchar(6) NOT NULL," +
                                                    "UN_DESCRICAO varchar(30) NOT NULL," +
                                                    "UN_COD_IMP varchar(6)," +

                                                    "PRIMARY KEY(UN_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_USUARIO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_USUARIO ( " +
                                                    "US_COD varchar(100) NOT NULL," +
                                                    "US_NOME varchar(20) NOT NULL," +
                                                    "US_SENHA varchar(30) NOT NULL," +
                                                    "US_STATUS char(1)," +

                                                    "PRIMARY KEY(US_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_T_VENDEDOR()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_VENDEDOR ( " +
                                                    "VE_COD varchar(3) NOT NULL," +
                                                    "VE_NOME varchar(40) NOT NULL," +
                                                    "EQ_COD varchar(2) NOT NULL," +
                                                    "TI_COD varchar(1) NOT NULL," +
                                                    "VE_COMISSAO decimal(5,2) NOT NULL," +
                                                    "VE_PREMIO decimal(5,2)," +
                                                    "VE_ADICIONAL1 decimal(5,2)," +
                                                    "VE_ADICIONAL2 decimal(5,2)," +
                                                    "VE_SENHA varchar(30)," +
                                                    "TP_COD varchar(2)," +
                                                    "VE_STATUS char(1)," +
                                                    "FO_COD varchar(5)," +

                                                    "PRIMARY KEY(VE_COD)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_OPCOES()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists OPCOES ( " +
                                                    "id INTEGER PRIMARY KEY NOT NULL," +
                                                    "transporte_tempo INTGETER NOT NULL," +
                                                    "transporte_ativo VARCHAR(1) NOT NULL," +
                                                    "data_transporte datetime, " +
                                                    "ddns VARCHAR(200)," +
                                                    "ip VARCHAR(20)," +
                                                    "ip_ativo VARCHAR(1)," +
                                                    "nome_empresa varchar(200)," +
                                                    "log_data datetime," +
                                                    "data_util datetime," +
                                                    "update_controle varchar(20)," +
                                                    "download_foto_controle INTEGER," +
                                                    "pr_sai_tab VARCHAR(1)," +
                                                    "loja_controle VARCHAR(30)," +
                                                    "estq_zerado VARCHAR(5)," +
                                                    "sucata VARCHAR(1)," +
                                                    "data_ultima_att_fotos datetime" +
                                                    ");"
                                                    );
        }
    }
}
