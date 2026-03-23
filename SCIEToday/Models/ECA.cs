// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.ECA
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.Collections.Generic;

#nullable disable
namespace SCIEToday.Models
{
  public class ECA
  {
    public string name { get; set; }

    public string day { get; set; }

    public string teacher { get; set; }

    public List<ECAAttendance> attendance { get; set; } = new List<ECAAttendance>();
  }
}
