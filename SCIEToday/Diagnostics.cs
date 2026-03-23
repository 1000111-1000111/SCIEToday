// Decompiled with JetBrains decompiler
// Type: SCIEToday.Diagnostics
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Microsoft.AppCenter.Crashes;
using System;
using System.Collections.Generic;

#nullable disable
namespace SCIEToday
{
  public static class Diagnostics
  {
    public static async void ReportError(
      Exception ex,
      Dictionary<string, string> additional_parameters = null)
    {
      try
      {
        string str = await Filewrite.loadDataByKey("Username");
        if (additional_parameters == null)
          additional_parameters = new Dictionary<string, string>();
        additional_parameters.Add("sid", str);
        additional_parameters.Add("version", MainProgram.appVersion);
        Microsoft.AppCenter.Crashes.Crashes.TrackError(ex, (IDictionary<string, string>) additional_parameters, Array.Empty<ErrorAttachmentLog>());
      }
      catch (Exception ex1)
      {
      }
    }
  }
}
