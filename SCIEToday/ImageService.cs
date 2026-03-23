// Decompiled with JetBrains decompiler
// Type: SCIEToday.ImageService
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday
{
  public static class ImageService
  {
    private static readonly HttpClient _client = new HttpClient();

    public static Task<byte[]> DownloadImage(string imageUrl)
    {
      return ImageService._client.GetByteArrayAsync(imageUrl);
    }

    public static Task<string> DownloadText(string fileUrl)
    {
      return ImageService._client.GetStringAsync(fileUrl);
    }

    public static void SaveTextToDisk(string fileName, string text)
    {
      Preferences.Set(fileName, text);
    }

    public static string GetTextFromDisk(string fileName)
    {
      return Preferences.Get(fileName, string.Empty);
    }

    public static void SaveToDisk(string imageFileName, byte[] imageAsBase64String)
    {
      Preferences.Set(imageFileName, Convert.ToBase64String(imageAsBase64String));
    }

    public static ImageSource GetFromDisk(string imageFileName)
    {
      string imageAsBase64String = Preferences.Get(imageFileName, string.Empty);
      return ImageSource.FromStream((Func<Stream>) (() => (Stream) new MemoryStream(Convert.FromBase64String(imageAsBase64String))));
    }
  }
}
