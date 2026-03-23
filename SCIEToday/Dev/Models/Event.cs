// Decompiled with JetBrains decompiler
// Type: SCIEToday.Dev.Models.Event
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;

#nullable disable
namespace SCIEToday.Dev.Models
{
  public class Event
  {
    public int id { get; set; }

    public DateTime createTime { get; set; }

    public bool active { get; set; }

    public int priority { get; set; }

    public string title { get; set; }

    public string type { get; set; }

    public string link { get; set; }
  }
}
