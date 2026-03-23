// Decompiled with JetBrains decompiler
// Type: SCIEToday.Modules.CapabilityLeave
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.Reflection;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday.Modules
{
  public class CapabilityLeave : ModuleBase
  {
    public CapabilityLeave()
    {
      this.Title = "CMS Leave";
      this.Icon = ImageSource.FromResource("SCIEToday.Images.Home.Leave.png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
      this.Icon2 = ImageSource.FromResource("SCIEToday.Images.Home.Leave2.png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
    }

    public override void OnTap()
    {
      base.OnTap();
      ((NavigableElement) this.viewModel.homepage).Navigation.PushModalAsync((Page) new NavigationPage((Page) new MailLeave()), true);
    }
  }
}
