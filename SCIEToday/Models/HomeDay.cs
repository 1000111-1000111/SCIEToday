// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.HomeDay
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday.Models
{
  public class HomeDay : INotifyPropertyChanged
  {
    private bool _selected;
    private Color _highlightColor = Color.Transparent;
    public DateTime day;
    private 
    #nullable disable
    CultureInfo culture = new CultureInfo("en-US");

    public event PropertyChangedEventHandler PropertyChanged;

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public bool selected
    {
      set
      {
        if (this._selected == value)
          return;
        this._selected = value;
        this.NotifyPropertyChanged(nameof (selected));
        this.NotifyPropertyChanged("unselected");
      }
      get => this._selected;
    }

    public bool unselected
    {
      set => this.NotifyPropertyChanged(nameof (unselected));
      get => !this._selected;
    }

    public Color highlightColor
    {
      set
      {
        if (!Color.op_Inequality(this._highlightColor, value))
          return;
        this._highlightColor = value;
        this.NotifyPropertyChanged(nameof (highlightColor));
      }
      get => this._highlightColor;
    }

    public string dayString
    {
      get => this.day.ToString();
      set
      {
      }
    }

    public string DateDay
    {
      get
      {
        string dateDay = this.day.ToString("dd");
        if (dateDay[0] == '0')
          dateDay = dateDay.Remove(0, 1);
        return dateDay;
      }
      set
      {
      }
    }

    public string WeekDay
    {
      get => this.day.ToString("ddd", (IFormatProvider) this.culture);
      set
      {
      }
    }
  }
}
