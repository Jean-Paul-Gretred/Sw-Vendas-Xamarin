using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static Java.Util.ResourceBundle;
using Xamarin.Forms.Platform.Android;
using Xamarin.Forms;
using SwVendas.Droid.RestaurantApp.Droid.Renderers;

[assembly: ExportRenderer(typeof(SearchBar), typeof(StyledSearchBarRenderer))]
namespace SwVendas.Droid
{
    
namespace RestaurantApp.Droid.Renderers
    {
        [Obsolete]
        class StyledSearchBarRenderer : SearchBarRenderer
        {
            

            protected override void OnElementChanged(ElementChangedEventArgs<SearchBar> e)
            {
                base.OnElementChanged(e);
                if (Control != null)
                {
                    var searchView = base.Control as SearchView;
                    int searchIconId = Context.Resources.GetIdentifier("android:id/search_mag_icon", null, null);
                    ImageView searchViewIcon = (ImageView)searchView.FindViewById<ImageView>(searchIconId);
                    searchViewIcon.SetImageDrawable(null);

                }
            }
        }
    }
}