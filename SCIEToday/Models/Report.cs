// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Report
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;

#nullable disable
namespace SCIEToday.Models
{
  public class Report
  {
    public string YearRange { get; set; }

    public string Title { get; set; }

    public string Ref { get; set; }

    public string TestDay { get; set; }

    [JsonIgnore]
    public DateTime parseTime
    {
      get
      {
        string testDay = this.TestDay;
        DateTime result;
        return testDay.Length >= 2 && DateTime.TryParse(testDay, out result) ? result : DateTime.Today.AddYears(-10);
      }
      set
      {
      }
    }
  }
}
