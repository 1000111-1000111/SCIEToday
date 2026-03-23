// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Notice
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;

#nullable disable
namespace SCIEToday.Models
{
  public class Notice
  {
    public string Title { get; set; }

    public string Time { get; set; }

    public string Ref { get; set; }

    [JsonIgnore]
    public DateTime parseTime
    {
      get
      {
        string[] strArray = this.Time.Split('/', StringSplitOptions.None);
        string s = strArray[0] + "-" + strArray[1] + "-" + strArray[2];
        DateTime result;
        return s.Length >= 2 && DateTime.TryParse(s, out result) ? result : DateTime.Today.AddYears(-10);
      }
      set
      {
      }
    }
  }
}
