// Decompiled with JetBrains decompiler
// Type: SCIEToday.ReportPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System.Collections.ObjectModel;
using Xamarin.CommunityToolkit.UI.Views;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class ReportPageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    WebViewSource _webSource = (WebViewSource) new HtmlWebViewSource();
    private ObservableCollection<ReportRecord> _reports = new ObservableCollection<ReportRecord>();

    public ReportPageViewModel(string href) => this.GetData(href);

    private async void GetData(string href)
    {
      ReportPageViewModel reportPageViewModel = this;
      ReportRecords report = await CMS.GetReport(href);
      if (report.CanParse)
      {
        reportPageViewModel.reports = new ObservableCollection<ReportRecord>(report.Records);
        reportPageViewModel.completeLoading();
      }
      else
      {
        UrlWebViewSource urlWebViewSource = new UrlWebViewSource()
        {
          Url = "https://www.alevel.com.cn" + href
        };
        reportPageViewModel.webSource = (WebViewSource) urlWebViewSource;
        reportPageViewModel.customState((LayoutState) 3);
      }
    }

    public WebViewSource webSource
    {
      get => this._webSource;
      set => this.SetProperty<WebViewSource>(ref this._webSource, value, nameof (webSource));
    }

    public ObservableCollection<ReportRecord> reports
    {
      get => this._reports;
      set
      {
        this.SetProperty<ObservableCollection<ReportRecord>>(ref this._reports, value, nameof (reports));
      }
    }
  }
}
