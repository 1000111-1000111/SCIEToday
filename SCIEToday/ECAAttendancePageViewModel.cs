// Decompiled with JetBrains decompiler
// Type: SCIEToday.ECAAttendancePageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class ECAAttendancePageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ECAAttendancePage page;
    private ObservableCollection<ECA> _eca = new ObservableCollection<ECA>();
    private string _primaryHouseColor = "#000000";

    public ICommand TapCommand { private set; get; }

    public ECAAttendancePageViewModel(ECAAttendancePage _page)
    {
      this.RefreshData();
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.TapCommand = (ICommand) this.selectECA;
      this.page = _page;
    }

    public ObservableCollection<ECA> eca
    {
      get => this._eca;
      set => this.SetProperty<ObservableCollection<ECA>>(ref this._eca, value, nameof (eca));
    }

    public async void RefreshData()
    {
      ECAAttendancePageViewModel attendancePageViewModel = this;
      List<ECA> ecaAttendance = await CMS.GetECAAttendance();
      attendancePageViewModel.eca = new ObservableCollection<ECA>(ecaAttendance);
      attendancePageViewModel.completeLoading();
    }

    public string primaryHouseColor
    {
      get => this._primaryHouseColor;
      set
      {
        this.SetProperty<string>(ref this._primaryHouseColor, value, nameof (primaryHouseColor));
      }
    }

    public Command selectECA
    {
      get
      {
        return new Command((Action<object>) (val =>
        {
          foreach (ECA eca in (Collection<ECA>) this.eca)
          {
            if (eca.name == val.ToString())
              ((NavigableElement) this.page).Navigation.PushAsync((Page) new ECAAttendanceDetailPage(eca.attendance), true);
          }
        }));
      }
    }
  }
}
