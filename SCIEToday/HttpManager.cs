// Decompiled with JetBrains decompiler
// Type: SCIEToday.HttpManager
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using SCIEToday.Dev.Models;
using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public static class HttpManager
  {
    public static 
    #nullable disable
    HttpClient client = new HttpClient((HttpMessageHandler) DependencyService.Get<IMyOwnNetService>((DependencyFetchTarget) 0).GetHttpClientHandler());
    public static Dictionary<string, string> FullnameCacheByShortname = new Dictionary<string, string>();

    public static async Task<bool> GetUserToken(string sid, string base64token)
    {
      string str = await (await HttpManager.client.PostAsync("https://sciedev.com/api/endpoint/verify", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) new Dictionary<string, string>()
      {
        {
          nameof (sid),
          sid
        },
        {
          nameof (base64token),
          base64token
        }
      }))).Content.ReadAsStringAsync();
      if (str.Length != 40)
        return false;
      Preferences.Set("token", str);
      Preferences.Set("token_date", DateTime.Now);
      return true;
    }

    public static async Task<List<Banner>> GetUserBanners(string userID)
    {
      try
      {
        return JsonConvert.DeserializeObject<List<Banner>>(await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Post, "https://sciedev.com/api/today/v2/banner/byuser")
        {
          Content = (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) new Dictionary<string, string>()
          {
            {
              "userid",
              "s" + userID
            }
          })
        })).Content.ReadAsStringAsync());
      }
      catch (HttpRequestException ex)
      {
        return new List<Banner>();
      }
      catch (Exception ex)
      {
        Console.WriteLine((object) ex);
        return new List<Banner>();
      }
    }

    public static async Task<Banner> GetBanner(string bannerId)
    {
      try
      {
        return JsonConvert.DeserializeObject<Banner>(await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Get, "https://sciedev.com/api/today/v2/banner/byid?bannerId=" + bannerId))).Content.ReadAsStringAsync());
      }
      catch (JsonException ex)
      {
        return (Banner) null;
      }
      catch (HttpRequestException ex)
      {
        return (Banner) null;
      }
      catch (Exception ex)
      {
        Console.WriteLine((object) ex);
        return (Banner) null;
      }
    }

    public static async Task GetUserTheme()
    {
      try
      {
        string str = await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Get, "https://sciedev.com/api/today/v2/theme"))).Content.ReadAsStringAsync();
        if (str.Length <= 5)
        {
          await Filewrite.saveDataByKeyTask("OnlineSkin", "false");
          await Filewrite.saveDataByKeyTask("Theme", "default");
          return;
        }
        Theme theme = JsonConvert.DeserializeObject<Theme>(str);
        if (theme != null)
        {
          await Filewrite.saveDataByKeyTask("OnlineSkin", "true");
          await Filewrite.saveDataByKeyTask("PrimaryAccent", theme.PrimaryAccent);
          await Filewrite.saveDataByKeyTask("SecondaryAccent", theme.SecondaryAccent);
          await Filewrite.saveDataByKeyTask("Theme", theme.id);
        }
        else
        {
          await Filewrite.saveDataByKeyTask("Theme", "default");
          await Filewrite.saveDataByKeyTask("OnlineSkin", "false");
        }
        theme = (Theme) null;
      }
      catch (Exception ex)
      {
        await Filewrite.saveDataByKeyTask("Theme", "default");
        await Filewrite.saveDataByKeyTask("OnlineSkin", "false");
      }
    }

    public static async Task<List<Theme>> GetUserThemes()
    {
      try
      {
        return JsonConvert.DeserializeObject<List<Theme>>(await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Get, "https://sciedev.com/api/today/v2/themes"))).Content.ReadAsStringAsync());
      }
      catch (JsonReaderException ex)
      {
        return new List<Theme>();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<Theme>();
      }
    }

    public static async Task<List<Event>> GetEvents()
    {
      try
      {
        return JsonConvert.DeserializeObject<List<Event>>(await (await HttpManager.client.GetAsync("https://sciedev.com/api/today/events")).Content.ReadAsStringAsync());
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<Event>();
      }
    }

    public static async Task<string> Version()
    {
      string str = "https://sciedev.com/api/today/version";
      try
      {
        return (await HttpManager.client.GetAsync(str)).Content.ReadAsStringAsync().Result;
      }
      catch (Exception ex)
      {
        if (ex.Message == "The Internet connection appears to be offline.")
        {
          MainProgram.isOffline = true;
          MainProgram.mainPage.Notification("No Internet, Offline Mode");
        }
        return "Error " + ex.Message;
      }
    }

    public static async Task<string> GetFullnameByShortname(string shortname)
    {
      if (HttpManager.FullnameCacheByShortname.ContainsKey(shortname))
        return HttpManager.FullnameCacheByShortname[shortname];
      try
      {
        Dictionary<string, string> dictionary = new Dictionary<string, string>()
        {
          {
            nameof (shortname),
            shortname
          }
        };
        HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://sciedev.com/api/today/teachers/fullname/by_short");
        httpRequestMessage.Headers.Add("SCIEToday-Token", Preferences.Get("token", ""));
        httpRequestMessage.Content = (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) dictionary);
        string fullnameByShortname = await (await HttpManager.client.SendAsync(httpRequestMessage)).Content.ReadAsStringAsync();
        if (fullnameByShortname != "")
          HttpManager.FullnameCacheByShortname[shortname] = fullnameByShortname;
        return fullnameByShortname;
      }
      catch (Exception ex)
      {
        return "";
      }
    }

    public static async void SwitchToFullnameAsync(Session session)
    {
      string shortname = session.teacher;
      string str = await HttpManager.GetFullnameByShortname(shortname);
      if (str == "")
        str = shortname;
      session.teacher = str;
      shortname = (string) null;
    }

    public static async Task<string> SendThemeChange(string theme)
    {
      Dictionary<string, string> dictionary = new Dictionary<string, string>()
      {
        {
          nameof (theme),
          theme
        }
      };
      return await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Post, "https://sciedev.com/api/today/v2/theme/switch")
      {
        Content = (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) dictionary)
      })).Content.ReadAsStringAsync();
    }

    public static async Task<List<Flower>> GetFlowers(string theme)
    {
      HttpMethod method = HttpMethod.Get;
      HttpRequestMessage request = new HttpRequestMessage(method, "https://sciedev.com/api/today/v2/flowers?sid=" + await Filewrite.loadDataByKey("Username"));
      method = (HttpMethod) null;
      List<Flower> flowerList = JsonConvert.DeserializeObject<List<Flower>>(await (await HttpManager.SendRequest(request)).Content.ReadAsStringAsync());
      return flowerList == null ? new List<Flower>() : flowerList;
    }

    public static async Task<int> GetChristmasGiftsCount()
    {
      try
      {
        string s = await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Get, "https://sciedev.com/api/today/v2/christmas/giftcount"))).Content.ReadAsStringAsync();
        int christmasGiftsCount = 0;
        ref int local = ref christmasGiftsCount;
        int.TryParse(s, out local);
        return christmasGiftsCount;
      }
      catch (JsonReaderException ex)
      {
        return 0;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return 0;
      }
    }

    public static async Task<List<ChristmasGift>> GetChristmasGifts()
    {
      try
      {
        return JsonConvert.DeserializeObject<List<ChristmasGift>>(await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Get, "https://sciedev.com/api/today/v2/christmas/gifts"))).Content.ReadAsStringAsync());
      }
      catch (JsonReaderException ex)
      {
        return new List<ChristmasGift>();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<ChristmasGift>();
      }
    }

    public static async Task<int> GetChristmasGiftCanSend()
    {
      try
      {
        string s = await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Get, "https://sciedev.com/api/today/v2/christmas/canSend"))).Content.ReadAsStringAsync();
        int christmasGiftCanSend = 0;
        ref int local = ref christmasGiftCanSend;
        int.TryParse(s, out local);
        return christmasGiftCanSend;
      }
      catch (JsonReaderException ex)
      {
        return 0;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return 0;
      }
    }

    public static async Task<string> SendChristmasGift(string recipient, string message)
    {
      try
      {
        return await (await HttpManager.SendRequest(new HttpRequestMessage(HttpMethod.Post, "https://sciedev.com/api/today/v2/christmas/send")
        {
          Content = (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) new Dictionary<string, string>()
          {
            {
              nameof (recipient),
              recipient
            },
            {
              nameof (message),
              message
            }
          })
        })).Content.ReadAsStringAsync();
      }
      catch (HttpRequestException ex)
      {
        return "false";
      }
      catch (Exception ex)
      {
        Console.WriteLine((object) ex);
        return "false";
      }
    }

    private static async Task<HttpResponseMessage> SendRequest(HttpRequestMessage request)
    {
      request.Headers.Add("SCIEToday-Token", Preferences.Get("token", ""));
      return await HttpManager.client.SendAsync(request);
    }

    public static async Task<string> IsCapabilitiesEnabled()
    {
      try
      {
        string str = await Filewrite.loadDataByKey("Username");
        return await (await HttpManager.client.GetAsync("https://sciedev.com/api/today/capabilities/enabled?sid=" + str)).Content.ReadAsStringAsync();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return string.Format("error {0}", (object) ex);
      }
    }

    public static async Task<string> SendLeaveEmail(LeaveEmail email) => "";

    public static async Task<string> RequestSigning(string signature)
    {
      try
      {
        KeyStore.developerMode = false;
        if (KeyStore.developerMode)
        {
          Dictionary<string, string> dictionary = new Dictionary<string, string>()
          {
            {
              nameof (signature),
              signature
            },
            {
              "key",
              KeyStore.developerKey
            }
          };
          return await (await HttpManager.client.PostAsync("https://sciedev.com/api/today/v2/developer/sign", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) dictionary))).Content.ReadAsStringAsync();
        }
        byte[] bytes = Convert.FromBase64String(KeyStore.key);
        for (int index = 0; index < bytes.Length; ++index)
          bytes[index] -= (byte) (index % 10);
        string str1 = Encoding.UTF8.GetString(bytes);
        DateTime utcNow = DateTime.UtcNow;
        int day1 = utcNow.Day;
        utcNow = DateTime.UtcNow;
        int month1 = utcNow.Month;
        string str2 = (day1 + month1).ToString();
        string str3 = str1;
        utcNow = DateTime.UtcNow;
        int month2 = utcNow.Month;
        utcNow = DateTime.UtcNow;
        int day2 = utcNow.Day;
        string str4 = (month2 * day2).ToString();
        string s = str2 + str3 + str4;
        Dictionary<string, string> dictionary1 = new Dictionary<string, string>()
        {
          {
            nameof (signature),
            Convert.ToBase64String(Encryptor.AES_Encrypt(Encoding.UTF8.GetBytes(signature), Encoding.UTF8.GetBytes(s)))
          }
        };
        return await (await HttpManager.client.PostAsync("https://sciedev.com/api/today/v2/sign", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) dictionary1))).Content.ReadAsStringAsync();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return ex.Message ?? "";
      }
    }
  }
}
