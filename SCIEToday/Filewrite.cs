// Decompiled with JetBrains decompiler
// Type: SCIEToday.Filewrite
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using Xamarin.Essentials;

#nullable enable
namespace SCIEToday
{
  public static class Filewrite
  {
    private static 
    #nullable disable
    string documents = FileSystem.AppDataDirectory;
    public static bool initialized = false;

    public static void Init()
    {
      Filewrite.initialized = true;
      Filewrite.documents = FileSystem.AppDataDirectory;
    }

    public static async Task<CookieContainer> LoadHTTPClient()
    {
      CookieContainer CookieJar = new CookieContainer();
      if (await Filewrite.loadDataByKey("LoggedIn") == "true" && System.IO.File.Exists(Filewrite.documents + "/ClientSessionCookies.dat"))
      {
        FileStream serializationStream = new FileStream(Filewrite.documents + "/ClientSessionCookies.dat", FileMode.Open);
        CookieJar = new BinaryFormatter().Deserialize((Stream) serializationStream) as CookieContainer;
        serializationStream.Close();
      }
      CookieContainer cookieContainer = CookieJar;
      CookieJar = (CookieContainer) null;
      return cookieContainer;
    }

    public static void SaveHTTPClient(CookieContainer CookieJar)
    {
      FileStream serializationStream = new FileStream(Filewrite.documents + "/ClientSessionCookies.dat", FileMode.Create);
      new BinaryFormatter().Serialize((Stream) serializationStream, (object) CookieJar);
      serializationStream.Close();
    }

    public static async void saveDataByKey(string key, string value)
    {
      await Filewrite.saveDataByKeyTask(key, value);
    }

    public static async Task saveDataByKeyTask(string key, string value)
    {
      try
      {
        int num = await (await DataWrite.Instance).SaveItemAsync(new DataItem()
        {
          Key = key,
          Value = value,
          editTime = DateTime.Now
        });
      }
      catch (Exception ex)
      {
      }
    }

    public static async Task<string> loadDataByKey(string key, string def = "")
    {
      DataItem itemByKeyAsync = await (await DataWrite.Instance).GetItemByKeyAsync(key);
      return itemByKeyAsync == null ? def : itemByKeyAsync.Value;
    }

    public static async Task<List<Cookie>> GetCookiesAsync()
    {
      if (!(await Filewrite.loadDataByKey("LoggedIn") == "true") || !System.IO.File.Exists(Filewrite.documents + "/ClientSessionCookies.dat"))
        return (List<Cookie>) null;
      FileStream serializationStream = new FileStream(Filewrite.documents + "/ClientSessionCookies.dat", FileMode.Open);
      CookieContainer cookieContainer = new BinaryFormatter().Deserialize((Stream) serializationStream) as CookieContainer;
      serializationStream.Close();
      List<Cookie> cookiesAsync = new List<Cookie>();
      Uri uri = new Uri("https://www.alevel.com.cn");
      foreach (Cookie cookie in cookieContainer.GetCookies(uri))
        cookiesAsync.Add(cookie);
      return cookiesAsync;
    }
  }
}
