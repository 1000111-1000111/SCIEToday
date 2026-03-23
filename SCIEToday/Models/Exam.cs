// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Exam
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;
using System.Globalization;

#nullable disable
namespace SCIEToday.Models
{
  public class Exam
  {
    [JsonIgnore]
    private CultureInfo culture = new CultureInfo("en-US");

    public string Code { get; set; }

    public string Subject { get; set; }

    public string Date { get; set; }

    public string Time { get; set; }

    public string Room { get; set; }

    public string SeatNo { get; set; }

    [JsonIgnore]
    public DateTime parsedDatetime
    {
      get
      {
        DateTime result1;
        if (!DateTime.TryParse(this.Date.Split(' ', StringSplitOptions.None)[4], out result1))
          return DateTime.Today.AddYears(-10);
        TimeSpan result2;
        if (TimeSpan.TryParse(this.Time.Split("-", StringSplitOptions.None)[0], out result2))
          result1 += result2;
        return result1;
      }
      set
      {
      }
    }

    [JsonIgnore]
    public DateTime parsedEndDatetime
    {
      get
      {
        DateTime result1;
        if (!DateTime.TryParse(this.Date.Split(' ', StringSplitOptions.None)[4], out result1))
          return DateTime.Today.AddYears(-10);
        TimeSpan result2;
        if (TimeSpan.TryParse(this.Time.Split("-", StringSplitOptions.None)[1], out result2))
          result1 += result2;
        return result1;
      }
      set
      {
      }
    }

    [JsonIgnore]
    public string parsedDay
    {
      get
      {
        string s = this.Date.Split(' ', StringSplitOptions.None)[4];
        DateTime result;
        return DateTime.TryParse(s, out result) ? result.ToString("ddd dd MMM", (IFormatProvider) this.culture) : s;
      }
      set
      {
      }
    }

    [JsonIgnore]
    public string daysRemaining
    {
      get => this.daysRemainingFrom(DateTime.Now);
      set
      {
      }
    }

    private bool isOne(int k) => k == 1 || k == -1;

    public string daysRemainingFrom(DateTime fromDate)
    {
      DateTime parsedDatetime = this.parsedDatetime;
      if (parsedDatetime.Year - DateTime.Now.Year < 0)
        return "No date";
      DateTime dateTime = fromDate;
      int days = (parsedDatetime.Date - dateTime.Date).Days;
      if (days == 1)
        return "Tommorrow";
      if (days > 1)
        return string.Format("{0} Days", (object) days);
      switch (days)
      {
        case -1:
          return "Yesterday";
        case 0:
          TimeSpan timeSpan = parsedDatetime - dateTime;
          if ((int) timeSpan.TotalHours != 0)
          {
            int totalHours = (int) timeSpan.TotalHours;
            return totalHours >= 0 ? (this.isOne(totalHours) ? string.Format("{0} Hour", (object) totalHours) : string.Format("{0} Hours", (object) totalHours)) : (this.isOne(-totalHours) ? string.Format("{0} Hour Ago", (object) -totalHours) : string.Format("{0} Hours Ago", (object) -totalHours));
          }
          int totalMinutes = (int) timeSpan.TotalMinutes;
          return totalMinutes >= 0 ? (this.isOne(totalMinutes) ? string.Format("{0} Minute", (object) totalMinutes) : string.Format("{0} Minutes", (object) totalMinutes)) : (this.isOne(-totalMinutes) ? string.Format("{0} Minute Ago", (object) -totalMinutes) : string.Format("{0} Minutes Ago", (object) -totalMinutes));
        default:
          return days < 0 ? string.Format("{0} Days ago", (object) -days) : "No date";
      }
    }

    [JsonIgnore]
    public string parsedDate
    {
      get
      {
        string s = this.Date.Split(' ', StringSplitOptions.None)[4];
        DateTime result;
        return DateTime.TryParse(s, out result) ? result.ToString("yyyy-M-d", (IFormatProvider) this.culture) : s;
      }
      set
      {
      }
    }
  }
}
