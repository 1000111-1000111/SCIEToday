// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.ChristmasGift
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;

#nullable disable
namespace SCIEToday.Models
{
  public class ChristmasGift
  {
    public int Id { get; set; }

    public string recipient { get; set; }

    public string sender { get; set; }

    public string message { get; set; }

    public DateTime date { get; set; }
  }
}
