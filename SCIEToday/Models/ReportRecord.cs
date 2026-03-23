// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.ReportRecord
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;

#nullable disable
namespace SCIEToday.Models
{
  public class ReportRecord
  {
    public string Subject { get; set; }

    public string Grade { get; set; }

    public string Teacher { get; set; }

    public string Comment { get; set; }

    public string Level { get; set; }

    public string Score { get; set; }

    public string AverageScore { get; set; }

    [JsonIgnore]
    public bool isTeacher
    {
      get => this.Teacher != "" || this.Teacher != null;
      set
      {
      }
    }
  }
}
