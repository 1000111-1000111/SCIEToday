// Decompiled with JetBrains decompiler
// Type: SCIEToday.Util.Constants
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SQLite;
using System.IO;
using Xamarin.Essentials;

#nullable disable
namespace SCIEToday.Util
{
  public static class Constants
  {
    public const string DatabaseFilename = "SCIEToday.db3";
    public const SQLiteOpenFlags Flags = (SQLiteOpenFlags) 131078;

    public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, "SCIEToday.db3");
  }
}
