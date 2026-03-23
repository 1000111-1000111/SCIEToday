// Decompiled with JetBrains decompiler
// Type: SCIEToday.CalendarPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Plugin.Calendar.Models;

#nullable enable
namespace SCIEToday
{
  public class CalendarPageViewModel : BasePageViewModel, INotifyPropertyChanged
  {
    private int _month = DateTime.Today.Month;
    public int _year = DateTime.Today.Year;
    private DateTime _selectedDate = DateTime.Today;
    private DateTime _minimumDate = new DateTime(2019, 4, 29);
    private DateTime _maximumDate = DateTime.Today.AddMonths(5);

    public 
    #nullable disable
    ICommand TodayCommand
    {
      get
      {
        return (ICommand) new Command((Action) (() =>
        {
          this.Year = DateTime.Today.Year;
          this.Month = DateTime.Today.Month;
        }));
      }
    }

    public ICommand EventSelectedCommand
    {
      get
      {
        return (ICommand) new Command((Action<object>) (async item => await this.ExecuteEventSelectedCommand(item)));
      }
    }

    public CalendarPageViewModel()
    {
      this.Events = new EventCollection();
      this.RefreshCalendar();
    }

    public void RefreshCalendar()
    {
      this.Events.Clear();
      this.TimeChanged();
    }

    public EventCollection Events { get; }

    public int Month
    {
      get => this._month;
      set
      {
        this.SetProperty<int>(ref this._month, value, nameof (Month));
        this.MonthChange(value);
      }
    }

    public void MonthChange(int month) => this.TimeChanged();

    public void YearChange(int year) => this.TimeChanged();

    public async void TimeChanged()
    {
      List<CalendarEvent> calendar = await CMS.GetCalendar(this._selectedDate);
      this.Events.Clear();
      this.Events[this.SelectedDate] = (ICollection) calendar;
    }

    public int Year
    {
      get => this._year;
      set
      {
        this.SetProperty<int>(ref this._year, value, nameof (Year));
        this.YearChange(value);
      }
    }

    public DateTime SelectedDate
    {
      get => this._selectedDate;
      set
      {
        this.SetProperty<DateTime>(ref this._selectedDate, value, nameof (SelectedDate));
        this.TimeChanged();
      }
    }

    public DateTime MinimumDate
    {
      get => this._minimumDate;
      set => this.SetProperty<DateTime>(ref this._minimumDate, value, nameof (MinimumDate));
    }

    public DateTime MaximumDate
    {
      get => this._maximumDate;
      set => this.SetProperty<DateTime>(ref this._maximumDate, value, nameof (MaximumDate));
    }

    private async Task ExecuteEventSelectedCommand(object item)
    {
    }
  }
}
