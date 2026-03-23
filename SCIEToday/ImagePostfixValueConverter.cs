// Decompiled with JetBrains decompiler
// Type: SCIEToday.ImagePostfixValueConverter
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.Globalization;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday
{
  public class ImagePostfixValueConverter : IValueConverter
  {
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
      string str1 = value as string;
      string str2 = parameter as string;
      return string.IsNullOrEmpty(str2) || string.IsNullOrEmpty(str1) ? value : (object) (str1 + str2);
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
