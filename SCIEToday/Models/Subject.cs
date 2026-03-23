// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Subject
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.Collections.Generic;

#nullable disable
namespace SCIEToday.Models
{
  public class Subject
  {
    public string subjectName { get; set; }

    public string className { get; set; }

    public List<Test> tests { get; set; } = new List<Test>();
  }
}
