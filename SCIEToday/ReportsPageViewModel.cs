// Decompiled with JetBrains decompiler
// Type: SCIEToday.ReportsPageViewModel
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
  public class ReportsPageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<Report> _reports = new ObservableCollection<Report>();
    private string _primaryHouseColor = "#000000";
    public ReportsPage Page;

    public ICommand TapCommand { private set; get; }

    public ReportsPageViewModel(ReportsPage page)
    {
      this.Page = page;
      this.TapCommand = (ICommand) this.selectReport;
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.GetData();
    }

    private async void GetData()
    {
      ReportsPageViewModel reportsPageViewModel = this;
      List<Report> reportList = await CMS.GetReportList();
      reportsPageViewModel.reports = new ObservableCollection<Report>(reportList);
      reportsPageViewModel.completeLoading();
    }

    public ObservableCollection<Report> reports
    {
      get => this._reports;
      set
      {
        this.SetProperty<ObservableCollection<Report>>(ref this._reports, value, nameof (reports));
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

    public Command selectReport
    {
      get
      {
        return new Command((Action<object>) (val =>
        {
          string title = "Report";
          foreach (Report report in (Collection<Report>) this.reports)
          {
            if (report.Ref == val.ToString())
            {
              title = report.Title;
              break;
            }
          }
          ((NavigableElement) this.Page).Navigation.PushAsync((Xamarin.Forms.Page) new ReportPage(val.ToString(), title), true);
        }));
      }
    }
  }
}
