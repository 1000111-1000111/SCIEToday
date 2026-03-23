// Decompiled with JetBrains decompiler
// Type: SCIEToday.ColorUtilities
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.Collections.Generic;

#nullable disable
namespace SCIEToday
{
  public static class ColorUtilities
  {
    public static Dictionary<string, string> SubjectColor = new Dictionary<string, string>()
    {
      {
        "English",
        ""
      }
    };

    public static string GetSubjectColor(string subject)
    {
      subject = subject.ToLower();
      return ColorUtilities.SubjectColor.ContainsKey(subject) ? ColorUtilities.SubjectColor[subject] : "#BCC6C8";
    }
  }
}
