// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Homework
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

#nullable enable
namespace SCIEToday.Models
{
  public class Homework : INotifyPropertyChanged
  {
    public event 
    #nullable disable
    PropertyChangedEventHandler PropertyChanged;

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public string course { get; set; }

    public string teacher { get; set; }

    public string addtime { get; set; }

    public string desc { get; set; }

    public string due { get; set; }

    public string pageID { get; set; }

    public string homeworkID { get; set; }

    [JsonIgnore]
    public string daysRemaining
    {
      get
      {
        DateTime result;
        if (!DateTime.TryParse(this.due, out result))
          return "No Duedate";
        int days = (result.Date - DateTime.Now.Date).Days;
        if (days == 1)
          return "Due Tomorrow";
        if (days > 1)
          return string.Format("Due in {0} days", (object) days);
        if (days == 0)
          return "Due Today";
        if (days == -1)
          return "Due Yesterday";
        return days < 0 ? string.Format("{0} Days Overdue", (object) -days) : "No Duedate";
      }
      set
      {
      }
    }

    public string dueDay(DateTime fromDate)
    {
      DateTime result;
      if (!DateTime.TryParse(this.due, out result))
        return "Due";
      int days = (result.Date - fromDate.Date).Days;
      if (days == 1)
        return "Due Tomorrow";
      if (days > 1)
        return string.Format("Due in {0} days", (object) days);
      if (days == 0)
        return "Due Today";
      if (days == -1)
        return "Due Yesterday";
      return days < 0 ? string.Format("Overdue for {0} Days", (object) -days) : "Due";
    }

    public string daysRemainingFrom(DateTime fromDate)
    {
      DateTime result;
      if (!DateTime.TryParse(this.due, out result))
        return "No Duedate";
      int days = (result.Date - fromDate.Date).Days;
      if (days == 1)
        return "Due Tomorrow";
      if (days > 1)
        return string.Format("Due in {0} days", (object) days);
      if (days == 0)
        return "Due Today";
      if (days == -1)
        return "Due Yesterday";
      return days < 0 ? string.Format("{0} Days Overdue", (object) -days) : "No Duedate";
    }

    [JsonIgnore]
    public DateTime parsedDatetime
    {
      get
      {
        DateTime result;
        return DateTime.TryParse(this.due, out result) ? result : DateTime.Today.AddYears(-10);
      }
      set
      {
      }
    }

    [JsonIgnore]
    public bool isRefreshing { get; set; }

    [JsonIgnore]
    public bool isChecked { get; set; }
  }
}
