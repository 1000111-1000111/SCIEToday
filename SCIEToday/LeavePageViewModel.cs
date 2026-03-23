// Decompiled with JetBrains decompiler
// Type: SCIEToday.LeavePageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class LeavePageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<Leave> _leave = new ObservableCollection<Leave>();
    private string _primaryHouseColor = "#000000";

    public LeavePageViewModel()
    {
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.RefreshData();
    }

    public async void RefreshData()
    {
      LeavePageViewModel leavePageViewModel = this;
      List<Leave> leave = await CMS.GetLeave();
      leavePageViewModel.leave = new ObservableCollection<Leave>(leave);
      leavePageViewModel.completeLoading();
    }

    public ObservableCollection<Leave> leave
    {
      get => this._leave;
      set => this.SetProperty<ObservableCollection<Leave>>(ref this._leave, value, nameof (leave));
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
