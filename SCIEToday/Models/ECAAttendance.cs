// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.ECAAttendance
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

#nullable disable
namespace SCIEToday.Models
{
  public class ECAAttendance
  {
    public string date { get; set; }

    public string state { get; set; }

    public string stateColor
    {
      get
      {
        switch (this.state)
        {
          case "Absent":
            return "#5e5ce6";
          case "Present":
            return "#34c759";
          case "Unrecorded":
            return "#d1d1d6";
          default:
            return "#d1d1d6";
        }
      }
      set
      {
      }
    }
  }
}
