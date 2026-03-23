// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Profile
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;

#nullable disable
namespace SCIEToday.Models
{
  [Serializable]
  public class Profile
  {
    public string Name { get; set; } = "";

    public string Number { get; set; } = "";

    public string House { get; set; } = "";

    public string Class { get; set; } = "";

    public int Rank { get; set; }

    public string FullName { get; set; } = "";

    public string Graduation { get; set; } = "";
  }
}
