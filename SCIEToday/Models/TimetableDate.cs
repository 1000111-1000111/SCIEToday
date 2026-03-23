// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.TimetableDate
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.ComponentModel;
using System.Runtime.CompilerServices;

#nullable enable
namespace SCIEToday.Models
{
  public class TimetableDate : INotifyPropertyChanged
  {
    private 
    #nullable disable
    string _displayName = "MON";
    private int _index;

    public event PropertyChangedEventHandler PropertyChanged;

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public string displayName
    {
      set
      {
        if (!(this._displayName != value))
          return;
        this._displayName = value;
        this.NotifyPropertyChanged(nameof (displayName));
      }
      get => this._displayName;
    }

    public int index
    {
      set
      {
        if (this._index == value)
          return;
        this._index = value;
        this.NotifyPropertyChanged(nameof (index));
      }
      get => this._index;
    }
  }
}
