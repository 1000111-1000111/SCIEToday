// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Activity
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;

#nullable disable
namespace SCIEToday.Models
{
  public class Activity
  {
    public string Date { get; set; }

    public string Type { get; set; }

    public string Kind { get; set; }

    public string Teacher { get; set; }

    public string Recorder { get; set; }

    public string Count { get; set; }

    public string Timespan { get; set; }

    public string Remark { get; set; }

    [JsonIgnore]
    public DateTime parseTime
    {
      get
      {
        string date = this.Date;
        DateTime result;
        return date.Length >= 2 && DateTime.TryParse(date, out result) ? result : DateTime.Today.AddYears(-10);
      }
      set
      {
      }
    }
  }
}
