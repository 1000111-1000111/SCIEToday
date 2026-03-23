// Decompiled with JetBrains decompiler
// Type: SCIEToday.BannerCustomizationViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using P42.Utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using Xamarin.Essentials;

#nullable enable
namespace SCIEToday
{
  public class BannerCustomizationViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<Banner> _banners = new ObservableCollection<Banner>();
    public BannerCustomizationPage page;

    public ObservableCollection<Banner> Banners
    {
      get => this._banners;
      set
      {
        this.SetProperty<ObservableCollection<Banner>>(ref this._banners, value, nameof (Banners));
      }
    }

    public BannerCustomizationViewModel(BannerCustomizationPage _page)
    {
      this.page = _page;
      this.Initialize();
    }

    public async void Initialize()
    {
      BannerCustomizationViewModel customizationViewModel = this;
      try
      {
        ObservableCollection<Banner> banners = new ObservableCollection<Banner>(ThemeManager.DefaultLocalBanners());
        List<Banner> webBanners = await HttpManager.GetUserBanners(MainProgram.Profile.Number);
        foreach (Banner banner in webBanners)
        {
          Version version1 = new Version(Preferences.Get(banner.id + "_version", "0.0.1"));
          Version version2 = new Version(banner.version);
          if (banner.type == "html")
          {
            string html;
            if (version2 != version1)
            {
              html = await (await new HttpClient().GetAsync(banner.link)).Content.ReadAsStringAsync();
              await Filewrite.saveDataByKeyTask("banner_html_" + banner.id, html);
            }
            else
              html = await Filewrite.loadDataByKey("banner_html_" + banner.id);
            banner.webViewSource = ThemeManager.GetBannerWebviewSource(ThemeManager.ProcessHtmlFile(html));
            html = (string) null;
          }
          else if (banner.type == "img")
          {
            if (version2 != version1)
            {
              byte[] imageAsBase64String = await ImageService.DownloadImage(banner.link);
              ImageService.SaveToDisk("banner_image_" + banner.id, imageAsBase64String);
            }
            banner.BannerImg = ImageService.GetFromDisk("banner_image_" + banner.id);
          }
          Preferences.Set(banner.id + "_version", banner.version);
        }
        ICollectionExtensions.AddRange<Banner>((ICollection<Banner>) banners, (IEnumerable<Banner>) webBanners);
        customizationViewModel.Banners = banners;
        customizationViewModel.UpdateBanners();
        customizationViewModel.completeLoading();
        banners = (ObservableCollection<Banner>) null;
        webBanners = (List<Banner>) null;
      }
      catch (Exception ex)
      {
        Console.WriteLine("BANNER ERROR " + ex?.ToString());
        Diagnostics.ReportError(ex);
        customizationViewModel.completeLoading();
      }
    }

    public void UpdateBanners()
    {
      string str = Preferences.Get("Banner", "Mountains");
      List<Banner> list = new List<Banner>();
      foreach (Banner banner in (Collection<Banner>) this.Banners)
      {
        if (banner.id == str)
        {
          banner.canSelect = false;
          banner.selected = 4;
        }
        else
          banner.selected = 0;
        list.Add(banner);
      }
      this.Banners = new ObservableCollection<Banner>(list);
    }
  }
}
