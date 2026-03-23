// Decompiled with JetBrains decompiler
// Type: SCIEToday.AttendancePageViewModel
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
  public class AttendancePageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<AttendanceRecord> _attendance = new ObservableCollection<AttendanceRecord>();
    private string _primaryHouseColor = "#000000";

    public AttendancePageViewModel()
    {
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.RefreshData();
    }

    public async void RefreshData()
    {
      AttendancePageViewModel attendancePageViewModel1 = this;
      List<AttendanceRecord> attendance = await CMS.GetAttendance();
      attendancePageViewModel1.attendance = new ObservableCollection<AttendanceRecord>(attendance);
      AttendancePageViewModel attendancePageViewModel2 = attendancePageViewModel1;
      Color color = MainProgram.housePrimaryColor();
      string hex = ((Color) ref color).ToHex();
      attendancePageViewModel2.primaryHouseColor = hex;
      attendancePageViewModel1.completeLoading();
    }

    public ObservableCollection<AttendanceRecord> attendance
    {
      get => this._attendance;
      set
      {
        this.SetProperty<ObservableCollection<AttendanceRecord>>(ref this._attendance, value, nameof (attendance));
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
