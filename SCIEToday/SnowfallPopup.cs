// Decompiled with JetBrains decompiler
// Type: SCIEToday.SnowfallPopup
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Rg.Plugins.Popup.Extensions;
using Rg.Plugins.Popup.Pages;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

#nullable disable
namespace SCIEToday
{
  [XamlCompilation]
  [XamlFilePath("SnowfallPopup.xaml")]
  public class SnowfallPopup : PopupPage
  {
    public async void Close()
    {
      SnowfallPopup snowfallPopup = this;
      await NavigationExtension.RemovePopupPageAsync(((NavigableElement) snowfallPopup).Navigation, (PopupPage) snowfallPopup, true);
    }
  }
}
