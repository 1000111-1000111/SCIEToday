// Decompiled with JetBrains decompiler
// Type: SCIEToday.Util.AsyncLazy`1
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

#nullable disable
namespace SCIEToday.Util
{
  public class AsyncLazy<T>
  {
    private readonly Lazy<Task<T>> instance;

    public AsyncLazy(Func<T> factory)
    {
      this.instance = new Lazy<Task<T>>((Func<Task<T>>) (() => Task.Run<T>(factory)));
    }

    public AsyncLazy(Func<Task<T>> factory)
    {
      this.instance = new Lazy<Task<T>>((Func<Task<T>>) (() => Task.Run<T>(factory)));
    }

    public TaskAwaiter<T> GetAwaiter() => this.instance.Value.GetAwaiter();
  }
}
