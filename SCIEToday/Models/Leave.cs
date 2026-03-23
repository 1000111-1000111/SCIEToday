// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Leave
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.Globalization;

#nullable disable
namespace SCIEToday.Models
{
  public class Leave
  {
    private CultureInfo culture = new CultureInfo("en-US");

    public string fromdate { get; set; }

    public string todate { get; set; }

    public string applicationdate { get; set; }

    public string duration { get; set; }

    public string state { get; set; }

    public string parsedfromdate
    {
      get
      {
        string s = this.fromdate.Substring(0, 10) + " " + this.fromdate.Substring(10);
        DateTime result;
        return DateTime.TryParse(s, out result) ? result.ToString("M-d H:mm", (IFormatProvider) this.culture) : s;
      }
      set
      {
      }
    }

    public string parsedtodate
    {
      get
      {
        string s = this.fromdate.Substring(0, 10) + " " + this.fromdate.Substring(10);
        DateTime result;
        return DateTime.TryParse(s, out result) ? result.ToString("M-d H:mm", (IFormatProvider) this.culture) : s;
      }
      set
      {
      }
    }
  }
}
