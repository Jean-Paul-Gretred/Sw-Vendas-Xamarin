using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SQLite;
using System;
using System.Collections.Generic;
using System.Threading;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwVendas
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Logout : ContentPage
    {

        public Logout()
        {
            Logoutf();
            InitializeComponent();

        }

        

        public async void Logoutf()
        {
            T_ATUALIZACAO_TABELA tat = new T_ATUALIZACAO_TABELA();

            Device.BeginInvokeOnMainThread(async () =>
            {
                var result = await this.DisplayAlert("SwVendas", "Deseja sair do programa?", "Sim", "Não");
                if (result)
                {
                    //ShellContent.ContentTemplateProperty;
                    //await CurrentShell.Navigation.PushAsync(new HomePage());

                    // APAGA TODA A TABELA DE LOGIN AUTOMÁTICO (SERÁ NECESSÁRIO FAZER LOGIN NOVAMENTE)
                    App.Database.Delete_Logado();
                    App.Database.Delete_Vendedor();                   


                    
                    // ABRE A TELA DE LOGIN
                    await Navigation.PushModalAsync(new LoginPage());
                }
            });


        }

        }
    }