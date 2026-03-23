// Decompiled with JetBrains decompiler
// Type: SCIEToday.BooleanConverter
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.Globalization;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

#nullable disable
namespace SCIEToday
{
  public class BooleanConverter : IValueConverter, IMarkupExtension
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      return (object) !(bool) value;
    }

    public object ConvertBack(
      object value,
      Type targetType,
      object parameter,
      CultureInfo culture)
    {
      return value;
    }

    public object ProvideValue(IServiceProvider serviceProvider) => (object) this;
  }
}
