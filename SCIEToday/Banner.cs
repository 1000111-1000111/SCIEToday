// Decompiled with JetBrains decompiler
// Type: SCIEToday.Banner
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class Banner : INotifyPropertyChanged
  {
    [JsonIgnore]
    private 
    #nullable disable
    ImageSource _BannerImg;

    public event PropertyChangedEventHandler PropertyChanged;

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public string id { get; set; }

    public string name { get; set; }

    public string description { get; set; }

    public string type { get; set; }

    public string version { get; set; }

    public string link { get; set; }

    public bool isLocal { get; set; }

    [JsonIgnore]
    public bool enableWeb
    {
      get => this.type != "img" && this.type != "house";
      set
      {
      }
    }

    [JsonIgnore]
    public bool enableImg
    {
      get => this.type == "img" || this.type == "house";
      set
      {
      }
    }

    [JsonIgnore]
    public Color primaryColor
    {
      get => MainProgram.housePrimaryColor();
      set
      {
      }
    }

    [JsonIgnore]
    public Color secondaryColor
    {
      get => MainProgram.houseSecondaryColor();
      set
      {
      }
    }

    [JsonIgnore]
    public bool canSelect { get; set; }

    [JsonIgnore]
    public int selected { get; set; }

    [JsonIgnore]
    public WebViewSource webViewSource { get; set; }

    [JsonIgnore]
    public ImageSource BannerImg
    {
      set
      {
        if (this._BannerImg == value)
          return;
        this._BannerImg = value;
        this.NotifyPropertyChanged(nameof (BannerImg));
      }
      get => this._BannerImg;
    }
  }
}
