// Decompiled with JetBrains decompiler
// Type: SCIEToday.ECAAttendanceDetailPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday
{
  public class ECAAttendanceDetailPageViewModel : BasePageViewModel
  {
    private ObservableCollection<ECAAttendance> _attendance = new ObservableCollection<ECAAttendance>();
    private string _primaryHouseColor = "#000000";

    public ECAAttendanceDetailPageViewModel(List<ECAAttendance> attendances)
    {
      this.attendance = new ObservableCollection<ECAAttendance>(attendances);
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
    }

    public ObservableCollection<ECAAttendance> attendance
    {
      get => this._attendance;
      set
      {
        this.SetProperty<ObservableCollection<ECAAttendance>>(ref this._attendance, value, nameof (attendance));
      }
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
