// Decompiled with JetBrains decompiler
// Type: SCIEToday.MyInfoViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class MyInfoViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ProfileInfo _info = new ProfileInfo();
    private string _primaryHouseColor = "#000000";

    public MyInfoViewModel()
    {
      this.RefreshData();
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
    }

    public async void RefreshData()
    {
      MyInfoViewModel myInfoViewModel = this;
      ProfileInfo userInfo = await CMS.GetUserInfo();
      myInfoViewModel.info = userInfo;
      myInfoViewModel.completeLoading();
    }

    public ProfileInfo info
    {
      get => this._info;
      set => this.SetProperty<ProfileInfo>(ref this._info, value, nameof (info));
    }

    public string primaryHouseColor
    {
      get => this._primaryHouseColor;
      set
      {
        this.SetProperty<string>(ref this._primaryHouseColor, value, nameof (primaryHouseColor));
      }
    }
  }
}
