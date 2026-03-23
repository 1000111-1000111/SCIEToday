// Decompiled with JetBrains decompiler
// Type: SCIEToday.TimetablePageBaseViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class TimetablePageBaseViewModel : BasePageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<Session> _sessions = new ObservableCollection<Session>();
    private ObservableCollection<TimetableDate> _Dates = new ObservableCollection<TimetableDate>();
    public TimetablePage page;
    public int dayIndex;

    public ObservableCollection<Session> sessions
    {
      get => this._sessions;
      set
      {
        this.SetProperty<ObservableCollection<Session>>(ref this._sessions, value, nameof (sessions));
      }
    }

    public ObservableCollection<TimetableDate> Dates
    {
      get => this._Dates;
      set
      {
        this.SetProperty<ObservableCollection<TimetableDate>>(ref this._Dates, value, nameof (Dates));
      }
    }

    public TimetablePageBaseViewModel()
    {
    }

    public TimetablePageBaseViewModel(TimetablePage _page)
    {
      this.page = _page;
      this.Initialize();
      MainProgram.ThemeRefresh += new MainProgram.EventHandler(this.ThemeRefresh);
    }

    public virtual async void Initialize()
    {
      this.Dates.Add(new TimetableDate()
      {
        displayName = "Mon",
        index = 0
      });
      this.Dates.Add(new TimetableDate()
      {
        displayName = "Tue",
        index = 1
      });
      this.Dates.Add(new TimetableDate()
      {
        displayName = "Wed",
        index = 2
      });
      this.Dates.Add(new TimetableDate()
      {
        displayName = "Thu",
        index = 3
      });
      this.Dates.Add(new TimetableDate()
      {
        displayName = "Fri",
        index = 4
      });
    }

    public virtual async void UpdateTimetable(int index)
    {
      if (MainProgram.ProcessedTimetableDay.Count <= index)
        return;
      this.sessions = new ObservableCollection<Session>(MainProgram.ProcessedTimetableDay[index].allSession.ToList<Session>());
    }

    public void ThemeRefresh()
    {
      this.sessions = new ObservableCollection<Session>((IEnumerable<Session>) this.sessions);
    }

    public virtual void SelectDay(int _dayIndex)
    {
      this.dayIndex = _dayIndex;
      if (MainProgram.ProcessedTimetableDay == null)
        return;
      this.UpdateTimetable(_dayIndex);
      Device.InvokeOnMainThreadAsync((Action) (() => this.page.SelectDayUI(_dayIndex)));
    }
  }
}
