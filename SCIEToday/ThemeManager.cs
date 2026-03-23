// Decompiled with JetBrains decompiler
// Type: SCIEToday.ThemeManager
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using SCIEToday.Models;
using SCIEToday.Themes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public static class ThemeManager
  {
    public static async void updateTheme(
    #nullable disable
    Profile profile) => await ThemeManager.updateThemeAsync(profile);

    public static async Task updateThemeAsync(Profile profile)
    {
      try
      {
        ICollection<ResourceDictionary> mergedDictionaries = Application.Current.Resources.MergedDictionaries;
        mergedDictionaries.Clear();
        mergedDictionaries.Add((ResourceDictionary) new DefaultTheme());
        if (await Filewrite.loadDataByKey("OnlineSkin", "false") == "true")
        {
          ResourceDictionary dynamicResource = new ResourceDictionary();
          ResourceDictionary resourceDictionary = dynamicResource;
          resourceDictionary.Add("PrimaryAccent", (object) Color.FromHex(await Filewrite.loadDataByKey("PrimaryAccent", "#CCCCCC")));
          resourceDictionary = (ResourceDictionary) null;
          resourceDictionary = dynamicResource;
          resourceDictionary.Add("SecondaryAccent", (object) Color.FromHex(await Filewrite.loadDataByKey("SecondaryAccent", "#CCCCCC")));
          resourceDictionary = (ResourceDictionary) null;
          mergedDictionaries.Add(dynamicResource);
          dynamicResource = (ResourceDictionary) null;
        }
        else
        {
          string str = await Filewrite.loadDataByKey("House", "Empty");
          if (profile != null)
            str = profile.House;
          switch (str)
          {
            case "Fire":
              mergedDictionaries.Add((ResourceDictionary) new FireTheme());
              break;
            case "Water":
              mergedDictionaries.Add((ResourceDictionary) new WaterTheme());
              break;
            case "Wood":
              mergedDictionaries.Add((ResourceDictionary) new WoodTheme());
              break;
            case "Metal":
              mergedDictionaries.Add((ResourceDictionary) new MetalTheme());
              break;
            case "Empty":
              mergedDictionaries.Add((ResourceDictionary) new EmptyTheme());
              break;
            default:
              mergedDictionaries.Add((ResourceDictionary) new EmptyTheme());
              break;
          }
        }
        MainProgram.NotifyThemeRefresh();
        mergedDictionaries = (ICollection<ResourceDictionary>) null;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public static string ProcessHtmlFile(string html)
    {
      Color color1 = MainProgram.housePrimaryColor();
      Color color2 = MainProgram.houseSecondaryColor();
      Color color3 = ((Color) ref color1).WithLuminosity(((Color) ref color1).Luminosity * 0.95);
      Color color4 = ((Color) ref color3).WithHue(((Color) ref color1).Hue + 0.02);
      Color color5 = ((Color) ref color2).WithLuminosity(((Color) ref color2).Luminosity * 1.05);
      Color color6 = ((Color) ref color5).WithHue(((Color) ref color2).Hue + 0.02);
      html = html.Replace("0099cc", ((Color) ref color1).ToHex().Substring(3) ?? "");
      html = html.Replace("a6f8fa", ((Color) ref color2).ToHex().Substring(3) ?? "");
      html = html.Replace("2ce2e7", ((Color) ref color4).ToHex().Substring(3) ?? "");
      html = html.Replace("83e3ff", ((Color) ref color6).ToHex().Substring(3) ?? "");
      return html;
    }

    public static WebViewSource DefaultMountainHtml()
    {
      string end;
      using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SCIEToday.Resources.DynamicBanner.html"))
      {
        using (StreamReader streamReader = new StreamReader(manifestResourceStream))
          end = streamReader.ReadToEnd();
      }
      return ThemeManager.GetBannerWebviewSource(ThemeManager.ProcessHtmlFile(end));
    }

    public static List<Banner> DefaultLocalBanners()
    {
      return new List<Banner>()
      {
        new Banner()
        {
          name = "Mountains",
          id = "Mountains",
          description = "A living mountain full of colors...",
          type = "html",
          webViewSource = ThemeManager.DefaultMountainHtml(),
          isLocal = true
        },
        new Banner()
        {
          name = "World",
          id = "SCIE",
          description = "A map of the world, with Asia as the center. The banner and symbol of SCIE.",
          BannerImg = ImageSource.FromResource("SCIEToday.Images.Banner.SCIE.png", typeof (BannerCustomizationViewModel).GetTypeInfo().Assembly),
          type = "img",
          isLocal = true
        },
        new Banner()
        {
          name = "Orbit",
          id = "Shape1",
          description = "",
          BannerImg = ImageSource.FromResource("SCIEToday.Images.Banner.Shape1.png", typeof (BannerCustomizationViewModel).GetTypeInfo().Assembly),
          type = "img",
          isLocal = true
        },
        new Banner()
        {
          name = "Clouds",
          id = "Shape2",
          description = "",
          BannerImg = ImageSource.FromResource("SCIEToday.Images.Banner.Shape2.png", typeof (BannerCustomizationViewModel).GetTypeInfo().Assembly),
          type = "img",
          isLocal = true
        },
        new Banner()
        {
          name = "Waves",
          id = "Shape3",
          description = "",
          BannerImg = ImageSource.FromResource("SCIEToday.Images.Banner.Shape3.png", typeof (BannerCustomizationViewModel).GetTypeInfo().Assembly),
          type = "img",
          isLocal = true
        },
        new Banner()
        {
          name = "House",
          id = "HouseClassic",
          description = "Designed By Regina Ru",
          BannerImg = ImageSource.FromResource("SCIEToday.Images.Banner." + MainProgram.Profile.House + "Classic.png", typeof (BannerCustomizationViewModel).GetTypeInfo().Assembly),
          type = "house",
          isLocal = true
        }
      };
    }

    public static async Task SetBanner(Banner banner)
    {
      Preferences.Set("Banner", banner.id);
      Preferences.Set("BannerIsLocal", banner.isLocal);
      Preferences.Set("BannerJson", JsonConvert.SerializeObject((object) banner));
      Preferences.Set("BannerVersion", banner.version);
      if (!banner.isLocal)
      {
        if (banner.type == "html")
          await Filewrite.saveDataByKeyTask("BannerHtml", await (await new HttpClient().GetAsync(banner.link)).Content.ReadAsStringAsync());
        else if (banner.type == "img")
          ImageService.SaveToDisk("BannerImg", await ImageService.DownloadImage(banner.link));
      }
      MainProgram.NotifyBannerChange();
    }

    public static WebViewSource GetBannerWebviewSource(string html)
    {
      HtmlWebViewSource bannerWebviewSource = new HtmlWebViewSource();
      bannerWebviewSource.BaseUrl = DependencyService.Get<IBaseUrl>((DependencyFetchTarget) 0).Get();
      html = html.Replace("spawnGifts(1);", string.Format("spawnGifts({0});", (object) MainProgram.christmasGiftCount));
      bannerWebviewSource.Html = html;
      return (WebViewSource) bannerWebviewSource;
    }
  }
}
