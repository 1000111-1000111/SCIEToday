// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Bulletin
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;

#nullable disable
namespace SCIEToday.Models
{
  public class Bulletin
  {
    public string Applicant { get; set; }

    public string Subject { get; set; }

    public string Category { get; set; }

    public string InformTime { get; set; }

    public string CreateTime { get; set; }

    public string Ref { get; set; }

    public string GetRefCode()
    {
      string[] strArray = this.Ref.Split('/', StringSplitOptions.None);
      return strArray[strArray.Length - 2];
    }

    [JsonIgnore]
    public DateTime parsedCreateTime
    {
      get
      {
        string createTime = this.CreateTime;
        DateTime result;
        return createTime.Length >= 2 && DateTime.TryParse(createTime, out result) ? result : DateTime.Today.AddYears(-10);
      }
      set
      {
      }
    }
  }
}
