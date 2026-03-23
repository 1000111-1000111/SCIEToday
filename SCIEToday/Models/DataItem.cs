// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.DataItem
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SQLite;
using System;

#nullable disable
namespace SCIEToday.Models
{
  public class DataItem
  {
    [PrimaryKey]
    public string Key { get; set; }

    public string Value { get; set; }

    public DateTime editTime { get; set; }
  }
}
