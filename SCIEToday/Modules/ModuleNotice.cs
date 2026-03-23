// Decompiled with JetBrains decompiler
// Type: SCIEToday.Modules.ModuleNotice
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.Reflection;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday.Modules
{
  public class ModuleNotice : ModuleBase
  {
    public ModuleNotice()
    {
      this.Title = "Notice";
      this.Icon = ImageSource.FromResource("SCIEToday.Images.Home.Notice.png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
      this.Icon2 = ImageSource.FromResource("SCIEToday.Images.Home.Notice2.png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
    }

    public override void OnTap()
    {
      base.OnTap();
      ((NavigableElement) this.viewModel.homepage).Navigation.PushAsync((Page) new NoticePage(), true);
    }
  }
}
