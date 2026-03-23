// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Period
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.Collections.Generic;

#nullable disable
namespace SCIEToday.Models
{
  public class Period
  {
    public string periodSpan { get; set; }

    public List<Session> Sessions { get; set; } = new List<Session>();

    public Dictionary<int, Session> altSessions { get; set; } = new Dictionary<int, Session>();
  }
}
