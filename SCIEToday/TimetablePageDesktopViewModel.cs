// Decompiled with JetBrains decompiler
// Type: SCIEToday.TimetablePageDesktopViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

#nullable enable
namespace SCIEToday
{
  public class TimetablePageDesktopViewModel : TimetablePageBaseViewModel
  {
    private 
    #nullable disable
    ObservableCollection<List<Session>> _timetable = new ObservableCollection<List<Session>>();
    private ObservableCollection<TimetableDesktopDay> _days = new ObservableCollection<TimetableDesktopDay>();

    public ObservableCollection<List<Session>> timetable
    {
      get => this._timetable;
      set
      {
        this.SetProperty<ObservableCollection<List<Session>>>(ref this._timetable, value, nameof (timetable));
      }
    }

    public ObservableCollection<TimetableDesktopDay> days
    {
      get => this._days;
      set
      {
        this.SetProperty<ObservableCollection<TimetableDesktopDay>>(ref this._days, value, nameof (days));
      }
    }

    public TimetablePageDesktopViewModel()
    {
      MainProgram.TimetableRefresh += new MainProgram.EventHandler(this.RefreshData);
    }

    public async void RefreshData()
    {
      if (MainProgram.ProcessedTimetableDay.Count < 5)
        return;
      List<List<Session>> list1 = new List<List<Session>>();
      for (int key = 0; key < 5; ++key)
      {
        List<Session> list2 = MainProgram.ProcessedTimetableDay[key].allSession.ToList<Session>();
        list1.Add(list2);
      }
      this.timetable = new ObservableCollection<List<Session>>(list1);
      List<TimetableDesktopDay> list3 = new List<TimetableDesktopDay>();
      DateTime dateTime = DateTime.Now;
      int num = (7 + (int) (dateTime.DayOfWeek - 1)) % 7;
      dateTime = DateTime.Now;
      dateTime = dateTime.AddDays((double) (-1 * num));
      DateTime date = dateTime.Date;
      list3.Add(new TimetableDesktopDay()
      {
        day = "Monday",
        date = date.ToString("MMMM dd")
      });
      List<TimetableDesktopDay> timetableDesktopDayList1 = list3;
      TimetableDesktopDay timetableDesktopDay1 = new TimetableDesktopDay();
      timetableDesktopDay1.day = "Tuesday";
      dateTime = date.AddDays(1.0);
      timetableDesktopDay1.date = dateTime.ToString("MMMM dd");
      timetableDesktopDayList1.Add(timetableDesktopDay1);
      List<TimetableDesktopDay> timetableDesktopDayList2 = list3;
      TimetableDesktopDay timetableDesktopDay2 = new TimetableDesktopDay();
      timetableDesktopDay2.day = "Wednesday";
      dateTime = date.AddDays(2.0);
      timetableDesktopDay2.date = dateTime.ToString("MMMM dd");
      timetableDesktopDayList2.Add(timetableDesktopDay2);
      List<TimetableDesktopDay> timetableDesktopDayList3 = list3;
      TimetableDesktopDay timetableDesktopDay3 = new TimetableDesktopDay();
      timetableDesktopDay3.day = "Thursday";
      dateTime = date.AddDays(3.0);
      timetableDesktopDay3.date = dateTime.ToString("MMMM dd");
      timetableDesktopDayList3.Add(timetableDesktopDay3);
      List<TimetableDesktopDay> timetableDesktopDayList4 = list3;
      TimetableDesktopDay timetableDesktopDay4 = new TimetableDesktopDay();
      timetableDesktopDay4.day = "Friday";
      dateTime = date.AddDays(4.0);
      timetableDesktopDay4.date = dateTime.ToString("MMMM dd");
      timetableDesktopDayList4.Add(timetableDesktopDay4);
      this.days = new ObservableCollection<TimetableDesktopDay>(list3);
    }
  }
}
