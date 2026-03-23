// Decompiled with JetBrains decompiler
// Type: SCIEToday.ImageResourceExtension
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

#nullable enable
namespace SCIEToday
{
  [ContentProperty("Source")]
  public class ImageResourceExtension : IMarkupExtension
  {
    public 
    #nullable disable
    string Source { get; set; }

    public object ProvideValue(IServiceProvider serviceProvider)
    {
      return this.Source == null ? (object) null : (object) ImageSource.FromResource(this.Source, typeof (ImageResourceExtension).GetTypeInfo().Assembly);
    }
  }
}
