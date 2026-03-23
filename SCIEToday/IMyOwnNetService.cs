// Decompiled with JetBrains decompiler
// Type: SCIEToday.IMyOwnNetService
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.Net.Http;

#nullable disable
namespace SCIEToday
{
  public interface IMyOwnNetService
  {
    HttpClientHandler GetHttpClientHandler();
  }
}
