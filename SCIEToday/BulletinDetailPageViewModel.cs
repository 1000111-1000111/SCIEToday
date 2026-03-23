// Decompiled with JetBrains decompiler
// Type: SCIEToday.BulletinDetailPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class BulletinDetailPageViewModel : HTMLContentViewModel
  {
    private 
    #nullable disable
    string href;
    private WebView webview;
    private string _title = "";
    private string _content = "";

    public BulletinDetailPageViewModel(string _href, WebView _webview)
    {
      this.Content = this.GetOvverideRes("");
      this.href = _href;
      this.webview = _webview;
      this.Initialize();
    }

    public async void Initialize()
    {
      BulletinDetailPageViewModel detailPageViewModel = this;
      string bulletinContent = await CMS.GetBulletinContent(detailPageViewModel.href);
      if (bulletinContent == null)
        return;
      string ovverideRes = detailPageViewModel.GetOvverideRes(bulletinContent);
      detailPageViewModel.Content = ovverideRes;
      detailPageViewModel.title = "Bulletin";
    }

    public string title
    {
      get => this._title;
      set => this.SetProperty<string>(ref this._title, value, nameof (title));
    }

    public string Content
    {
      get => this._content;
      set => this.SetProperty<string>(ref this._content, value, nameof (Content));
    }
  }
}
