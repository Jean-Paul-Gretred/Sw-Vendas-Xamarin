using System;
using System.IO;
using Android.Content;
using Java.IO;
using Xamarin.Forms;
using System.Threading.Tasks;
using PCLExt.FileStorage.Folders;
using PCLExt.FileStorage;
using Xamarin.Essentials;
using Android.OS;

[assembly: Dependency(typeof(SaveAndroid))]

public class SaveAndroid : ISave
{
    //Method to save document as a file in Android and view the saved document
    public async Task SaveAndView(string path, string fileName, String contentType, MemoryStream stream)
    {
        string root = null;
     
            //root = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

        root = path;

        //Create directory and file 
        Java.IO.File myDir = new Java.IO.File(root);
        myDir.Mkdir();

        Java.IO.File file = new Java.IO.File(myDir, fileName);

        //Remove if the file exists
        if (file.Exists()) file.Delete();

        //Write the stream into the file
        FileOutputStream outs = new FileOutputStream(file);
        outs.Write(stream.ToArray());

        //outs.Flush();
        //outs.Close();

        //Invoke the created file for viewing
        //if (file.Exists())
        //{
        //    Android.Net.Uri thepath = Android.Net.Uri.FromFile(file);
        //    string extension = Android.Webkit.MimeTypeMap.GetFileExtensionFromUrl(Android.Net.Uri.FromFile(file).ToString());
        //    string mimeType = Android.Webkit.MimeTypeMap.Singleton.GetMimeTypeFromExtension(extension);
        //    Intent intent = new Intent(Intent.ActionView);
        //    intent.SetDataAndType(thepath, mimeType);
        //    Forms.Context.StartActivity(Intent.CreateChooser(intent, "Choose App"));
        //}

    }

    //public async Task SaveIMG()
    //{
    //    var javafile = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads);
    //    var localPath = Path.Combine(javafile.AbsolutePath, "com.dotgears.flappybird.apk");
    //}
}
