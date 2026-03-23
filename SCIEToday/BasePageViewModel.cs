// Decompiled with JetBrains decompiler
// Type: SCIEToday.BasePageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.ComponentModel;
using System.Runtime.CompilerServices;

#nullable enable
namespace SCIEToday
{
  public class BasePageViewModel : INotifyPropertyChanged
  {
    public event 
    #nullable disable
    PropertyChangedEventHandler PropertyChanged;

    protected void SetProperty<TData>(ref TData storage, TData value, [CallerMemberName] string propertyName = "")
    {
      if (storage.Equals((object) value))
        return;
      storage = value;
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }
  }
}
