// Decompiled with JetBrains decompiler
// Type: SCIEToday.SettingsPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.ComponentModel;
using Xamarin.Essentials;

#nullable disable
namespace SCIEToday
{
  public class SettingsPageViewModel : BasePageViewModel, INotifyPropertyChanged
  {
    private bool _snowfallToggle = Preferences.Get("EnableSnowfall", true);
    private bool _scoreRing = true;
    private bool _surpriseToggle = true;
    private bool _dynamicBanner;

    public SettingsPageViewModel()
    {
      this.scoreRing = Preferences.Get("EnableScoreRing", true);
      this._surpriseToggle = Preferences.Get("EnableSurprises", true);
      this.surpriseToggle = this._surpriseToggle;
      this._dynamicBanner = Preferences.Get("DynamicBanner", true);
      this.dynamicBanner = this._dynamicBanner;
    }

    public bool snowfallToggle
    {
      get => this._snowfallToggle;
      set
      {
        if (this._snowfallToggle != value)
        {
          Preferences.Set("EnableSnowfall", value);
          if (!value && MainProgram.snowfallPage != null)
          {
            MainProgram.snowfallPage.Close();
            MainProgram.snowfallPage = (SnowfallPopup) null;
          }
        }
        this.SetProperty<bool>(ref this._snowfallToggle, value, nameof (snowfallToggle));
      }
    }

    public bool scoreRing
    {
      get => this._scoreRing;
      set => this.SetProperty<bool>(ref this._scoreRing, value, nameof (scoreRing));
    }

    public bool surpriseToggle
    {
      get => this._surpriseToggle;
      set
      {
        if (this._surpriseToggle != value)
          Preferences.Set("EnableSurprises", value);
        this.SetProperty<bool>(ref this._surpriseToggle, value, nameof (surpriseToggle));
      }
    }

    public bool dynamicBanner
    {
      get => this._dynamicBanner;
      set
      {
        if (this._dynamicBanner != value)
        {
          Preferences.Set("DynamicBanner", value);
          MainProgram.NotifyThemeRefresh();
        }
        this.SetProperty<bool>(ref this._dynamicBanner, value, nameof (dynamicBanner));
      }
    }

    public void ToggleRing() => Preferences.Set("EnableScoreRing", this.scoreRing);
  }
}
