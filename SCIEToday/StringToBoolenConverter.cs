// Decompiled with JetBrains decompiler
// Type: SCIEToday.StringToBoolenConverter
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.Globalization;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday
{
  public class StringToBoolenConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      if (!(value is string))
        return (object) false;
      return string.IsNullOrEmpty((string) value) ? (object) false : (object) true;
    }

    public object ConvertBack(
      object value,
      Type targetType,
      object parameter,
      CultureInfo culture)
    {
      throw new NotImplementedException();
    }
  }
}
